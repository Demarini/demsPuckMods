# Goalie (New) — Handoff

> **READ FIRST.** Before changing code, ask the user:
> 1. After the most recent iteration (PostX=1.5, AnchorDepth=0.7, AnchorFacingAngle=60°, AnchorDashAlignmentThreshold=0.9, Positioning lock-in via velSettled, anchor-too-deep lockout) — did the anchor pose look right visually? Did anchor-to-anchor transitions improve at all, get worse, or no change?
> 2. What scenario should we reproduce first? (Default candidate: `/puckTo cornerBR` then `/puckTo cornerBL` to force a behind-net side flip.)
>
> The deadlock described in the OPEN section below is the dominant unresolved failure. Don't redesign anything else until that's addressed.

## OPEN: Anchor-to-anchor deadlock

**Reported symptom (user, 2026-05-16):** "If the puck wraps quickly, they dash before they get in position to do so, they get pushed out a bit, try to back up into place, end up in the center of the net with a message 'body misaligned' and no course of action to rectify it."

**Root cause (analysis, unverified — confirm by reproducing):**

The anchor pose and the dash gate have incompatible requirements:

| Quantity | Anchor pose | Dash gate (when `ShouldAnchorToPost`) |
|---|---|---|
| Body facing target | ±AnchorFacingAngle (60°) off InRinkDirection | Within cos⁻¹(AnchorDashAlignmentThreshold) = 26° of InRinkDirection |
| `body.right.x` at steady state | ≈ 0.5 | ≥ 0.9 |

Settled at one anchor, the body has `|body.right.x| ≈ 0.5`. The dash gate (`bodyAligned`) demands `≥ 0.9`. So at the settled anchor pose, **a dash cannot fire**. The thought line is `Want dash (Δm) — body misaligned`.

**The half-rotation problem.** On an anchor-to-anchor side flip, the facing target snaps from +60° to −60° (180° apart in our parameterization, ~120° of actual body rotation since both poses are on the in-rink side of the goal line). The body rotates through InRinkDirection (`body.right.x = 1.0`), passing the alignment window for ~0.5s. **One dash** fires during this window (covering ~1.5m of the 3m gap). The body lands at X ≈ 0 (center of net). By the time it arrives, rotation has carried facing past the alignment window — no second dash possible. Body sits at center, facing the destination side, `body.right.x ≈ 0.5`, dash blocked. Deadlock.

**Why "tried to back up into place" then center-stuck:**

The first dash mid-rotation has a real Z component because `body.right` isn't aligned with X at that moment — the impulse pushes the body partly along Z. Saving doesn't correct Z. If Positioning fires, it back-skates to fix depth, but doesn't help with the lateral half-distance. Anchor-too-deep lockout (added this iteration) may also leave the body parked deep with no plan to close the lateral gap.

### Options for next iteration (haven't tried any yet)

Pick one to discuss with user before implementing.

1. **Transit/Set sub-states.** Split anchor into two: `Transit` (face InRinkDirection, dash cleanly laterally toward the post X) and `Set` (face ±AnchorFacingAngle outward, locked at the post). Hysteresis: transition out of Set into Transit when `|goalieX − targetPostX| > AnchorTransitTrigger` (e.g., 0.5m). Body re-orients to forward, does as many clean X-dashes as needed, then rotates outward once at the post. *Probably the cleanest design — body never tries to dash from the outward pose.*

2. **Lower AnchorDashAlignmentThreshold back to 0.7 (or remove it).** Accept the Z component in dashes from the outward pose. Each dash drifts the body a bit in Z; Positioning's lock-in brake plus the anchor-too-deep lockout absorb the drift. Trade-off: dashes are less efficient (partial X coverage) and may scrape against the net frame.

3. **Sprint-mode anchor transit.** Lower `SprintTriggerDistance` from 5m for the anchor case, OR add an `AnchorSprintTrigger` (e.g., 2m). When in anchor mode AND `|goalieX − targetPostX| > AnchorSprintTrigger`, Sprint fires: stand up, face the target X, forward-skate. Cost: standing exposes net during transit. Mitigation: only allow when puck is behind net (no immediate shot threat).

4. **Hybrid (B+C).** Use Sprint for anchor-to-anchor (covers the X gap cleanly via standing skate), but keep current anchor facing for the steady-state Set pose. Sprint exits to Saving at the new post, body sits down into anchor facing.

### Other things broken or rough (lower priority than the deadlock)

- **"Body misaligned" thought is a dead end.** When the user sees this and the body isn't rotating (because facing target is already met), there's no recovery path. Solution likely falls out of fixing the deadlock above. Tactical mitigation: when `Want dash — body misaligned` persists for > 1s, force a facing override or mode escalation.
- **Drift-into-net depth.** User noted that if the body gets pushed deeper than `AnchorDepth`, we now correctly DON'T try to compensate. But there's no upper bound — if drift continues, the body could end up clipping into the net. Possibly fine because BotTopplePreventer + the goalie sit pose should keep them stable, but worth verifying.
- **Stick-to-puck saves not implemented.** Stick stays where the game's PID puts it. No predictive aim. Lowest priority — positioning has to be reliable first.

## Status (2026-05-16, late iteration)

`/goalieNew blue|red|both` spawns a fully physics-driven goalie bot on the named team(s) at depth 1m off the goal line, facing the rink. The bot holds butterfly continuously, tracks the puck with continuous rotation, fires real `DashLeft`/`DashRight` impulses to reposition laterally, and stands briefly to brake between dashes. It switches to a post-hugging Wraparound posture when the puck crosses behind the goal line.

**Three-tier mode arbitration** runs every frame before dispatch:
- **Sprinting** (top priority) — emergency recovery for displacement > `SprintTriggerDistance` (5m). Stands, faces the target (not the puck), forward-skates at top speed (~5 m/s). Exits to Saving below `SprintExitDistance` (2.5m). Locks out depth arbitration while active.
- **Positioning** — depth recovery via back-skate. Triggered when `|depthError| > DepthRepositionTrigger` (0.6m) **AND puck is farther than `CloseStandupRangeM` (15m)**. Exits when below `DepthDefendTolerance` (0.2m) **OR puck closes in**. Close-puck override exists because standing up to fix depth would expose the net during a shot window — better to sit slightly off depth (stick covers it) than to stand up at the wrong moment.
- **Saving** — default. Four-phase Defending → Sliding → (Stopping | ButterflyBrake) cycle. Stopping (stand to brake) only entered for far-puck; ButterflyBrake (slide + StopInput) for close-puck.

**Diagnostic overlay**: a floating text line above the stamina bar shows the goalie's current "thought" (intent + reason). Same string is logged on change via `SetThought`. Oscillation detection counts dashes that sign-flip within 1.5s and includes the streak in the dash thought (`[oscillating x3]`) so back-and-forth pinging is visible at a glance.

A measurement harness (`/goalieMeasure <test>`) drives scripted tests at center ice to calibrate body physics: butterfly/stand turn rates, dash + super-slide travel, backwards skating, and chain-dash limits. Used to derive the tuning constants in Positioning mode. See "Measured constants" below.

The legacy `AI/GoalieAI.cs` and `BotSpawning.SpawnFakePlayer` path are still in the tree but disabled at runtime (`BotSpawning.SuppressAutoGoalieSpawn = true` in `InitializePuckAI.OnEnable`). They can be deleted once the new path is verified in real games.

Branch: `tm/defenderBot`. Built and deployed locally; not pushed.

## What works

- Spawn at `DefaultDepth = 2m` off the goal line (matches spawner hardcoded value). `BotSpawnSettler` prevents launch-on-spawn (kinematic + AI disabled for 0.2s post-spawn).
- Continuous butterfly + face-the-puck rotation. `MoveInput.x` turns the body at `slideTurnMultiplier` rate (faster than standing).
- Lateral dashes via direct `body.DashLeft()`/`body.DashRight()` calls (bypass the event-driven input system, which only fires on client RPCs).
- Four-phase Saving cycle: Defending → Sliding → (Stopping | ButterflyBrake) → Defending. Close-puck route through ButterflyBrake (slide + StopInput) avoids standing-net-exposure during shot windows; far-puck still uses Stopping.
- Three-tier mode arbitration: Sprinting (top priority, distance > 5m), Positioning (depth correction, gated on puck distance + anchor state), Saving (default). Hysteresis on every transition.
- Positioning v1 lock-in: exits only when both depth-in-tolerance AND velocity-settled, so the body doesn't drift after handoff. Anchor-too-deep lockout: when anchoring, only `depthError > +trigger` triggers entry — never skate forward into the net frame.
- Pose targets: Normal save (puck-to-net line at DefaultDepth) and Anchor (post X ±`PostX` at AnchorDepth). Anchor activates when puck is behind goal line OR at shallow angle (`atan2(puckDepth, |puckLateral|) < AnchorAngleThreshold`).
- Anchor facing: `AnchorFacingAngle = 60°` clamp so body turns outward more aggressively than Normal save (`MaxFacingAngle = 30°`).
- Post-side hysteresis (`PostSideHysteresis = 0.3m`) prevents anchor target flicker around X = 0.
- Sprint mode: for displacements > 5m, stands, faces TARGET (not puck), forward-skates at top speed (~5 m/s, confirmed by `/goalieMeasure backSkate`).
- Lateral dash trigger 1.0m (≈ 65% measured slide length 1.54m). Built-in drift margin prevents the dash-then-reverse-dash oscillation that 0.75m had.
- Diagnostic overlay: floating `TextMesh` above stamina bar shows current "thought" (intent + reason). `SetThought` dedups + logs on change. Oscillation detection counts sign-flipped dashes within 1.5s.
- Debug visualization: cyan line (net→puck), green pole (target), stamina bar.
- `/puckTo <preset>` teleport command for scripted scenarios (slot, behindNet, corners, blueline, center, shallowR/L). Zeros puck velocity on teleport.
- Bot customization, robot look (`BotRobotLookPatch` range widened to 10M-11M clientIds), permanent topple immunity (`BotTopplePreventer`).

## What's NOT built yet

- **Anchor-to-anchor transit.** Documented in OPEN section above — this is the priority.
- **Active save behavior.** Stick stays where the game's PID puts it. No predictive shot-blocking, no poke check, no glove/blocker positioning. Save for after positioning is reliable.
- **Multi-puck handling.** Targets closest puck to own net.
- **Replay compatibility.** `ReplayRecorderPatch` doesn't cover the goalie clientId range (10M+).
- **Chain-dash gate clarification.** `/goalieMeasure chainDash` got 5 dashes from full stamina, not the theoretical 8. Some other gate fires beyond `Stamina < dashStaminaDrain` (likely `canDash` interaction with `dashDragTime`). Worth investigating before any recovery design leans on chain bursts.

## Chat commands

| Command | Effect |
|---|---|
| `/goalieNew blue` | Spawn goalie on Blue (case-insensitive). |
| `/goalieNew red` | Spawn goalie on Red. |
| `/goalieNew both` | Spawn one goalie on each team. |
| `/goalieNew clear` | Despawn all new goalies. |
| `/goalieNew clear blue` | Despawn just the Blue goalie. |
| `/goalieNew clear red` | Despawn just the Red goalie. |
| `/goalieMeasure <test>` | Spawn a measurement bot at center ice. Tests: `butterflyTurn`, `standTurn`, `backSkate`, `dash`, `superSlide`, `chainDash`. Logs to `Puck.log`. |
| `/goalieMeasure clear` | Despawn measurement bot. |
| `/puckTo <preset>` | Teleport first live puck to a scenario position. Presets: `slot`, `topSlot`, `blueLineL`, `blueLineR`, `cornerFR`, `cornerFL`, `cornerBR`, `cornerBL`, `behindNet`, `shallowR`, `shallowL`, `center`. Coordinates are for Blue end — use `/puckTo x z` with negated Z for Red end. |
| `/puckTo x z` | Teleport puck to explicit (x, z). Y defaults to ice level. Velocity zeroed. |

Host-only (sender must equal `NetworkManager.Singleton.LocalClientId`). Practice-mode gate intentionally removed (works in any session, matches chaser/defender).

## File layout

All under `demsPuckMods/PuckAIPractice/GoalieNew/`:

| File | Role |
|---|---|
| `GoalieRegistryNew.cs` | Parallel registry, clientId base **10_000_000+** to stay clear of chaser (8M+), defender (9M+), legacy goalie (7777777/8), and replay-copy offset (real id + 1337). |
| `GoalieSpawnerNew.cs` | Server-side spawn/despawn. Computes explicit spawn pose, calls `Server_SpawnCharacter` + `Server_Teleport`, attaches `GoalieAINew` + `BotTopplePreventer` + `BotSpawnSettler`. Also hosts `SpawnForMeasurement(testName)` which spawns a `GoalieMeasure` bot at center ice. |
| `GoalieAINew.cs` | The brain. Mode enum (Saving / Positioning), Saving's three-phase state machine, Positioning's depth-recovery loop, mode arbitration with hysteresis, pose calc (Normal + Wraparound), debug visualization. |
| `GoalieCommandPatchNew.cs` | Harmony prefix on `VoteManagerController.Event_Server_OnChatCommand` parsing both `/goalieNew` and `/goalieMeasure`. |
| `GoalieMeasure.cs` | Scripted measurement harness. Drives one test at a time (butterflyTurn, standTurn, backSkate, dash, superSlide, chainDash), logs samples + final summary line. Used to calibrate Positioning constants. |

Other touched files:
- `InitializePuckAI.cs` — sets `BotSpawning.SuppressAutoGoalieSpawn = true` to disable the legacy goalie auto-spawn loop.
- `Patches/BotRobotLookPatch.cs` — upper bound `10_000_000UL` → `11_000_000UL` to include the new goalie range in the robot-look postfix.
- `Utilities/BotSpawnSettler.cs` — new utility, also used by `ChaserSpawner` (both `Spawn` and `SpawnAtWorld`) and `DefenderSpawner`. Kinematic + AI disabled for 0.2s post-spawn so PhysX can't react to spawn-frame collider overlap with the net frame.
- `Chaser/ChaserSpawner.cs` and `Defender/DefenderSpawner.cs` — both now call `Server_Teleport` + attach `BotSpawnSettler` after `Server_SpawnCharacter`. Same launch-on-spawn protection.

## Architecture

### Separate registry — `GoalieRegistryNew`

ClientId base 10M+, distinct from chaser (8M+), defender (9M+), legacy goalie (7777777/8). Same reasoning as the chaser/defender registries: new goalies need *real physics* and to appear in `PlayerManager.GetPlayers`, so they must NOT register in `FakePlayerRegistry` (which the `BotInputPatch.*` patches and the `ExcludeFakePlayersFromGetPlayers` filter both target).

### Dashes go through the body method, not the input system

This was a critical discovery. `DashLeftInput` and `DashRightInput` are `NetworkedInput<byte>`. The dash event ONLY fires when the body sees an RPC from the client (`Client_DashLeftInputRpc` → `Event_Server_OnPlayerDashLeftInput` → `playerBody.DashLeft()`) AND `DashLeftInput.ShouldChange` is true (which compares ClientValue vs ServerValue). Setting `DashLeftInput.ServerValue` directly from server code does nothing — no event fires, body never moves.

We bypass this entirely by calling `body.DashLeft()` / `body.DashRight()` directly. Both methods have a `if (!NetworkManager.Singleton.IsServer) return` guard, so they're safe to call from our server-side AI.

### Mode enum

```csharp
public enum GoalieMode { Saving, Positioning }
```

Currently only Saving is implemented; Positioning falls through to Saving so the brain still defends. Switch happens in `UpdateSaving` dispatch.

### State machine (Saving mode)

```
Defending → fire dash → Sliding → brake on approach/overshoot →
Stopping → settled → Defending → ...
```

- **Defending**: butterfly held (`SlideInput=true`), turn toward facing target, monitor dash gates.
- **Sliding**: butterfly held, dash impulse coasting under decaying `dashDrag`. Exit on `|offset| < ApproachThreshold`, sign-flip in offset (overshoot), or `SlidingMaxDuration` safety timeout.
- **Stopping** (far-puck brake): `SlideInput=false` + `StopInput=true` → `CancelDash` fires from `OnIsSlidingChanged` and `IsStopping` engages `stopDrag=2.5`. Held for at least `StoppingMinDuration` (0.25s) AND until `|linearVelocity.x| < SettleSpeedThreshold`. Standing exposes the net briefly, which is fine when the puck is far enough that no shot is incoming.
- **ButterflyBrake** (close-puck brake): `SlideInput=true` + `StopInput=true`. Stays in butterfly visually (no net exposure) while engaging `stopDrag=2.5` once the post-dash `HasDashed` window clears. Held for at least `ButterflyBrakeMinDuration` (0.3s — long enough for `HasDashed` to clear so `StopInput` actually takes effect) AND until velocity settles. **Body's drag precedence**: `HasFallen > HasDashed > IsStopping > IsSliding > 0` — so `IsStopping=true` overrides `IsSliding=true` and gives the fast brake. Without this, the body coasts at ~0.2 m/s under `slideDrag` for several seconds after a dash — the "drifting while settling" symptom.
- **Sliding-exit dispatch**: when `approached || overshot || slideTimeout`:
  - puck closer than `CloseStandupRangeM` (15m): → ButterflyBrake.
  - puck farther: → Stopping.

### Pose modes (computed each frame from puck position)

- **Normal save**: target = where the net→puck line crosses the depth=`DefaultDepth` plane. Facing = net→puck direction, clamped to within ±30° of `InRinkDirection`.
- **Anchor** (combines old Wraparound + new shallow-angle): used when `ShouldAnchorToPost` returns true. Two trigger cases:
  1. `puckDepth < 0` — puck behind goal line (Wraparound).
  2. `atan2(puckDepth, |puckLateral|) < AnchorAngleThreshold` (~20°) — puck in front but at a shallow goal-line angle. Common cases: corners, low-angle wing shots. Anchoring shoulder-to-post cuts off the entire shooting angle.

  Target = near post (`X = ±PostX`). Facing = same clamped-toward-puck calc as Normal save — body forward never rotates through the net direction. (Original Wraparound design faced along ±X perpendicular to the goal line, which swung the stick through the goal frame on side-flips and launched the body; the clamped facing is also safer for shallow-front anchoring.)
- **Post-side hysteresis**: the post-side decision uses `_lastPostSide` with a ±0.3m dead-band on `puckPos.x`. The lateral target only switches posts once the puck has moved clearly past centerline. Avoids dash-to-post oscillation when the puck wobbles around X=0.

### Spawn safety — `BotSpawnSettler`

Same pattern used by ChaserSpawner.SpawnAtWorld for the gauntlet. After `Server_SpawnCharacter` + `Server_Teleport`:
1. Settler component attached.
2. `Rigidbody.isKinematic = true` for 0.2s.
3. AI MonoBehaviour disabled for 0.2s.
4. After timer: kinematic off, AI on, settler self-destructs.

Prevents the "launched on spawn" bug (PhysX resolving spawn-frame overlap with the net frame). Gauntlet recycle bypasses the spawner so recycled bots aren't affected — intentional.

## Physics knobs we discovered

From reading `PlayerBodyV2`:

| Field | Value | Role |
|---|---|---|
| `dashVelocity` | 6 m/s | Instant velocity change applied along body-local right. |
| `dashStaminaDrain` | 0.125 | Drained per successful dash. |
| `dashDrag` | 5 | Initial AmbientDrag right after a dash. |
| `dashDragTime` | 1s | Tween duration from `dashDrag` → 0. |
| `slideDrag` | 0.2 | AmbientDrag while sliding (no active dash). Very low — body coasts a long time. |
| `stopDrag` | 2.5 | AmbientDrag while standing with StopInput=true. The brake. |
| `staminaRegenerationRate` | 10 | Stamina regen = `Time.fixedDeltaTime / this`, so 0.1/sec. |
| `slideTurnMultiplier` | (unread) | Turn rate multiplier while sliding. Confirmed > 1 by user goalie testing. |

Derived: sustainable dash rate ≈ 1 per 1.25s (regen 0.1/sec ÷ drain 0.125 per dash). Burst rate ≈ 5/sec until stamina depletes (~1-2s of bursting). One dash covers ~1m of lateral travel before drag decays the velocity below 0.3 m/s.

## Measured constants

From `/goalieMeasure` runs on 2026-05-16. These are the empirical numbers feeding Positioning's decision logic. Re-run any test to refresh — results are logged to `Puck.log` as `====== <test> | <summary> ======`.

| Test | Result | Notes |
|---|---|---|
| `butterflyTurn` | **106°/s** (178° in 1.68s) | Slide turn rate — `slideTurnMultiplier` confirmed > 1. |
| `standTurn` | **62°/s** (178° in 2.87s) | Standing rate is ~58% of butterfly. |
| `backSkate` | top speed **5.02 m/s**, reached at **t=2.88s** | Spool-up is long. Travel under 3m averages ~2.5 m/s. |
| `dash` (hold slide after) | **1.54m** total, settles ~0.6s, peak vX **6.00 m/s** | Matches `dashVelocity=6` + `slideDrag=0.2` model. Conservative travel because dashDrag tween brakes hard for the first second. |
| `superSlide` | **3.9m avg** (3.99 + 3.79 across two runs), settles ~4s, peak vX **6.00 m/s** | ~**2.5×** a regular dash for the same 0.125 stamina cost. Recipe: dash → 0.05s slide → 0.10s stand → crouch back. Standing kills the dashDrag tween, body coasts under slideDrag=0.2 instead of dashDrag=5. |
| `chainDash` | **5 dashes**, **5.77m** peak, peak vX **20.80 m/s**, stamina exhausted in ~150ms | Burst over ~150ms; total time-to-settle ~2.6s. Got 5 dashes, not the theoretical 8 — something else gates beyond `Stamina < dashStaminaDrain` (probably `canDash` interaction during `dashDragTime`). Worth investigating before Positioning leans on chain bursts. |

### Recovery cost table (per measured constants)

For a goalie displaced by ΔX (lateral, facing puck) or ΔZ (depth, facing puck):

| Distance | Best lateral option | Cost | Approx. time |
|---|---|---|---|
| < 2m | 1 dash + brake | 0.125 stamina | ~0.5s |
| 2–4m | 1 super-slide | 0.125 stamina | ~1.5s useful travel |
| 4–6m | 2 super-slides (sequential) | 0.25 stamina | ~3s |
| 6–10m | chain burst (5 dashes) | 0.625 stamina + regen lockout | ~2.6s |
| > 10m | chain burst + super-slide chase | full stamina | ~5s+ |

Depth recovery (ΔZ) needs `MoveInput.y` while **standing** (MoveBackwards is gated on `!IsSliding`). Top speed 5 m/s but 2.9s to spool — short corrections (< 1m) take ~0.5s, longer (3m) ~1.2s.

## Tuning knobs (all on `GoalieAINew`)

| Header | Field | Default | Effect |
|---|---|---|---|
| Mode | CurrentMode | Saving | Which mode the brain runs. |
| Net Geometry | NetCenterZAbs | 40.23 | \|Z\| of the team's own net center. |
| Net Geometry | DefaultDepth | 2.0m | Distance off the goal line. Pulled out from the goal mouth to cut more angle; spawner hardcodes the same value. |
| Net Geometry | LateralClamp | 1.5m | Hard cap on target X. |
| Net Geometry | PostX | 1.5m | Lateral X of the anchor target. Measured from Unity goal post position; the earlier 0.91m NHL-standard guess didn't match Puck's geometry. |
| Dash Trigger | LateralDashTrigger | 1.0m | \|target X − goalie X\| above this fires a dash. Sized at ~65% of measured slide length D, with built-in margin for the ~0.2m of natural post-slide drift. Math: T ≥ (D + drift)/2 = 0.87m to prevent reverse-dash; 1.0m gives ~0.13m safety margin. The prior 0.75m value was below the oscillation boundary once drift was factored in. |
| Standup Brake | CloseStandupRangeM | 15m | Below this puck distance, Sliding exits to ButterflyBrake instead of Stopping — goalie stays in butterfly while actively braking via StopInput. Stand-up Stopping reserved for far-puck (low shot threat) situations. |
| Butterfly Brake | ButterflyBrakeMinDuration | 0.3s | Minimum time ButterflyBrake holds StopInput before exiting. Long enough that the post-dash HasDashed window clears and AmbientDrag actually becomes stopDrag=2.5 (during HasDashed, the dashDrag tween owns AmbientDrag and StopInput is a no-op). |
| Anchor | AnchorAngleThreshold | 20° | When `atan2(puckDepth, |puckLateral|)` is below this, target switches from puck-to-net line to near-post anchor. Behind-net pucks always anchor regardless. |
| Anchor | AnchorDepth | 0.7m | Depth off goal line for anchor target. Pulls the body back to near the goal mouth (shoulder-to-post). Distinct from DefaultDepth (2m). User noted 0.73m might be a touch tight — easy to tweak. |
| Anchor | AnchorFacingAngle | 60° | Max body tilt off rink-normal when anchoring. Larger than MaxFacingAngle (30°) so the body turns outward toward the puck side, sealing the pad against the post for wraparound block. |
| Anchor | AnchorDashAlignmentThreshold | 0.9 | (=cos 26°) Dash gate's alignment requirement when `ShouldAnchorToPost` is true. Tighter than the normal 0.7 (cos 45°) so the body has to finish rotating through to near-aligned before any dash fires. **CAUSED THE OPEN DEADLOCK** — body settled at anchor pose has `body.right.x ≈ 0.5`, can't satisfy 0.9. See OPEN section. |
| Dash Trigger | DashStaminaFloor | 0.20 | Stamina reserve to keep — body's own check is 0.125. |
| Dash Trigger | DashAlignmentThreshold | 0.7 | (=cos 45°) Default \|body.right.x\| required for a dash to fire (normal save case). |
| Slide-Stop | ApproachThreshold | 0.25m | \|offset\| below this in Sliding → enter Stopping. |
| Slide-Stop | SlidingMaxDuration | 0.9s | Safety cap on Sliding. |
| Slide-Stop | StoppingMinDuration | 0.25s | Minimum stand time — avoids super-slide bug. |
| Slide-Stop | SettleSpeedThreshold | 0.3 m/s | \|linearVelocity.x\| below this counts as settled. |
| Turn / Facing | TurnMaxInputAngle | 30° | Angle at which turn input saturates. |
| Turn / Facing | TurnDeadzoneAngle | 2° | Below this, turn input is zero. |
| Turn / Facing | MaxFacingAngle | 30° | Max body tilt off rink-normal. Keeps body.right.x aligned. |
| Positioning | DepthRepositionTrigger | 0.6m | Saving → Positioning when \|currentDepth − DefaultDepth\| exceeds this. |
| Positioning | DepthDefendTolerance | 0.2m | Positioning → Saving when \|currentDepth − DefaultDepth\| drops below this. Hysteresis gap is 0.4m to prevent flicker. |
| Sprint | SprintTriggerDistance | 5.0m | Any → Sprinting when horizontal distance to saving target exceeds this. Sized as "no plausible lateral-dash recovery." |
| Sprint | SprintExitDistance | 2.5m | Sprinting → Saving below this. 2.5m hysteresis absorbs the final approach momentum. |
| Sprint | SprintTurnTolerance | 15° | Forward input engages only when body is aimed within this angle of the target. Below: turn only. |
| Debug | ShowDebugLines | true | Toggles all three debug visuals. |

## Debug visualization

Three world-space cylinder/cube primitives, all using URP/Lit materials (Standard shader renders pink under URP — same fix as the gauntlet arena).

- **Cyan line**: net center → puck. Pivots as the puck moves; shows the angle line the goalie is supposed to be on.
- **Green pole**: vertical marker at the goalie's *computed target position*. If the goalie were perfectly positioned, the pole would sit at their head. Distance between pole and goalie = positional error.
- **Thought text** (TextMesh anchored ~3m above the goalie's head, billboarded to face Camera.main). Free-text intent line written by `SetThought`. Updated on every decision-relevant event: mode transition, phase transition, dash fire, dash-blocked-by-gate. Sample thoughts:
  - `Holding butterfly`
  - `Want dash (+0.62m) — body misaligned`
  - `Dash LEFT -0.85m, stam=0.81 [oscillating x2]`
  - `SPRINT — 8.4m off target`
  - `Back-skate — depth off 0.83m`
- **Stamina bar** (1m × 0.10m gray background, ~0.13m thick colored foreground, anchored 2.6m above goalie's head, fills left→right):
  - 🟢 green when `stamina ≥ 0.5`
  - 🟡 yellow when `0.20 ≤ stamina < 0.5`
  - 🔴 red when `stamina < 0.20` (dash gate is blocking)
  - Foreground length tucked 12mm in from each end of background so the bar's X-end faces aren't coincident (the original z-fight cause).

Every `FireDash` call also emits a structured log line: `Dash {team} {dir} | stamina={S} goalieX={X} targetX={T} dX={D} puckXZ=({px},{pz}) bodyRightX={r}`. Greppable in `Puck.log` for post-hoc analysis.

## Bugs we hit and the fix for each

1. **Chat command never fired.** `command == "/goalienew"` failed against the user-typed `/goalieNew`. Fixed with case-insensitive `string.Equals(..., OrdinalIgnoreCase)`.
2. **Spawn launched into the air.** `Server_SpawnCharacter` doesn't zero rigidbody velocity, and the prefab's rigidbody carries some inherited motion that PhysX amplifies on collider overlap with the net frame. Fixed with `Server_Teleport` (zeros linear+angular velocity, syncs Rigidbody.position, teleports stick) immediately after spawn, plus a `BotSpawnSettler` window (`isKinematic=true` + AI disabled for 0.2s) to ensure PhysX can't react to any residual overlap.
3. **Red goalie still launched intermittently after Server_Teleport.** Inherited velocity alone wasn't the culprit; spawn-frame collider overlap was. The kinematic settle (item 2) covers this.
4. **Dashes "fired" but body never moved.** Discovered the input system's dash path is purely event-driven: `Client_DashLeftInputRpc` is the only thing that fires `Event_Server_OnPlayerDashLeftInput`, and it gates on `ShouldChange` (ClientValue vs ServerValue). Setting `DashLeftInput.ServerValue` from server code never triggers the event. Fixed by calling `body.DashLeft()` / `body.DashRight()` directly — these are server-guarded and bypass the input layer entirely.
5. **Dashes drained stamina to zero in ~3s, then "fired" silently.** With cycle ≈ 0.4s, 2.5 dashes/sec drained stamina (0.125 × 2.5 = 0.31/sec) much faster than regen (0.1/sec). `DashLeft`/`Right` silently return if `Stamina < dashStaminaDrain`. Fixed with `DashStaminaFloor = 0.20` gate that keeps a reserve.
6. **Goalie dashed but didn't translate.** Body rotated to face puck close to the depth plane, leaving `body.right.x` near 0 — dash impulse went along Z, not X. Fixed with `DashAlignmentThreshold = 0.7` gate AND a facing clamp (`MaxFacingAngle = 30°`) so the body never rotates that far off the rink-normal.
7. **Overshoot oscillation: dash → past target → reverse dash → past target → repeat until stamina out.** With low `slideDrag = 0.2` the body coasts for ~6 seconds before naturally dropping below 0.3 m/s. Fixed with the Stopping phase: stand up briefly (≥0.25s) to apply `stopDrag = 2.5` which actually kills the velocity.
8. **Super-slide on rapid stand→crouch.** User-discovered game bug: standing then crouching instantly produces a large lateral burst. Fixed by enforcing `StoppingMinDuration = 0.25s` in the state machine — we never re-engage butterfly faster than that. (Noted as a *future mechanic* for fast repositioning in Positioning mode.)
9. **Debug visuals rendered pink.** Unity primitives ship with the Standard shader; Puck is URP. Fixed by constructing URP/Lit materials explicitly — same fix `RinkVoid` uses for the gauntlet arena.
10. **Stamina bar z-fighting at the bar ends.** Foreground cube was the same X-length as background and centered identically, so their left/right faces were coincident. Fixed by tucking the foreground's X-extent inward by 12mm on each end so the faces never share an X plane.
11. **Wraparound stick→net launch.** Original wraparound facing was along ±X (perpendicular to the goal line). When the puck crossed centerline behind the net, the post-side flipped and the body had to rotate 180° from +X facing to -X facing. The rotation routed through the net direction (toward +Z for Blue), swinging the stick through the goal frame and triggering a PhysX separation impulse that launched the body across the rink. Fixed by reusing Normal saving's clamped-toward-puck facing in wraparound — body forward never has a positive component along `-InRinkDirection`, so the stick can't swing through the net. Post-side hysteresis (±0.3m dead-band) added separately to prevent lateral-target flicker around X=0.

## Insights from user goalie testing

- **Crouch-instant-dash works.** The user verified you can fire a dash on the same frame you press crouch — no warmup needed. Our original assumption of a 0.25s "be in slide before dashing" was wrong. The only requirement is `IsSliding.Value == true` at the moment `DashLeft/Right` is called.
- **Spam limit ~5 dashes/sec.** Burst cap, then stamina forces a pause. Matches the math (`0.125 × 5 = 0.625/sec` vs `0.1/sec` regen).
- **Standing→quick-crouch produces a "super-slide".** Empirically a much larger lateral travel than a normal dash. Likely a bug — possibly residual dash velocity not being fully cancelled when slide re-engages. *Mechanic candidate* for Positioning mode's fast-return option.
- **Goalie should never face backwards.** No practical scenario justifies it. Even on a wraparound the right pose is post-hugging perpendicular to the goal line, not facing into the net.

## Positioning mode v1 — depth recovery

Implemented in `GoalieAINew.cs` as a sibling state to Saving, with hysteresis-gated arbitration.

### Mode arbitration

In `Update`, before dispatch, re-evaluate `CurrentMode` each frame:
- **Saving → Positioning** when `|currentDepth - DefaultDepth| > DepthRepositionTrigger` (default 0.6m).
- **Positioning → Saving** when `|currentDepth - DefaultDepth| < DepthDefendTolerance` (default 0.2m).

The 0.6m / 0.2m gap is the hysteresis — large enough that a single dash overshoot won't immediately flip back. Without hysteresis the modes would flicker on every frame near the boundary.

### Behavior (Positioning)

Each frame:
1. **Stand up**: `SlideInput = false`. Required for `MoveBackwards`/`MoveForwards` to take effect (gated on `!IsSliding`).
2. **Face the puck**: same turn calculation as Saving — `MoveInput.x = clamp(signedAngle / TurnMaxInputAngle)`.
3. **Skate-or-brake**: compute `vTowardTarget` (velocity component pointed at target depth). If `vTowardTarget > 0.5 m/s` AND momentum will carry the body into the depth dead-zone (`distToTarget ≤ vTowardTarget/2.5 + DepthDefendTolerance`), slam the brakes: `StopInput = true`, `MoveInput.y = 0`. Body coasts under `stopDrag = 2.5` and lands at target with v ≈ 0. Otherwise skate: `MoveInput.y = -sign(depthError)`.

The brake-before-target rule is the back-skate-loop fix. Without it, the body skates at top speed (~5 m/s) and overshoots by up to 2m before reversing — guaranteed oscillation. With it, the body decelerates over the last ~stoppingDist meters and stops on the dead-zone. The 0.5 m/s floor avoids braking from a near-stop where the body wouldn't make it.

### What v1 doesn't do (yet)

- **Lateral repositioning via super-slide.** Saving's dash loop handles small offsets; big lateral displacement (post-collision) still oscillates.
- **Drift cancellation.** Currently the Stopping phase of Saving handles residual velocity via `stopDrag`. There's no explicit drift detector outside that.
- **Cost-function dispatch.** The five-branch decision tree from the original sketch isn't implemented — v1 only handles the depth dimension. Add when lateral recovery is built.

## Future: Positioning v2

Once v1 proves out in real games, extend with:

### Lateral recovery via super-slide

When `|currentX - targetX| > LateralRepositionTrigger` (e.g., 2m) AND `stamina > 0.125`: execute one super-slide toward target. Recipe (see `GoalieMeasure.cs`):
1. Already in slide (we are — Saving holds butterfly).
2. Fire `DashLeft`/`DashRight` toward target.
3. Hold slide 0.05s (let impulse establish).
4. `SlideInput = false` for 0.10s (cancels dashDrag tween).
5. `SlideInput = true` (coast under slideDrag=0.2 — ~3.9m of travel).

This costs the same stamina as a regular dash but covers 2.5× the distance — ideal for one-shot big lateral fixes.

### Full decision tree

```
if (|ΔX| < latε && |ΔZ| < depthε): back to Saving
elif (|ΔZ| > depthTrigger): back-skate (current Positioning v1)
elif (|ΔX| in [2m, 4m] && stamina ok): super-slide
elif (|ΔX| in [4m, 6m] && stamina ok): 2 sequential super-slides
elif (|ΔX| > 6m && stamina > 0.625): chain-burst (5 dashes)
else: best-effort single dash
```

Thresholds come from the "Recovery cost table" above — re-measure if body physics change.

### Drift cancellation

When the body has unwanted lateral or longitudinal velocity (post-collision, etc.):
- **Forward drift (toward attacker)**: Stand up + `MoveInput.y = -1`. `stopDrag` plus the active back-skate input decelerate quickly.
- **Backward drift (toward own net)**: Stand up + `MoveInput.y = +1`.
- **Overcompensation**: if the counter-input has flipped the velocity sign, release input and re-crouch to butterfly. Body's `stopDrag` plus minimal slideDrag will settle it.

This is the same pattern a real goalie uses — small corrective taps, not held inputs. The brain doesn't have to be predictive, just reactive with hysteresis.

### Chain-dash gate investigation

`/goalieMeasure chainDash` only got 5 dashes from full stamina, not the theoretical 8 (1.0 ÷ 0.125). Something gates beyond `Stamina < dashStaminaDrain` — likely a `canDash` interaction during `dashDragTime`. Before Positioning v2 leans on chain bursts as a recovery option, instrument `body.canDash` per frame during a chainDash run and figure out what's blocking the trailing 3 dashes. If it's a hard cooldown the recovery cost table needs updating.

## Future: Elite stick-to-puck saves

After Positioning is in. Pieces:

- **Predict shot trajectory** when a player winds up: read player's stick state + puck position + player's velocity, project where the puck will travel after release.
- **Move the stick blade to the intercept point**, not just to "near the puck on the ice." Uses the inverse-math stick aim pattern from `CHASER_HANDOFF.md` §9 — pitch/yaw on `StickRaycastOriginAngleInput`.
- **Stick height for high shots** vs ground for low shots — needs vertical aim component, not just horizontal-only like chaser/defender currently do.
- **Glove/blocker positioning** — if those are separate input concepts (haven't read that code yet), they'd be additional inputs to drive.

Out of scope until the goalie can stay in position long enough for shot-blocking math to matter.

## Future: Goalie testing scenarios

Once positioning is solid, a few scenario ideas pair well with the existing scenario framework (`Scenarios/`):

- **Slot shot drill**: chaser-style bot spawns with a puck, drives the slot, takes a shot. Measures goalie's save % and positioning during shots.
- **Cross-ice pass + one-timer**: two bots, a pass across the slot, a quick shot. Stress-tests lateral dash speed.
- **Wraparound drill**: chaser bot circles behind the net with a puck. Tests wraparound mode + post-hugging behavior.
- **Goalie gauntlet**: variant of the existing gauntlet but with shooters instead of skaters. Measures sustained save rate over a continuous wave.

## Cleanup TODO once Positioning is in

- Delete `AI/GoalieAI.cs` (legacy 551-line dash-based version).
- Delete `Patches/BotInputPatch.cs` (movement and dash patches no longer needed if no bot is registered in `FakePlayerRegistry`).
- Remove `IsFake` filter from `Patches/PlayerSearch.cs` and `Patches/PlayerPatch.cs` (if nothing else uses it).
- Delete `Utilities/FakePlayerRegistry.cs` (or shell it out as a no-op).
- Remove `BotSpawning.SpawnFakePlayer` and the legacy auto-spawn loop in `DetectPositions.Update`.
- Add the new goalie clientId range to `Patches/ReplayRecorderPatch`'s filters so goalies on the ice during goal recordings work correctly.

Stage these as separate small PRs — same pattern the chaser/defender migration suggests.
