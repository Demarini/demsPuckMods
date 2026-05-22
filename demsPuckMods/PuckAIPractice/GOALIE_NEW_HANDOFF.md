# Goalie (New) — Handoff

> **READ FIRST.** Before changing code, ask the user:
> 1. After the most recent iteration (AnchorDepth=1.0m, AnchorFacingAngle=70°, AnchorTransitDepthAngleScale=18°/m, AnchorTransitDepthTrigger=100m effectively disabling Positioning during diagonal dash, StickSideAngleCap=65° on left post for righty default, Emergency counter in Defending) — does the goalie feel like it gets into position cleanly when puck moves behind net? Does the stick still collide with the net frame disastrously?
> 2. Did the "rotate + diagonal dash to anchor" flow replace the prior "back-skate to center then dash over" behavior?
> 3. Are post-to-post transitions smooth? Any overshoot leaving a visible gap that the angle boost doesn't cover?
>
> Don't change code before knowing the answers to those — several iterations have layered behavior that interacts.

## Status (2026-05-20)

`/goalieNew blue|red|both` spawns a fully physics-driven goalie bot on the named team(s) at depth 2m off the goal line, facing the rink. The bot holds butterfly continuously, tracks the puck with continuous rotation, fires real `DashLeft`/`DashRight` impulses (server-side, bypassing the event-driven RPC dash path), chains dashes during post-to-post transitions, and rotates to outward sealing poses when at the post.

**Three-tier mode arbitration** runs every frame before dispatch:
- **Sprinting** (top priority) — emergency recovery for displacement > `SprintTriggerDistance` (5m). Stands, faces the target (not the puck), forward-skates at top speed (~5 m/s). Exits at `SprintExitDistance` (1.0m) — long hysteresis so Sprint covers basically the whole distance instead of handing off to lateral dashes at 2.5m. Locks out depth arbitration while active.
- **Positioning** — depth recovery via back-skate. Triggered when `|depthError| > DepthRepositionTrigger` (0.6m) **AND puck is farther than `CloseStandupRangeM` (15m)** (or in anchor mode). Suppressed during anchor + Transit + lateral dash needed (effectively-infinite trigger).
- **Saving** — default. Four-phase Defending → Sliding → (Stopping | ButterflyBrake) cycle, with chained dashes from Sliding for anchor Transit.

**Two anchor sub-phases** within Saving:
- **AnchorTransit** — body angled outward at `AnchorTransitFacingAngle` (10°) + depth-driven boost (`+depthError × 18°/m`, capped at 45°). Dashes fire diagonally so each dash gains both lateral X and depth Z.
- **AnchorSet** — body at outward seal pose `AnchorFacingAngle = 70°` + overshoot/undershoot boost (`+|signedGap| × 50°/m`, capped at 85° general / 65° on stick-side post).

**Top-of-frame emergency counter** detects when the body is at rest in Defending and getting pushed away from the target by >2 m/s. Overrides input to stand up + StopInput + counter-direction MoveInput.y to brake the impulse. Tightly scoped to no-recent-dash (1s lockout) and Defending phase only so legitimate dash coast isn't interrupted.

**Diagnostic overlay**: a floating text line above the stamina bar shows the goalie's current "thought" (intent + reason). Same string is logged on change via `SetThought`. Oscillation detection counts dashes that sign-flip within 1.5s and includes the streak in the dash thought (`[oscillating x3]`). Sub-phase transitions emit "Anchor transit (side) — Xm to post", "Anchor set — at post" / "overshoot Xm" / "undershoot Xm, sealing", and emergency counter emits "Emergency counter — v Xm/s away, forward-skating".

A measurement harness (`/goalieMeasure <test>`) drives scripted tests at center ice to calibrate body physics. See "Measured constants" below.

Branch: `tm/defenderBot`. Built and deployed locally; not pushed.

## OPEN — known rough edges

1. **Stick-net collision still occasionally launches the body.** The `StickSideAngleCap = 65°` on the left post (for default righty goalies) reduces the angle that can swing the stick into the net frame, but doesn't fully prevent the issue when the body is mid-rotation. A proper fix would track angular velocity and counter-rotate when the body is rotating toward a known-bad angle. Deferred.
2. **Course-correction sometimes routes via opposite post.** User reported this happens occasionally. Probable causes: `_lastPostSide` flipping due to puck wobble across centerline behind the net (PostSideHysteresis = 0.3m may be too tight), OR chain-dash overshoot triggering sub-phase oscillation. Hasn't been definitively reproduced in logs.
3. **Anchor undershoot leaves a wraparound gap.** Dashes are 1.54m exactly — no fine adjustment possible. After a dash, body may land 0.2-0.5m short of post. Angle boost partially compensates, but geometrically the pad can't reach a goal-line wraparound puck at z=40.23 when body is at 1m depth (z=39.23). Trade-off accepted by user.
4. **Sliding-phase emergency counter not implemented.** Current counter only runs in Defending. Body can't recover from a stick-collision push that happens during Sliding (legitimate dash coast and bad push look the same mid-slide). Would need angular velocity tracking or velocity-direction analysis to distinguish.
5. **Stick-to-puck saves not implemented.** Stick stays where the game's PID puts it. No predictive aim. Lowest priority — positioning has to be reliable first.

## What works

- Spawn at `DefaultDepth = 2m`. `BotSpawnSettler` prevents launch-on-spawn.
- Continuous butterfly + face-the-puck/post rotation. `MoveInput.x` turns the body at `slideTurnMultiplier` rate.
- Lateral dashes via direct `body.DashLeft()`/`body.DashRight()` (bypass the event-driven input dash, which only fires on client RPCs).
- Four-phase Saving cycle: Defending → Sliding → (Stopping | ButterflyBrake) → Defending.
- Chain-dash from Sliding when in anchor Transit + lateral speed has decayed under 1.5 m/s — collapses the ~1.5s normal Sliding+Brake gap between dashes to ~0.3s. Saves ~1s on post-to-post.
- Three-tier mode arbitration with hysteresis on all transitions.
- **Anchor Transit/Set sub-phase design** with signed-gap hysteresis (Set→Transit at >1.0m short of post, Transit→Set at within 0.7m incl. overshoot). Set transition happens mid-slide so the outward rotation runs *in parallel* with the brake.
- **Diagonal dash for anchor entry**: depth-scaled Transit angle (10° + depthError × 18°/m, capped 45°) so dashes from `DefaultDepth` cover both lateral and depth in one motion. Positioning fully suppressed during the lateral dash phase.
- **Set angle boost** for both overshoot AND undershoot (`|signedGap| × 50°/m`, capped 85° general, 65° on stick-side post) — body rotates further outward when off-post to maximize wraparound coverage.
- **Emergency push counter** at top of Update detects unexpected velocity away from saving target (in Defending only, with 1s post-dash lockout) and overrides input to stand + brake + counter-direction skate.
- Post-side hysteresis (`PostSideHysteresis = 0.3m`) prevents anchor target flicker around X = 0.
- Sprint mode: for displacements > 5m, stands, faces TARGET (not puck), forward-skates at top speed. Exit at 1m (was 2.5m) — Sprint covers basically the whole recovery.
- Diagnostic overlay: floating `TextMesh` shows current "thought" + stamina bar above goalie's head.
- Debug visualization: cyan line (net→puck), green pole (target), stamina bar.
- `/puckTo <preset>` teleport command for scripted scenarios.
- Bot customization, robot look (`BotRobotLookPatch` range widened), permanent topple immunity (`BotTopplePreventer`).

## What's NOT built yet

- Active save behavior (stick-to-puck aim, glove/blocker positioning).
- Multi-puck handling (targets closest puck to own net).
- Replay compatibility (`ReplayRecorderPatch` doesn't cover goalie clientId range 10M+).
- Sliding-phase emergency counter.
- Angular-velocity counter (anti-over-rotation for stick collision).
- Chain-dash gate investigation. `/goalieMeasure chainDash` got 5 dashes from full stamina, not theoretical 8. Worth investigating before leaning on chain bursts.

## Iteration log

**2026-05-20 (latest):** AnchorDepth 0.7 → 1.0m (more clearance from net frame). AnchorFacingAngle 60° → 70°. AnchorTransitDepthAngleScale 12 → 18°/m. AnchorTransitFacingAngleMax 40° → 45°. AnchorOvershootAngleMax 80° → 85°. AnchorTransitDepthTrigger 1.5m → 100m (effectively disables Positioning during anchor + Transit + needsLateralDash). Added `StickSideAngleCap = 65°` on stick-hand-side post (left for righties, controlled by `IsRightHandedGoalie = true`). Added top-of-frame `TryEmergencyCounter` in Defending phase to brake unexpected impulse-push velocities.

**2026-05-19:** Sub-phase hysteresis changed from unsigned `|lateralGap|` to signed `signedGap`. AnchorSetThreshold raised 0.2 → 0.7m and AnchorTransitTrigger 0.5 → 1.0m so the body drops into Set earlier — pre-rotation to outward Set angle happens *during* the post-dash coast instead of waiting for full brake. Set-angle boost extended to undershoot (not just overshoot). SprintExitDistance 2.5 → 1.0m so Sprint covers more of the recovery.

**2026-05-18:** Added depth-driven Transit angle scaling (`AnchorTransitDepthAngleScale = 12°/m`) and `AnchorTransitFacingAngleMax = 40°` so anchor entry from `DefaultDepth` does a diagonal dash combining lateral + depth motion instead of a back-skate-then-dash sequence. Added `PositioningPushVelocityThreshold = 1.0m/s` so Positioning brakes unwanted outward velocity with StopInput. Added `AnchorOvershootAngleScale = 50°/m` to seal the wraparound gap when dashes overshoot the post. Added "anchor transit/set" thoughts.

**2026-05-17:** Chain-dash from Sliding (`AnchorTransitChainSpeedThreshold = 1.5m/s`) — dash 2 fires directly from Sliding when lateral velocity has decayed, instead of going Sliding→Brake→Defending→dash. Saves ~1s on post-to-post.

**2026-05-16:** Transit/Set sub-phase design. Added `AnchorSubPhase` enum, `AnchorTransitTrigger`/`AnchorSetThreshold` hysteresis, `AnchorTransitFacingAngle = 10°` (then 25°, now 10° with depth boost). Removed deadlock-causing `AnchorDashAlignmentThreshold` field. Added `AnchorDashAngleTolerance = 8°` "wait for rotation" gate so dashes fire only after body has reached Transit pose. Added detailed thought messages in Defending phase.

## File layout

All under `demsPuckMods/PuckAIPractice/GoalieNew/`:

| File | Role |
|---|---|
| `GoalieRegistryNew.cs` | Parallel registry, clientId base **10_000_000+** to stay clear of chaser (8M+), defender (9M+), legacy goalie (7777777/8). |
| `GoalieSpawnerNew.cs` | Server-side spawn/despawn. Computes explicit spawn pose, attaches `GoalieAINew` + `BotTopplePreventer` + `BotSpawnSettler`. |
| `GoalieAINew.cs` | The brain. Mode enum, AnchorSubPhase enum, Saving's state machine, Positioning, Sprinting, mode arbitration, pose calc (Transit + Set + Normal), emergency counter, debug visualization. |
| `GoalieCommandPatchNew.cs` | Harmony prefix on `VoteManagerController.Event_Server_OnChatCommand` parsing `/goalieNew` and `/goalieMeasure`. |
| `GoalieMeasure.cs` | Scripted measurement harness. |
| `PuckTeleportCommandPatch.cs` | `/puckTo` chat command. |

Other touched files:
- `InitializePuckAI.cs` — `BotSpawning.SuppressAutoGoalieSpawn = true`.
- `Patches/BotRobotLookPatch.cs` — upper bound widened to 11M.
- `Utilities/BotSpawnSettler.cs` — kinematic + AI disabled for 0.2s post-spawn.

## Architecture

### Separate registry — `GoalieRegistryNew`

ClientId base 10M+. New goalies use *real physics* and appear in `PlayerManager.GetPlayers`, so they must NOT register in `FakePlayerRegistry`.

### Dashes go through the body method, not the input system

`body.DashLeft()` / `body.DashRight()` called directly. The input-driven dash path (`DashLeftInput.ServerValue = true`) does nothing on server — the dash event only fires on RPC from a real client.

### Mode enum

```csharp
public enum GoalieMode { Saving, Positioning, Sprinting }
```

### Saving state machine

```
Defending → fire dash → Sliding → brake on approach/overshoot →
(close-puck) ButterflyBrake | (far-puck) Stopping → Defending → …
```

With chain-dash shortcut: `Sliding → dash again (in anchor Transit, lateral speed decayed) → Sliding (restart timer)`.

### Anchor sub-phase logic (`ComputeSavingPose`)

```csharp
if (ShouldAnchorToPost(...)) {
    target = postX * _lastPostSide @ AnchorDepth
    signedGap = (target.x - goalie.x) * _lastPostSide  // + = short, − = past
    if Set && signedGap > AnchorTransitTrigger (1.0m) → Transit
    if Transit && signedGap ≤ AnchorSetThreshold (0.7m) → Set

    // Transit: aggressive depth-scaled outward angle for diagonal dash
    effectiveTransitAngle = clamp(10° + depthError × 18°/m, 10°, 45°)

    // Set: outward seal pose, boosted by lateral offset
    setAngleCap = isStickSidePost ? 65° : 85°
    effectiveSetAngle = min(setAngleCap, 70° + |signedGap| × 50°/m)

    // Facing bias: when puck near centerline, bias toward _lastPostSide
    // to avoid the ComputeClampedFacing degenerate-axis case returning
    // straight forward
    facingPuck = |puck.x| < 0.5 ? (_lastPostSide × 0.5, puck.y, puck.z) : puck
    facing = clamped(facingPuck, sub-phase angle)
}
```

### Mode arbitration (`UpdateModeArbitration`)

```csharp
if distToTarget > 5m → Sprinting
if Sprinting && distToTarget < 1m → Saving

// Anchor depth correction suppressed during diagonal dash
recentDash = (Time.time - _lastDashTime) < 1.5s
needsLateralDash = anchoring && |target.x - goalie.x| > 1.0m
suppressTransitDepth = anchoring && Transit && (recentDash || needsLateralDash)
anchorDepthTrigger = suppressTransitDepth ? 100m (off) : 0.6m

if anchoring && depthError > anchorDepthTrigger → Positioning  // asymmetric
if !anchoring && |depthError| > 0.6m → Positioning  // symmetric
```

### Emergency counter (top of `Update`)

```csharp
// Only in Defending, no recent dash, body at rest
if CurrentMode != Saving || _phase != Defending → skip
if recent dash within 1.0s → skip
if |toTarget| < 0.2m → skip (already at target)
if |vel| < 1.5m/s → skip (not moving)
if vAwayFromTarget < 2.0m/s → skip (not actually pushed)

// Engage: stand + StopInput + opposite-key skate
SlideInput = false; StopInput = true
MoveInput.y = sign(forward-component of toTarget)  // skate toward target
```

### Spawn safety — `BotSpawnSettler`

After `Server_SpawnCharacter` + `Server_Teleport`: kinematic for 0.2s, AI disabled for 0.2s. Prevents PhysX-launch-on-spawn from collider overlap with net frame.

## Physics knobs we discovered (from `PlayerBodyV2`)

| Field | Value | Role |
|---|---|---|
| `dashVelocity` | 6 m/s | Instant velocity change applied along body-local right. |
| `dashStaminaDrain` | 0.125 | Drained per successful dash. |
| `dashDrag` | 5 | Initial AmbientDrag right after a dash. |
| `dashDragTime` | 1s | Tween duration from `dashDrag` → 0. |
| `slideDrag` | 0.2 | AmbientDrag while sliding (no active dash). Very low. |
| `stopDrag` | 2.5 | AmbientDrag while standing with StopInput=true. The brake. |
| `staminaRegenerationRate` | 10 | Stamina regen = 0.1/sec. |

Body's drag formula precedence: `HasFallen > HasDashed > IsStopping > IsSliding > 0`.

## Measured constants (per `/goalieMeasure` runs)

| Test | Result | Notes |
|---|---|---|
| `butterflyTurn` | **106°/s** | Slide turn rate. |
| `standTurn` | **62°/s** | Standing rate. |
| `backSkate` | top **5.02 m/s** at t=2.88s | Spool-up is long. |
| `dash` | **1.54m** total, settles ~0.6s, peak vX **6.00 m/s** | Matches `dashVelocity=6` + `slideDrag=0.2` model. |
| `superSlide` | **3.9m avg**, settles ~4s | ~2.5× regular dash for same stamina. Not used by current AI. |
| `chainDash` | **5 dashes**, **5.77m peak**, peak vX **20.80 m/s** | Got 5 dashes, not theoretical 8 — some other gate fires beyond stamina. |

## Tuning knobs (all on `GoalieAINew`)

| Header | Field | Default | Effect |
|---|---|---|---|
| Mode | CurrentMode | Saving | Initial mode. |
| Net Geometry | NetCenterZAbs | 40.23 | \|Z\| of own net center. |
| Net Geometry | DefaultDepth | 2.0m | Distance off goal line in Normal save. Spawner hardcodes same value. |
| Net Geometry | LateralClamp | 1.5m | Hard cap on target X for Normal save. |
| Net Geometry | PostX | 1.5m | Lateral X of the anchor target. |
| Dash Trigger | LateralDashTrigger | 1.0m | \|target X − goalie X\| above this fires a dash. |
| Dash Trigger | DashStaminaFloor | 0.20 | Stamina reserve. |
| Dash Trigger | DashAlignmentThreshold | 0.7 | (=cos 45°) \|body.right.x\| required to dash. |
| Standup Brake | CloseStandupRangeM | 15m | Below this puck distance, Sliding exits to ButterflyBrake instead of Stopping. |
| Butterfly Brake | ButterflyBrakeMinDuration | 0.3s | Min hold for StopInput after dash. |
| Slide-Stop | ApproachThreshold | 0.25m | \|offset\| below this in Sliding → enter brake. |
| Slide-Stop | SlidingMaxDuration | 0.9s | Safety cap on Sliding. |
| Slide-Stop | StoppingMinDuration | 0.25s | Min stand time. |
| Slide-Stop | SettleSpeedThreshold | 0.3 m/s | "Settled" gate. |
| Turn / Facing | TurnMaxInputAngle | 30° | Turn input saturates at this angle. |
| Turn / Facing | TurnDeadzoneAngle | 2° | Below this, zero turn input. |
| Turn / Facing | MaxFacingAngle | 30° | Normal-save body tilt clamp. |
| Positioning | DepthRepositionTrigger | 0.6m | Saving → Positioning above this depth error. |
| Positioning | DepthDefendTolerance | 0.2m | Positioning → Saving below this depth error. |
| Positioning | PositioningPushVelocityThreshold | 1.0 m/s | Brake unwanted outward velocity during back-skate. |
| Anchor | AnchorAngleThreshold | 20° | atan2(puckDepth, \|puckLateral\|) below this → anchor mode. |
| Anchor | **AnchorDepth** | **1.0m** | Depth off goal line in anchor pose. Bumped from 0.7m for safer stand-up clearance. |
| Anchor | **AnchorFacingAngle** | **70°** | Set-pose outward angle. Bumped from 60° for seal at 1m depth. |
| Anchor | AnchorTransitTrigger | 1.0m | Signed gap above which Set → Transit. |
| Anchor | AnchorSetThreshold | 0.7m | Signed gap below which Transit → Set. |
| Anchor | AnchorTransitFacingAngle | 10° | Base Transit outward angle. |
| Anchor | **AnchorTransitDepthAngleScale** | **18°/m** | Per-meter of depth error added to Transit angle. |
| Anchor | **AnchorTransitFacingAngleMax** | **45°** | Cap on Transit angle (matches dash gate floor). |
| Anchor | AnchorOvershootAngleScale | 50°/m | Per-meter of \|signedGap\| added to Set angle. |
| Anchor | **AnchorOvershootAngleMax** | **85°** | Cap on Set angle (general). |
| Anchor | **IsRightHandedGoalie** | **true** | Determines stick-side post (left for true). |
| Anchor | **StickSideAngleCap** | **65°** | Cap on Set angle on stick-side post (prevents stick-net swing). |
| Anchor | AnchorDashAngleTolerance | 8° | Wait-for-rotation gate — dash fires only when within this many degrees of facingTarget. |
| Anchor | AnchorTransitChainSpeedThreshold | 1.5 m/s | Lateral speed below which Sliding can chain-fire next dash. |
| Anchor | **AnchorTransitDepthTrigger** | **100m** | Effectively disables Positioning during anchor + Transit + needsLateralDash. |
| Sprint | SprintTriggerDistance | 5.0m | Any → Sprinting at this lateral distance to target. |
| Sprint | **SprintExitDistance** | **1.0m** | Sprinting → Saving below this. Was 2.5m. |
| Sprint | SprintTurnTolerance | 15° | Forward input engages only when aimed within this angle of target. |
| Emergency | EmergencyCounterPushThreshold | 2.0 m/s | Velocity-away-from-target above this triggers counter (in Defending only). |
| Emergency | EmergencyCounterSpeedThreshold | 1.5 m/s | Min overall speed for counter to fire. |
| Emergency | EmergencyCounterDashLockout | 1.0s | Time since last dash before counter can fire. |
| Debug | ShowDebugLines | true | Toggles all three debug visuals. |

(Bolded rows are the 2026-05-20 changes.)

## Chat commands

| Command | Effect |
|---|---|
| `/goalieNew blue` | Spawn goalie on Blue. |
| `/goalieNew red` | Spawn goalie on Red. |
| `/goalieNew both` | Spawn one on each team. |
| `/goalieNew clear` | Despawn all. |
| `/goalieNew clear blue` | Despawn just Blue. |
| `/goalieMeasure <test>` | Measurement bot at center ice. Tests: `butterflyTurn`, `standTurn`, `backSkate`, `dash`, `superSlide`, `chainDash`. Logs to `Puck.log`. |
| `/goalieMeasure clear` | Despawn measurement bot. |
| `/puckTo <preset>` | Teleport first live puck. Presets: `slot`, `topSlot`, `blueLineL`, `blueLineR`, `cornerFR`, `cornerFL`, `cornerBR`, `cornerBL`, `behindNet`, `shallowR`, `shallowL`, `center`. Coordinates for Blue end. |
| `/puckTo x z` | Teleport puck to explicit (x, z). Y defaults to ice level. Velocity zeroed. |

Host-only.

## Diagnostic thoughts you'll see in the overlay

- `Holding butterfly` — non-anchor saving, no dash needed.
- `Post sealed (left)` — at left post, body rotated outward, depth fine.
- `Post hold (left) — rotating 35° to seal` — at post laterally, body still rotating.
- `Post hold (left) — depth off +0.85m` — at post + rotated, depth wrong.
- `Anchor transit (left) — 1.65m to post` — sliding toward post.
- `Anchor set — at post` / `overshoot 0.30m` / `undershoot 0.56m, sealing` — sub-phase transitions.
- `Dash LEFT -3.00m, stam=0.81 [oscillating x2]` — dash fire with oscillation streak.
- `Want dash (-1.50m) — rotating (60°)` / `body misaligned` / `still settling` / `low stamina` / `not sliding yet` — dash blocked.
- `Sliding on dash` / `Butterfly brake (StopInput)` / `Standing to brake` — phase transitions.
- `SPRINT — 8.4m off target` / `Sprint complete — within 0.8m` — sprint mode.
- `Coasting in — 0.45m, v=2.1m/s` / `Locking in — depth 0.15m, v=0.20m/s` / `Anchor — too deep (-0.30m), bracing` / `Counter-push — v 2.1m/s wrong way, braking` — Positioning states.
- `Emergency counter — v 3.2m/s away, back-skating` — emergency counter engaged (Defending only).

## Bugs we hit and the fix for each

(Recent only — earlier ones in git history.)

1. **Anchor-to-anchor deadlock (60° pose, dash gate 0.9).** Body settled at outward Set pose couldn't satisfy `body.right.x ≥ 0.9` dash gate. Fixed by introducing Transit/Set sub-phases — body re-orients to forward (Transit, 10°) to dash, only rotates outward (Set, 70°) once at the post.
2. **First dash mid-rotation had large Z drift.** With the simple dash gate (`|body.right.x| ≥ 0.7`), dash fired at body angle ±45° from forward — half the dash impulse went into Z. Fixed by adding `AnchorDashAngleTolerance = 8°` "wait for rotation" gate so dashes fire only after body has reached the Transit pose.
3. **Anchor entry back-skated to center then dashed laterally.** `AnchorTransitDepthTrigger` was 1.5m, so a 2m+ depth gap on entry still tripped Positioning. Fixed by raising the trigger to 100m (effectively disabling Positioning during anchor + Transit + needsLateralDash), letting the diagonal Transit dash handle both X and Z.
4. **Transit angle was flat 10°, leaving 1.3m+ depth gaps after anchor entry.** Added `AnchorTransitDepthAngleScale = 18°/m` so the Transit angle scales with depth error (capped at 45°), giving each dash a real Z component.
5. **Set angle (60°) left a wraparound gap when body was off-post.** Added `AnchorOvershootAngleScale = 50°/m` boost — body angles further outward as `|signedGap|` grows, sealing more of the gap. Cap raised from 80° → 85°.
6. **Stick-net collision launched the body when over-rotating at left post (righty).** Added `StickSideAngleCap = 65°` to limit Set angle on stick-hand-side post. Partial mitigation — still occasionally hits.
7. **Stand-up at the post pushed body off-position (PhysX collider overlap with net frame).** Mitigated by bumping `AnchorDepth` 0.7m → 1.0m for more clearance. Also added `PositioningPushVelocityThreshold = 1.0 m/s` in Positioning to brake the unwanted velocity.
8. **Body sat stuck at lateral undershoot 0.56m, never angling pad.** Sub-phase hysteresis used unsigned `|lateralGap|`, so 0.56m stayed in Transit (under AnchorSetThreshold 0.2m) and no dash fired (under LateralDashTrigger 1.0m). Fixed by switching to signed gap + raising `AnchorSetThreshold` to 0.7m so undershoot drops into Set and triggers the outward angle boost.
9. **Sequential turn-dash-dash-wait-rotate.** Sub-phase transitioned to Set only AFTER body fully settled at post. Fixed by raising `AnchorSetThreshold` — Set transitions during the post-dash coast, so the outward rotation runs in parallel with the brake.
10. **Sprint exited at 2.5m, then dash/brake cycles for last 2.5m.** Lowered `SprintExitDistance` to 1.0m so Sprint covers basically the whole recovery.
11. **Random pushes at rest weren't counteracted.** Added top-of-frame `TryEmergencyCounter` in Defending phase. Scoped to no-recent-dash + Defending so legitimate dash coast isn't interrupted.
12. **Facing went straight forward when puck was dead-center behind net** (ComputeClampedFacing degenerate axis case). Fixed by biasing `facingPuck` toward `_lastPostSide × 0.5m` when `|puck.x| < 0.5m`, so the body always rotates toward the committed post side.

## Insights / things to remember

- **Crouch-instant-dash works.** No warmup needed. Just need `IsSliding = true` when calling `DashLeft/Right`.
- **Standing→quick-crouch produces a "super-slide"** — empirical bug, 2.5× normal dash distance. Avoid by holding `StoppingMinDuration = 0.25s` minimum.
- **Goalie should never face backwards.** The `ComputeClampedFacing` clamp to `±maxAngle` of `InRinkDirection` is the safeguard.
- **Dashes are 1.54m, no fine adjustment possible.** Any positioning logic that wants 0.1-0.5m precision has to accept the gap or use Positioning (back-skate, exposes net briefly).
- **Recovery cost** (regular dash): 0.125 stamina, ~0.5s, 1.54m travel. Chain burst: up to 5 dashes in 150ms, 5.77m peak, drains full stamina.

## Cleanup TODO

- Delete `AI/GoalieAI.cs` (legacy 551-line version).
- Delete `Patches/BotInputPatch.cs` (no more `FakePlayerRegistry` goalie).
- Remove `IsFake` filter from `Patches/PlayerSearch.cs` and `Patches/PlayerPatch.cs` (if nothing else uses it).
- Delete `Utilities/FakePlayerRegistry.cs` or no-op it.
- Remove `BotSpawning.SpawnFakePlayer` and the legacy auto-spawn loop in `DetectPositions.Update`.
- Add new goalie clientId range to `Patches/ReplayRecorderPatch` filters.

Stage as separate small PRs.

## Future ideas (deferred)

- **Sliding-phase emergency counter.** Distinguish "legitimate dash overshoot velocity" from "stick-collision push velocity" by tracking velocity *direction relative to dash impulse direction* — if velocity has perpendicular components after a dash, that's a push.
- **Angular velocity counter.** Track body angular velocity, counter-turn when rotating into a known-bad angle on the stick side.
- **Stick-to-puck saves.** Predict shot trajectory, move stick to intercept. Requires reading shooter winding state + stick aim math from chaser/defender.
- **Super-slide for distance.** Recipe (per `/goalieMeasure`): dash → 0.05s slide → 0.10s stand → crouch back. 3.9m travel for 0.125 stamina. Could replace 2 chain dashes for some scenarios, but body coasts 4s before settling.
- **Timed two-dash post-to-post sequence.** Fire dash 1 at body angle +X°, hold dash 2 until body has rotated symmetrically to -X°. Z drifts cancel, perfect 3m X coverage. More code, but closer to real goalie technique.
