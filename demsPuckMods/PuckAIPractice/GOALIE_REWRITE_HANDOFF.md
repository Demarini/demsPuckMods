# Goalie AI Rewrite — Planning Handoff

## Status (2026-05-15)

Not started. This doc captures the plan and the patterns we want to carry over from the chaser + defender work so the next session can pick up and implement.

The goal: replace the current goalie AI with one that follows the same architecture as `ChaserAI` and `DefenderAI` — real physics, MonoBehaviour-on-bot brain, direct `ServerValue` input writes, no special physics patches. The current goalie has been around longer than those bots and uses an older pattern that doesn't share much code with the rest.

Branch to start from: `tm/defenderBot` (current). Gauntlet is the most recent feature; goalie rewrite happens after that lands.

## Why rewrite (short version)

1. **Single architecture across all bots.** Chasers, defenders, and goalies should all be MonoBehaviours that run on the bot's actual `Player` GameObject, write to `ServerValue` directly, and use real physics. Three different patterns is a maintenance burden.
2. **Topple immunity is solved.** `BotTopplePreventer` (see `Utilities/BotTopplePreventer.cs`) is reusable — goalies can be permanently topple-proof by attaching it. The current goalie AI has no such guard; it relies on goalies never being touchable.
3. **Position-claim flexibility.** `ChaserSpawner.SpawnAtWorld` already shows how to spawn a bot without claiming a `PlayerPosition`. Useful if we want goalies to be spawned at exact world coords (gauntlet, scenarios) rather than only at the goal-faceoff dot.
4. **Removes physics patches.** `Patches/BotInputPatch.cs` has `MovementFixedUpdatePatch`, `PlayerBody_FixedUpdate_Patch`, `DashLeft|RightSimPatch`, and the `SimulateDashHelper` class — all special-cased for `FakePlayerRegistry.IsFake` players. Chasers and defenders intentionally do NOT register in `FakePlayerRegistry` so they use real physics. New goalies should follow the same path; the patches can then be deleted.

## What exists today

| File | Role | Status |
|---|---|---|
| `AI/GoalieAI.cs` (551 lines) | Current goalie brain. Dash-based positioning, intercept-point computation, complex prepare/execute dash state. | Replace. |
| `AI/GoalieSettings.cs` (88 lines) | Difficulty knobs (`GoalieSettings.InstanceBlue/Red`). Applied via `ApplyDifficulty(int)` in `InitializePuckAI.OnEnable`. | Keep the knob pattern; rewrite the consumer. |
| `GameModes/Goalies.cs` (73 lines) | Session management: `StartGoalieSession`, `EndGoalieSession`, the `GoaliesAreRunning` flag. Calls `BotSpawning.SpawnFakePlayer(index, PlayerRole.Goalie, team)`. | Adapt to new spawner; the flag stays useful as a "should goalies be live right now" check. |
| `Utilities/BotSpawning.cs` | `SpawnFakePlayer` + `DespawnBots` + `DetectOpenGoalAndSpawnBot` (the every-10-frame re-fill loop in `DetectPositions.Update`). Also has `SuppressAutoGoalieSpawn` flag added during gauntlet. | Replace `SpawnFakePlayer` path for goalies with a new `GoalieSpawner`. Keep the auto-respawn loop but point it at the new spawner. |
| `Utilities/FakePlayerRegistry.cs` (77 lines) | Tracks the two goalie clientIds (7777777/7777778). | Either repurpose as `GoalieRegistry` or build a new `GoalieRegistry` parallel to `ChaserRegistry`/`DefenderRegistry`. New is cleaner; current is more invasive to change. |
| `Patches/BotInputPatch.cs` (488 lines) | `MovementFixedUpdatePatch`, `PlayerBody_FixedUpdate_Patch`, `DashLeft|RightSimPatch`, `SimulateDashHelper`. All special-cased for `FakePlayerRegistry.IsFake`. | Once new goalies don't register as Fake, these patches stop firing for goalies. Eventually delete the whole file. |
| `Patches/PlayerSearch.cs` (`ExcludeFakePlayersFromGetPlayers`) | Filters bots out of `PlayerManager.GetPlayers`. | Same — once goalies aren't Fake, they appear normally. |
| `Patches/PlayerPatch.cs` (`PlayerManager_AddPlayer_SkipFakePlayers`) | Blocks `AddPlayer` for fake clientIds. | Same — drop once goalies aren't Fake. |
| `Patches/ReplayRecorderPatch.cs` | Replay-recorder bot-awareness for `IsFakeClientId`. | Replay coverage is the one place the Fake path was actively useful. Carries forward — new goalies need the same replay treatment. See "Replay" below. |

## Patterns to copy from chaser/defender

Read `CHASER_HANDOFF.md` §"Critical architectural choice: separate registry" and §"Behavior model" first. The rough adaptation checklist:

### 1. Separate `GoalieRegistry` (do NOT use `FakePlayerRegistry`)

Mirror `Defender/DefenderRegistry.cs`. ClientId base **10_000_000+** — keeps it clear of chaser (8M+), defender (9M+), Fake goalie (7777777/8). The bands are intentionally distinct so range-based filters like `BotRobotLookPatch` keep working.

```
// Detection across all bot families today: clientId in [7_000_000, 10_000_000).
// Bumping a new goalie family to 10M+ means BotRobotLookPatch needs its upper
// bound widened. Easy fix; document it when you do.
```

### 2. New `GoalieSpawner` with `Spawn(team)` and `SpawnAtWorld(team, pos, rot)`

Mirror `Chaser/ChaserSpawner.cs`. Two entry points:
- `Spawn(team)` — picks up the goalie's `PlayerPosition` (faceoff role=Goalie on that team), claims it, spawns at that transform. Used by normal goalie sessions and the auto-respawn loop.
- `SpawnAtWorld(team, pos, rot)` — bypasses position claim, spawns at exact coords. Probably overkill for goalies (they belong at their net) but consistent with chaser.

The pattern in `ChaserSpawner.Spawn`:
- `Instantiate(prefab)` → `SpawnWithOwnership(clientId, true)` → `Server_SetGameState(team, PlayerRole.Goalie)` → claim position → `Server_SpawnCharacter(pos, rot, PlayerRole.Goalie)` → attach AI MonoBehaviour → register.

Attach `BotTopplePreventer` (from `Utilities/BotTopplePreventer.cs`) right after — `topple.Bind(player.PlayerBody)`. Goalies need permanent upright; the component already handles it.

### 3. `GoalieAI` as a MonoBehaviour on the bot's GameObject

Same shape as `ChaserAI` / `DefenderAI`. Public fields for the spawner to wire (`ControlledPlayer`, `TargetTeam`, etc.). All inputs written directly to `ServerValue`:

```csharp
input.MoveInput.ServerValue = new Vector2(turn, fwd);
input.SlideInput.ServerValue = slide;
input.StickRaycastOriginAngleInput.ServerValue = new Vector2(pitch, yaw);
```

No coroutines, no tweens — `Update` and (optionally) `LateUpdate` only.

### 4. Stick aim via inverse math

The chaser/defender pattern (`CHASER_HANDOFF.md` §9, `DEFENDER_HANDOFF.md` §"Stick aim"):
- Pick a focus puck (closest to the puck-handler/target).
- Compute an aim point on the ice along the bot→puck horizontal axis.
- Push it past the puck by `StickAimForwardExtension`, cap at `StickMaxAimDistance` so the raycast lands on the ice.
- Convert to local space and `(pitch, yaw)` via `asin(-dirLocal.y)` and `atan2(dirLocal.x, dirLocal.z)`.
- Write to `input.StickRaycastOriginAngleInput.ServerValue`.

For goalies the focus puck logic is different — goalies should always track THE puck in their defensive zone, not just whatever puck is closest to a player. Probably `PuckManager.Instance.GetPuck()` is fine, or pick the closest puck to the net.

### 5. `BotTopplePreventer` permanently attached

Already designed for this. Settings (in `Utilities/BotTopplePreventer.cs`):
- `BalanceFloor = 1.0` — slam balance high so they never lean far enough to flop.
- `TiltLockDot = 0.34` (cos 70°) — emergency rotation reset.
- `HasFallen` and `HasSlipped` cleared every `LateUpdate`.

For goalies these defaults should be fine — goalies barely lean during play. If they need stricter (e.g. immune to even brief tumbles), bump `TiltLockDot` toward 0.7 (about 45°).

## Goalie behavior — design sketch

Roughed out so the implementation isn't open-ended. Tune from there.

### Positioning model

Three concentric concerns:

1. **Lateral position (X):** stay on the puck-to-net line, with a small "challenge" offset. Hugging the post when puck is at the bottom of the circle; aggressive cut when puck is high slot.
2. **Depth (Z relative to net):** depth scales with puck distance from the net. Far puck → out at top of crease. Close puck → back to goal line. Specific function: `depth = clamp(distanceToPuck / threatRange, minDepth, maxDepth)`.
3. **Body angle (yaw):** face the puck. Standard "square up" — `LookRotation(puck.position - goalie.position)`.

This is the patrol-style steady state. Same primitives as `DefenderAI` patrol (signed-angle turn input, throttled forward, brake input via `StopInput` when overshooting). The difference is the home position is dynamic (puck-driven) instead of static.

### Reactive layers

- **Slide / butterfly:** trigger on hard cuts or shots toward the corners. Reuse the cut-detection EMA (`recentTargetVel` vs `oldTargetVel`) from `ChaserAI`/`DefenderAI` — but track the **puck** velocity rather than a player's. A sudden lateral cut by the puck = save attempt. Goalie's `SlideInput` fires; the existing slide physics + lowered hover do the rest. Bot's permanent topple-immunity keeps the goalie from flopping when sliding wide.
- **Poke check:** if the puck is close (≤ ~1.5m) and the carrier is the threat, jam the stick forward. Probably a separate stick aim mode that overrides the standard "track puck on ice" path.
- **Dash recovery:** existing AI uses dashes for fast lateral repositioning. Keep the concept but drive it through the real `IsSliding` / `MoveInput` system, not the `SimulateDash` patches.

### What we explicitly aren't doing in v1

- Stickhandling / breakouts. Goalies just defend.
- Net-cover decisions ("freeze the puck"). Could come later via `Server_FreezePuck` or whatever the equivalent is.
- Aware of own-team forwards (zero coordination — they react only to puck).

## File plan

Proposed new files under `demsPuckMods/PuckAIPractice/`:

| File | Role |
|---|---|
| `AI/GoalieRegistry.cs` | Parallel registry, clientId 10_000_000+. Mirror `Defender/DefenderRegistry.cs`. |
| `AI/GoalieSpawnerV2.cs` (or rename current `GoalieAI.cs`'s spawner to V2 and replace) | `Spawn(team)` + `SpawnAtWorld`. |
| `AI/GoalieAIV2.cs` | New MonoBehaviour. Existing `GoalieAI.cs` stays in tree during migration so the old session command can still work; delete once V2 is verified. |
| (optional) `AI/GoalieCommandPatch.cs` | If we add `/goalie <pos>`-style debug spawn. Existing `/goalies` command in `Patches/ProcessChatCommands.cs` can be repointed at the new spawner instead. |

Csproj entries added for each.

## Replay compatibility

This is the one place where the existing Fake-aware patches (`ReplayRecorderPatch.cs:153` and below) actually pay off. The new goalies — being outside `FakePlayerRegistry` — won't benefit from those patches.

`CHASER_HANDOFF.md` flagged the same gap: "If a chaser bot is on the ice during a goal recording, the recorder will record its events with a clientId no real client owns. Behavior is untested."

For goalies (who are on the ice for every goal), this is more pressing. Three options:

1. **Add the goalie clientId range to `ReplayRecorderPatch`'s filters.** Cheapest. The Inject/Block patches there filter by `IsFakeClientId`; add an OR for the new range.
2. **Generalize the patches** to filter on "any clientId ≥ 7M and < 11M". Future-proof but slightly more invasive.
3. **Leave it and see.** The chaser/defender bots already have this gap and nothing's blown up, so it might be fine for goalies too. Worth a real-game test before committing to (1) or (2).

Default to option 1 — least surprise.

## Open questions for the next session

1. **Migration timing.** Build the new system alongside the old, switch the `/goalies` command behind a feature flag, ship, then delete the old code? Or one big swap? The pre-release-update memory entry suggests we like incremental rollouts; lean that way.
2. **Per-team goalie skill differences.** `GoalieSettings.InstanceBlue.ApplyDifficulty(int)` is still wired up. The new AI should consume the same knob (1=easy, 5=hard or whatever the existing scale is) and adjust e.g. lateral speed, reaction time, save success rate. Confirm the difficulty levels and how they should map to AI tunables.
3. **Replay strategy** (above) — decide before shipping.
4. **Coexistence with chasers/defenders.** A rush scenario already spawns 5 defenders against the player. Should goalies also spawn in scenarios? Today they do unless `BotSpawning.SuppressAutoGoalieSpawn` is true (gauntlet uses this). Pattern is in place; confirm whether `rush` should auto-spawn goalies or not.
5. **Host-only gate.** The new `/goalie`-style command (if added) should use the same host check that `/chaser`, `/defender`, and `/scenario` got today (commit checks `senderId == NetworkManager.Singleton.LocalClientId`).

## What to read before starting

- `CHASER_HANDOFF.md` — full architecture reference. The new goalie should look a lot like this.
- `DEFENDER_HANDOFF.md` — patrol primitives and reactive cut detection map cleanly onto goalie positioning.
- `GAUNTLET_HANDOFF.md` — `BotTopplePreventer` usage, `SpawnAtWorld` pattern, and the `SuppressAutoGoalieSpawn` flag explanation.
- `Chaser/ChaserSpawner.cs` (~150 lines) — the spawn flow to copy.
- `Defender/DefenderSpawner.cs` — same flow with per-position setup; closer template if goalies get per-team initial state.
- `Utilities/BotTopplePreventer.cs` — already done, just attach it.
- `Chaser/ChaserAI.cs` — the AI patterns (cut detection, stick aim, engagement modes).

## Cleanup to do AFTER the rewrite is in

Once all goalies use the new path:

- Delete `Patches/BotInputPatch.cs` (movement and dash patches no longer needed).
- Delete the `IsFake` filter from `Patches/PlayerSearch.cs` and `Patches/PlayerPatch.cs` (if nothing else relies on it).
- Delete `Utilities/FakePlayerRegistry.cs` (or leave as a no-op shell if external mods reference it).
- Old `AI/GoalieAI.cs` (the 551-line dash-based version) removed.
- `BotSpawning.SpawnFakePlayer` removed; auto-spawn loop in `DetectPositions.Update` points at the new spawner.

Each of those is a separate small PR — staging the migration is safer than one big sweep.
