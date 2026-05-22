using UnityEngine;

namespace PuckAIPractice.GoalieNew
{
    public enum GoalieMode
    {
        // Sits at fixed depth, faces puck, dashes laterally to be on the
        // puck-to-net-center line. Body stays in butterfly between dashes
        // and stands up briefly only to brake. Doesn't correct depth —
        // that's Positioning's job.
        Saving,

        // Depth recovery — stands, faces puck, skates fore/aft to return
        // to DefaultDepth. Engaged by hysteresis on |depthError|.
        Positioning,

        // Emergency recovery from large displacement (e.g., knocked into
        // sideboards). Stands, faces the SAVING TARGET (not the puck),
        // forward-skates at top speed until close enough to resume Saving.
        // Highest mode priority — locks out depth arbitration while active.
        Sprinting,
    }

    // Saving mode (per user spec + PlayerBodyV2 reading):
    //
    //   Three-phase cycle:
    //
    //     Defending → fire dash → Sliding → brake on approach/overshoot →
    //     Stopping → settled → Defending → …
    //
    //   Defending: butterfly held, body turns continuously toward the
    //   facing target. When |target X − goalie X| > LateralDashTrigger and
    //   all gates pass (cooldown, stamina, body aligned, IsSliding live,
    //   body settled), fires a real DashLeft/DashRight via the body method
    //   directly (the input system's dash events only fire from client RPCs).
    //
    //   Sliding: butterfly held, dash is coasting under decaying drag.
    //   Exits to Stopping when |offset| < ApproachThreshold (we've reached
    //   the target zone), OR when the sign of the offset flips (we
    //   overshot), OR when SlidingMaxDuration elapses (safety).
    //
    //   Stopping: SlideInput=false. IsSliding goes false → CancelDash and
    //   stopDrag (2.5) kicks in, killing residual velocity fast. Held for
    //   at least StoppingMinDuration so the body fully settles before the
    //   next butterfly cycle. The user warned about a "super-slide" bug:
    //   stand → instant crouch produces a huge lateral burst. Minimum
    //   0.25s in Stopping avoids that. Exits to Defending when both the
    //   minimum duration has elapsed AND |linearVelocity.x| has dropped
    //   below SettleSpeedThreshold.
    //
    //   Two pose modes inside Saving:
    //
    //     Normal — puck in front of the goal line. Target = puck-to-net
    //     line at DefaultDepth. Facing = net→puck direction, CLAMPED to
    //     within ±MaxFacingAngle of the rink-normal so the body never
    //     rotates so far that body.right loses its X alignment (which is
    //     what makes lateral dashes effective).
    //
    //     Wraparound — puck behind the goal line. Target = post on the
    //     puck's side (X = ±PostX). Facing = along world X toward the
    //     puck side, so the goalie faces the direction the attacker
    //     would come from on a wraparound. Body never faces "into" the
    //     net regardless of puck position.
    public class GoalieAINew : MonoBehaviour
    {
        public Player ControlledPlayer;
        public PlayerTeam Team;

        [Header("Mode")]
        public GoalieMode CurrentMode = GoalieMode.Saving;

        [Header("Net Geometry")]
        public float NetCenterZAbs = 40.23f;
        // Distance the goalie sits off the goal line in steady state. 2m
        // pulls the goalie out enough that small-angle puck movement near
        // the slot translates to manageable lateral travel, but not so
        // far that wraparound or behind-net plays become unrecoverable.
        // GoalieSpawnerNew.Spawn hardcodes the same value at spawn — if
        // you change DefaultDepth, change it there too so the goalie
        // doesn't trip Positioning at spawn.
        public float DefaultDepth = 2.0f;
        public float LateralClamp = 1.5f;
        // Lateral X of the goalie center when anchored shoulder-to-post.
        // Measured at ±1.5m by inspecting the actual goal post position
        // in Unity — the earlier 0.91m guess (based on NHL goalmouth)
        // didn't match Puck's geometry.
        public float PostX = 1.5f;

        [Header("Saving — Dash Trigger")]
        // Dash fires when |target X − goalie X| exceeds this. Sized at
        // ~65% of measured slide length D (1.54m × 0.65 ≈ 1.0m).
        //
        // Math: dashing from offset T lands the body at offset T − D on
        // the other side. With natural post-slide drift ε ≈ 0.2m before
        // the body fully settles, the worst-case post-dash offset is
        // |T − D| + ε = (D − T) + ε. For no reverse-dash, this must
        // stay under T:
        //   T ≥ (D + ε) / 2 = (1.54 + 0.2) / 2 ≈ 0.87m
        //
        // We use 1.0m, giving ~0.13m of safety margin above the
        // oscillation boundary. Below 0.87m the goalie pings back and
        // forth on every overshoot; the prior 0.75m value was below the
        // boundary once drift is accounted for.
        //
        // Cost: the goalie sits up to 1.0m off-target in steady state.
        // That's just over goalmouth half-width (0.91m) — the stick is
        // expected to cover the deviation.
        public float LateralDashTrigger = 1.0f;
        // Below this stamina the dash gate blocks. Body's own check returns
        // at < 0.125 silently; we keep a reserve so dashes always succeed.
        public float DashStaminaFloor = 0.20f;
        // |body.right.x| must be at least this for a dash to fire. Below
        // this the impulse strays into Z (out of the crease). cos(45°)=0.707
        // means body forward must be within 45° of perpendicular to X.
        public float DashAlignmentThreshold = 0.7f;

        [Header("Saving — Standup Brake")]
        // Puck distance (horizontal) below which we SKIP the Stopping
        // phase after a slide. Rationale:
        //
        //   Standing up to brake exposes ~the full goalmouth for ~0.25s.
        //   That's a fine cost when the puck is far away and no shot is
        //   imminent — Stopping cuts the next cycle time and re-centers
        //   the body cleanly. But when the puck is close (shooting range),
        //   exposing the net is much riskier than living with a small
        //   amount of residual butterfly drift. The drift fits inside the
        //   LateralDashTrigger deadband so we don't reverse-dash on it.
        //
        // Default 15m is roughly the goalie crease to defending blue line
        // distance — the "shot threat" range in the offensive zone.
        public float CloseStandupRangeM = 15f;

        [Header("Saving — Slide-Stop Cycle")]
        // When |offset| drops below this during Sliding, switch to Stopping
        // to brake. Sized smaller than the dash trigger so we don't
        // immediately re-fire after braking.
        public float ApproachThreshold = 0.25f;
        // Safety cap on Sliding. Dash drag tween is 1s; if neither approach
        // nor overshoot triggers by then, brake anyway.
        public float SlidingMaxDuration = 0.9f;
        // Minimum time in Stopping. User noted: instant stand→crouch
        // produces a "super-slide" bug — body explodes laterally. Need to
        // hold the stand long enough that crouching after isn't instant.
        public float StoppingMinDuration = 0.25f;
        // Absolute lateral speed below this counts as "settled" — used both
        // to exit Stopping AND to allow a dash from Defending. Prevents the
        // dash-overshoot-reverse-dash oscillation by waiting for the body
        // to fully stop before the next impulse.
        public float SettleSpeedThreshold = 0.3f;

        // Minimum time the close-puck active-brake phase holds StopInput
        // before exiting to Defending. Needs to be long enough that the
        // post-dash HasDashed window (~1s) clears, after which AmbientDrag
        // can actually become stopDrag=2.5 (during HasDashed, AmbientDrag
        // is driven by the dashDrag tween and StopInput is a no-op).
        public float ButterflyBrakeMinDuration = 0.3f;

        [Header("Turn / Facing")]
        public float TurnMaxInputAngle = 30f;
        public float TurnDeadzoneAngle = 2f;
        // Max angle the body can be facing off the rink-normal direction
        // (InRinkDirection). Above this, facing target is clamped. Keeps
        // body.right.x ≥ cos(MaxFacingAngle) so lateral dashes stay
        // effective. Also prevents the body from ever facing "backwards"
        // toward the net.
        public float MaxFacingAngle = 30f;

        [Header("Positioning")]
        // Saving → Positioning when |currentDepth − DefaultDepth| exceeds
        // this. Sized larger than typical dash overshoot (~0.1m) so a
        // well-tuned Saving cycle stays in Saving.
        public float DepthRepositionTrigger = 0.6f;
        // Positioning → Saving when |currentDepth − DefaultDepth| drops
        // below this. Hysteresis gap (trigger − tolerance = 0.4m) is wide
        // enough to absorb the body's residual back-skate momentum after
        // input release, so the mode doesn't flicker right at the boundary.
        public float DepthDefendTolerance = 0.2f;

        [Header("Anchor (shallow / behind)")]
        // Angle (in degrees, measured from the goal line) below which the
        // saving target becomes the near post instead of the puck-to-net
        // line projection. Geometry: from the puck, the angle is atan2
        // (depth-into-rink, lateral-from-center). At small angles (puck
        // close to goal line but off to the side), anchoring shoulder-to-
        // post cuts off the entire goal mouth — there's almost no
        // shooting angle for the attacker to exploit. Behind-net pucks
        // (puckDepth < 0) always anchor regardless of this threshold.
        public float AnchorAngleThreshold = 20f;
        // Depth (off the goal line, toward the rink) the goalie pulls
        // back to when anchored to a post. Shoulder-to-post means the
        // body sits near the goal mouth — NOT at DefaultDepth (2m out)
        // like a normal save. Pushed out from 0.7m to 1.0m to leave
        // more clearance from the net frame collider; the prior tight
        // value made stand-up resolutions and stick-net interactions
        // throw the body around easily. Cost: ~0.3m less goal mouth
        // coverage from the post, but pad angle + stick still defend
        // most of the angle a wraparound shooter has.
        public float AnchorDepth = 1.0f;
        // Anchor-mode facing clamp (separate from normal-save MaxFacingAngle).
        // 70° (was 60°) — bumped to compensate for the larger AnchorDepth
        // (1.0m vs prior 0.7m). With body 1m off the goal line, a 60° pad
        // tilt leaves a visible wraparound gap when the body is slightly
        // off the post. 70° plus the overshoot/undershoot boost gets the
        // pad more aggressively across the gap. Body still stays well
        // within the safe rotation half-plane (never past 90° off
        // InRinkDirection), so the stick can't swing through the net.
        public float AnchorFacingAngle = 70f;
        // Right-handed goalies (default) hold the stick on the body's
        // LEFT side. When anchored at the LEFT post, the stick is
        // between the body and the net frame — over-rotation can swing
        // the stick into the net frame collider and launch the body.
        // StickSideAngleCap limits the effective Set angle on the stick-
        // hand-side post to keep the stick clear of the frame. Left-handed
        // goalies get the cap applied to the right post instead.
        public bool IsRightHandedGoalie = true;
        public float StickSideAngleCap = 65f;
        // Hysteresis on signed lateral gap (toward-post − goalieX,
        // re-signed by _lastPostSide so positive = short of post,
        // negative = past post). AnchorSet → AnchorTransit when the
        // body is short of the post by more than AnchorTransitTrigger;
        // AnchorTransit → AnchorSet when the body is within Anchor-
        // SetThreshold of the post (or past it). Threshold is set
        // comfortably above the typical post-dash residual gap (~0.5m)
        // so a body that's done dashing — even if not perfectly pinned
        // to the post — drops into Set immediately and starts rotating
        // outward to seal the wraparound, rather than sitting stuck in
        // Transit with no dash to fire (lateral gap < LateralDashTrigger
        // means no dash, but signedGap > 0.2m would block Set under the
        // old threshold). The 0.3m hysteresis gap prevents Set↔Transit
        // flapping when the body wobbles around AnchorSetThreshold.
        public float AnchorTransitTrigger = 1.0f;
        public float AnchorSetThreshold = 0.7f;
        // Outward clamp angle during the Transit sub-phase. Small (~10°)
        // because dashes fire from this pose under the AnchorDashAngle-
        // Tolerance gate below; with body.right.x ≈ 0.985 at 10°, each
        // dash impulse is almost pure X with only ~0.27m of Z drift per
        // dash (in the toward-net direction, which actually helps the
        // final post seal). Wraparound coverage during the brief transit
        // slide is weaker than a larger angle, but the pad still sweeps
        // the goal line as the body moves across. Set pose uses the
        // larger AnchorFacingAngle (60°) for full near-post and wrap-
        // around coverage at steady state.
        public float AnchorTransitFacingAngle = 10f;
        // Anchor-mode dash gate: dash only fires once body.forward is
        // within this many degrees of facingTarget. Without this gate
        // the dash fires the moment |body.right.x| crosses the 0.7
        // alignment threshold — which happens at body angle ±45° from
        // forward, still mid-rotation. Result: first dash fires from a
        // big outward angle, impulse has a huge Z component, body
        // drifts out of the crease. This gate forces the body to finish
        // rotating to the Transit pose first, so the dash impulse is
        // near-pure X. Trade-off: ~0.6s longer post-to-post (full
        // rotation completes before dash 1). Doesn't apply outside
        // anchor mode — normal saving tracks a moving puck and the
        // body is always "close enough" to its facing target.
        public float AnchorDashAngleTolerance = 8f;
        // Lateral speed below which the Sliding phase may chain-fire a
        // second dash without going through ButterflyBrake. Active only
        // in anchor Transit. The normal cycle (Sliding→Brake→Defending)
        // takes ~1.5s between dashes because Sliding times out (0.9s)
        // and the brake needs ~0.6s to settle below SettleSpeedThreshold
        // (0.3 m/s). Chaining once velocity decays to 1.5 m/s collapses
        // the gap to ~0.3s — about a full second saved per post-to-post.
        // Cost: combined velocity peaks higher (residual + 6 m/s
        // impulse) so total travel may overshoot the 3m post gap by
        // ~0.3-0.5m before the Set rotation closes it back.
        public float AnchorTransitChainSpeedThreshold = 1.5f;
        // Depth-driven Transit angle boost. Each meter of depth error
        // adds this many degrees to the outward facing clamp, so a dash
        // from a goalie 2m out comes in at a steeper diagonal (more Z
        // per dash) than a dash from a goalie already at AnchorDepth.
        // 18°/m (raised from 12) makes the diagonal aggressive enough
        // to close most depth gaps in one or two dashes without needing
        // a separate Positioning back-skate.
        public float AnchorTransitDepthAngleScale = 18f;
        // Cap on the Transit angle. Set to 45° = cos(45°) = 0.707, the
        // floor of DashAlignmentThreshold (0.7). Going past this would
        // start to fail the dash gate, blocking the diagonal dash
        // entirely.
        public float AnchorTransitFacingAngleMax = 45f;
        // Overshoot/undershoot-driven Set angle boost. When the body
        // ends up off the post (signed lateral gap ≠ 0), increase the
        // outward angle to tilt the pad more aggressively across the
        // gap. 85° cap (raised from 80°) gives a bit more seal margin
        // — at the cost of an even smaller body.right.x, meaning the
        // next post-to-post transition starts from a more sideways
        // pose. User accepted this trade-off explicitly.
        public float AnchorOvershootAngleScale = 50f;
        public float AnchorOvershootAngleMax = 85f;
        // In Positioning, when the body is being shoved away from the
        // net (e.g., PhysX resolving a collider overlap with the net
        // frame on stand-up) faster than this, override the back-skate
        // input with StopInput so stopDrag (2.5) brakes the unwanted
        // outward velocity before the body drifts out of position. The
        // back-skate spool-up alone is too slow (~2.88s to top speed)
        // to fight an impulsive push.
        public float PositioningPushVelocityThreshold = 1.0f;

        [Header("Emergency Counter")]
        // Generalized push-counter that runs in Saving Defending (i.e.,
        // body supposed to be at rest in butterfly). If the body's
        // velocity carries it away from the saving target faster than
        // EmergencyCounterPushThreshold, stand up + StopInput +
        // counter-direction MoveInput.y to brake the push impulse
        // before the body drifts out of position. Scoped to Defending
        // because Sliding/ButterflyBrake velocity is legitimate dash
        // coast, and to no-recent-dash so we never trigger on dash
        // overshoot. Mirrors what a human goalie does — when knocked,
        // stand instantly and resist with the opposite key.
        public float EmergencyCounterPushThreshold = 2.0f;
        public float EmergencyCounterSpeedThreshold = 1.5f;
        public float EmergencyCounterDashLockout = 1.0f;
        // While anchoring AND in Transit sub-phase AND a lateral dash is
        // still needed, Positioning is fully suppressed (set to 100m so
        // the trigger is unreachable in practice). The diagonal dash
        // handles depth correction in the same motion as the lateral
        // move — going through Positioning first would back-skate the
        // body to the center of the goal mouth before dashing laterally,
        // which is exactly the "back up to other post then dash over"
        // behavior we're trying to avoid. Any leftover depth gap once
        // the body reaches Set sub-phase is corrected by normal
        // Positioning (with the 0.6m trigger), and stand-up at the
        // post is now safer with the 1m AnchorDepth clearance from the
        // net frame.
        public float AnchorTransitDepthTrigger = 100f;

        [Header("Sprint")]
        // Saving/Positioning → Sprinting when horizontal distance to
        // SAVING TARGET exceeds this. Sized as "no plausible lateral-dash
        // recovery" — Saving's dash cycle handles 0.5–4m via repeated
        // dashes; beyond ~5m it's faster to stand up and skate forward
        // (5 m/s top per `/goalieMeasure backSkate`).
        public float SprintTriggerDistance = 5.0f;
        // Sprinting → Saving when distance drops below this. Lowered to
        // 1.0m (was 2.5m) so Sprint covers basically all of a long
        // recovery in one continuous standing skate. The previous 2.5m
        // exit forced 2-3 dash/brake cycles to close the last few meters
        // — much slower than just continuing to skate. The 4m hysteresis
        // gap to SprintTriggerDistance still prevents bounce-back.
        public float SprintExitDistance = 1.0f;
        // Forward input only engages when the body is aimed within this
        // angle of the sprint heading. Below: turn only (don't sprint
        // sideways and corkscrew). Standing turn rate is 62°/s per
        // `/goalieMeasure standTurn` — a 15° tolerance means at most 0.25s
        // of pure-turn before forward engages.
        public float SprintTurnTolerance = 15f;

        [Header("Debug Visualization")]
        public bool ShowDebugLines = true;

        private enum SavingPhase { Defending, Sliding, Stopping, ButterflyBrake }
        private SavingPhase _phase = SavingPhase.Defending;
        private float _phaseStartTime;
        private float _dashSignAtFire;

        // Anchor sub-phase. Transit: body squared to InRinkDirection so
        // dashes travel cleanly along world X (body.right.x ≈ 1.0). Set:
        // body rotated to ±AnchorFacingAngle outward, "locked" at the
        // post. Transitions are gated by AnchorTransitTrigger /
        // AnchorSetThreshold on |goalieX − targetPostX|. Default Transit
        // so the very first anchor entry doesn't already commit to an
        // outward pose before the body has reached the post.
        private enum AnchorSubPhase { Transit, Set }
        private AnchorSubPhase _anchorSubPhase = AnchorSubPhase.Transit;

        // Last committed post side in Wraparound. Holding this across frames
        // with a hysteresis band (puckPos.x must clear ±PostSideHysteresis)
        // prevents the lateral target from snapping post-to-post whenever
        // the puck wobbles near X=0 behind the net.
        private float _lastPostSide = 1f;
        private const float PostSideHysteresis = 0.30f;

        private GameObject _angleLine;
        private GameObject _targetMarker;
        private GameObject _staminaBarBg;
        private GameObject _staminaBarFg;
        private GameObject _thoughtTextObj;
        private TextMesh _thoughtText;

        // Free-text "what am I doing and why" string. Set at every decision
        // point (mode transitions, phase transitions, dash fires, dash
        // blockers). SetThought dedups and logs only on change — so the
        // log gives a clean stream of intent changes without per-frame
        // spam. The string is also displayed above the stamina bar.
        private string _currentThought = "";

        // Oscillation detection: if successive dashes flip sign within
        // OscillationWindow, increment the streak so the user can spot
        // a goalie that's pinging back and forth between two targets.
        private float _lastDashSign;
        private float _lastDashTime = -1000f;
        private int _oscillationStreak;
        private const float OscillationWindow = 1.5f;

        // 1m wide horizontal bar floating above the goalie's head. The
        // foreground is sized slightly larger in cross-section than the
        // background so the two cubes never share a face — no z-fighting.
        // The foreground length is also tucked inward from the background
        // by BarEndTuck so fg's left/right faces aren't coincident with
        // bg's left/right faces (the original z-fighting was at the bar
        // ends because both shared the same X extent).
        private const float StaminaBarWidth = 1.0f;
        private const float StaminaBarBgCrossSection = 0.10f;
        private const float StaminaBarFgCrossSection = 0.13f;
        private const float StaminaBarOverhead = 2.6f;
        private const float BarEndTuck = 0.012f;  // each end tucked in 6mm
        // Thought text sits 0.35m above the stamina bar (i.e., ~3m above
        // the goalie's head) so it doesn't overlap the bar.
        private const float ThoughtOverhead = StaminaBarOverhead + 0.35f;

        private Vector3 NetCenter =>
            new Vector3(0f, 0f, Team == PlayerTeam.Blue ? NetCenterZAbs : -NetCenterZAbs);

        // Unit vector from net into the rink (toward attackers).
        private Vector3 InRinkDirection =>
            new Vector3(0f, 0f, Team == PlayerTeam.Blue ? -1f : 1f);

        void Start()
        {
            Debug.Log($"[GoalieNew] AI started for {Team} goalie (clientId={ControlledPlayer?.OwnerClientId})");
            _phaseStartTime = Time.time;
            if (ShowDebugLines) CreateDebugVisuals();
        }

        void OnDestroy()
        {
            if (_angleLine != null) Destroy(_angleLine);
            if (_targetMarker != null) Destroy(_targetMarker);
            if (_staminaBarBg != null) Destroy(_staminaBarBg);
            if (_staminaBarFg != null) Destroy(_staminaBarFg);
            if (_thoughtTextObj != null) Destroy(_thoughtTextObj);
        }

        void Update()
        {
            if (ControlledPlayer == null || !ControlledPlayer.IsSpawned) return;
            var input = ControlledPlayer.PlayerInput;
            var body = ControlledPlayer.PlayerBody;
            if (input == null || body == null) return;

            // Top-of-frame emergency counter. Detects an unexpected push
            // (body at rest, suddenly accelerating away from where it
            // should be) and overrides input to brake it. Returns true
            // if it engaged — short-circuits the rest of the frame so
            // the Saving/Positioning/Sprinting state machine doesn't
            // fight the counter input. Scoped tightly (only Saving
            // Defending, no recent dash) so legitimate dash coast and
            // mode transitions aren't disrupted.
            if (TryEmergencyCounter(input, body)) return;

            UpdateModeArbitration(body);

            switch (CurrentMode)
            {
                case GoalieMode.Saving:
                    UpdateSaving(input, body);
                    break;
                case GoalieMode.Positioning:
                    UpdatePositioning(input, body);
                    break;
                case GoalieMode.Sprinting:
                    UpdateSprinting(input, body);
                    break;
            }
        }

        // Emergency push counter. Mirrors a human goalie's instinct: if
        // something knocks you off position, stand up and hold the
        // opposite key to kill the unwanted momentum before it carries
        // you out of position. Without this, the body coasts under
        // slideDrag (0.2) for several seconds after any impulse from
        // stand-up collider resolution or stick-net contact.
        private bool TryEmergencyCounter(PlayerInput input, PlayerBody body)
        {
            // Tight scope: only in butterfly-at-rest. Sliding/ButterflyBrake
            // have legitimate post-dash velocity; Positioning/Sprinting
            // are intentional motion modes with their own logic.
            if (CurrentMode != GoalieMode.Saving) return false;
            if (_phase != SavingPhase.Defending) return false;
            if (Time.time - _lastDashTime < EmergencyCounterDashLockout) return false;

            Vector3 goaliePos = body.transform.position;
            Vector3 puckPos = FindThreateningPuckPosition() ?? (NetCenter + InRinkDirection * 10f);
            Vector3 desiredPos, _facingIgnored;
            ComputeSavingPose(puckPos, goaliePos, out desiredPos, out _facingIgnored);

            Vector3 toTarget = desiredPos - goaliePos;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude < 0.04f) return false;  // within 0.2m of target

            Vector3 vel = body.Rigidbody != null ? body.Rigidbody.linearVelocity : Vector3.zero;
            vel.y = 0f;
            if (vel.sqrMagnitude
                < EmergencyCounterSpeedThreshold * EmergencyCounterSpeedThreshold) return false;

            Vector3 awayDir = -toTarget.normalized;
            float vAwayFromTarget = Vector3.Dot(vel, awayDir);
            if (vAwayFromTarget < EmergencyCounterPushThreshold) return false;

            // Engaged. Stand up + StopInput for stopDrag (2.5) + hold
            // the input that opposes the push direction so the body
            // accelerates back toward the target as soon as the
            // unwanted velocity dies.
            Vector3 bodyForward = FlattenForward(body.transform.forward);
            Vector3 towardTarget = toTarget.normalized;
            float forwardComponent = Vector3.Dot(towardTarget, bodyForward);
            float moveY = Mathf.Sign(forwardComponent);

            float signedAngle = Vector3.SignedAngle(bodyForward, towardTarget, Vector3.up);
            float turn = Mathf.Abs(signedAngle) < TurnDeadzoneAngle
                ? 0f
                : Mathf.Clamp(signedAngle / TurnMaxInputAngle, -1f, 1f);

            input.SlideInput.ServerValue = false;
            input.StopInput.ServerValue = true;
            input.MoveInput.ServerValue = new Vector2(turn, moveY);
            SetThought(
                $"Emergency counter — v {vAwayFromTarget:F1}m/s away, " +
                (moveY > 0f ? "forward" : "back") + "-skating");
            return true;
        }

        // Three-tier mode arbitration with hysteresis on each transition:
        //
        //   Sprinting (top priority) — used when displacement exceeds
        //     SprintTriggerDistance. Locks out Positioning while active.
        //     Exits to Saving when within SprintExitDistance.
        //
        //   Positioning — used when |depthError| > DepthRepositionTrigger
        //     and not sprinting. Exits to Saving when |depthError| <
        //     DepthDefendTolerance.
        //
        //   Saving — default.
        //
        // Sprint takes priority because depth recovery from 15m off-target
        // is pointless — get back to the crease first, then nudge depth.
        private void UpdateModeArbitration(PlayerBody body)
        {
            Vector3 goaliePos = body.transform.position;
            Vector3 puckPos = FindThreateningPuckPosition() ?? (NetCenter + InRinkDirection * 10f);
            Vector3 desiredPos, _ignored;
            ComputeSavingPose(puckPos, goaliePos, out desiredPos, out _ignored);

            float distToTarget = HorizontalDistance(goaliePos, desiredPos);
            float depthError = ComputeDepthError(goaliePos, desiredPos);
            float absDepth = Mathf.Abs(depthError);

            // Sprint check first — highest priority.
            if (CurrentMode != GoalieMode.Sprinting && distToTarget > SprintTriggerDistance)
            {
                CurrentMode = GoalieMode.Sprinting;
                _phase = SavingPhase.Defending;
                _phaseStartTime = Time.time;
                SetThought($"SPRINT — {distToTarget:F1}m off target");
                return;
            }
            if (CurrentMode == GoalieMode.Sprinting)
            {
                if (distToTarget < SprintExitDistance)
                {
                    CurrentMode = GoalieMode.Saving;
                    SetThought($"Sprint complete — within {distToTarget:F1}m");
                }
                return;  // sprint locks out depth arbitration
            }

            // Depth arbitration. Gates:
            //
            //   puckClose — puck within shooting range. Standing up to fix
            //     depth exposes the whole net during the shot window, so
            //     normally we suppress Positioning here and accept the
            //     depth deviation (stick covers it).
            //
            //   anchoring — puck behind the net OR at a shallow angle.
            //     Here the goalie WANTS to pull back to AnchorDepth, which
            //     is a big depth change (~2m → 0.7m). Positioning is the
            //     only way to make that move, so the close-puck gate is
            //     bypassed when anchoring.
            //
            //   anchor + too deep asymmetric rule — when anchoring AND
            //     depthError < 0 (body deeper than AnchorDepth, closer to
            //     net), DO NOT enter Positioning. Skating forward against
            //     the net frame would launch the body. Accept the deep
            //     position; the goalie still covers the post side.
            //
            //   velocitySettled — required for exit. Without this, Positioning
            //     hands off to Saving with residual lateral/depth velocity
            //     and the body coasts on under slideDrag = 0.2 for several
            //     seconds, drifting past the target zone.
            float puckDist = HorizontalDistance(goaliePos, puckPos);
            float puckDepth = Vector3.Dot(puckPos - NetCenter, InRinkDirection);
            bool puckClose = puckDist < CloseStandupRangeM;
            bool anchoring = ShouldAnchorToPost(puckPos, puckDepth);
            bool depthCorrectionAllowed = !puckClose || anchoring;

            // Asymmetric trigger when anchoring: only "too far out" enters
            // Positioning. When too deep, the body sits where it is.
            // Positioning is suppressed during Anchor Transit in two
            // cases: (1) a dash just fired and we're mid-slide (don't
            // interrupt the chain), and (2) the body still has a real
            // lateral gap to the post — in that case the (depth-scaled)
            // Transit dashes are doing the depth correction diagonally,
            // and Positioning would just back-skate uselessly into the
            // middle of the goal mouth before the lateral dashes resume.
            bool recentDash = Time.time - _lastDashTime < 1.5f;
            bool needsLateralDash =
                anchoring && Mathf.Abs(desiredPos.x - goaliePos.x) > LateralDashTrigger;
            bool suppressTransitDepth =
                anchoring && _anchorSubPhase == AnchorSubPhase.Transit
                    && (recentDash || needsLateralDash);
            float anchorDepthTrigger = suppressTransitDepth
                ? AnchorTransitDepthTrigger
                : DepthRepositionTrigger;
            bool depthNeedsCorrection = anchoring
                ? depthError > anchorDepthTrigger
                : absDepth > DepthRepositionTrigger;

            // Velocity-settled gate for exit. Magnitude of horizontal
            // velocity must be below SettleSpeedThreshold before we hand
            // back to Saving — otherwise residual momentum becomes drift.
            Vector3 vel = body.Rigidbody != null ? body.Rigidbody.linearVelocity : Vector3.zero;
            float horizSpeed = new Vector2(vel.x, vel.z).magnitude;
            bool velSettled = horizSpeed < SettleSpeedThreshold;

            if (CurrentMode == GoalieMode.Saving && depthNeedsCorrection && depthCorrectionAllowed)
            {
                CurrentMode = GoalieMode.Positioning;
                _phase = SavingPhase.Defending;
                _phaseStartTime = Time.time;
                SetThought(anchoring
                    ? $"Anchor — moving to post, depth off {depthError:F2}m"
                    : $"Back-skate — depth off {depthError:F2}m");
            }
            else if (CurrentMode == GoalieMode.Positioning)
            {
                bool depthInZone = absDepth < DepthDefendTolerance;
                bool blockedByCloseGate = !depthCorrectionAllowed;
                bool anchorDeepLockout = anchoring && depthError < 0f;

                if ((depthInZone && velSettled) || blockedByCloseGate || anchorDeepLockout)
                {
                    CurrentMode = GoalieMode.Saving;
                    SetThought(
                        blockedByCloseGate ? $"Puck close ({puckDist:F1}m) — abandon depth correction" :
                        anchorDeepLockout ? $"Anchor — too deep ({depthError:F2}m), staying put" :
                        $"Depth OK — back to butterfly");
                }
            }
        }

        // Horizontal (XZ-plane) distance — Y is ignored because the body's
        // vertical offset from rink ice is fixed and irrelevant to navigation.
        private static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        // Signed depth error from goalie position to a target position,
        // measured along the rink-normal. Positive = goalie is too far
        // into the rink (in front of target); negative = behind (toward /
        // past the goal line). Takes the actual target position so it
        // correctly tracks both Normal save targets (DefaultDepth) and
        // Anchor targets (AnchorDepth) without hardcoding either.
        private float ComputeDepthError(Vector3 goaliePos, Vector3 desiredPos)
        {
            float currentDepth = Vector3.Dot(goaliePos - NetCenter, InRinkDirection);
            float targetDepth = Vector3.Dot(desiredPos - NetCenter, InRinkDirection);
            return currentDepth - targetDepth;
        }

        private void UpdateSaving(PlayerInput input, PlayerBody body)
        {
            Vector3 goaliePos = body.transform.position;
            Vector3 puckPos = FindThreateningPuckPosition() ?? (NetCenter + InRinkDirection * 10f);

            Vector3 desiredPos;
            Vector3 facingTarget;
            ComputeSavingPose(puckPos, goaliePos, out desiredPos, out facingTarget);

            UpdateDebugVisuals(puckPos, desiredPos);

            // Turn input (used by every phase).
            float signedAngle = Vector3.SignedAngle(
                FlattenForward(body.transform.forward), facingTarget, Vector3.up);
            float turn = Mathf.Abs(signedAngle) < TurnDeadzoneAngle
                ? 0f
                : Mathf.Clamp(signedAngle / TurnMaxInputAngle, -1f, 1f);

            float worldXDelta = desiredPos.x - goaliePos.x;
            float phaseElapsed = Time.time - _phaseStartTime;
            float lateralSpeed = body.Rigidbody != null
                ? Mathf.Abs(body.Rigidbody.linearVelocity.x)
                : 0f;

            // Anchor-mode rotation gate: only relevant when we're in
            // anchor mode and the body still has real rotation to do.
            // Recompute the anchoring flag here (ComputeSavingPose resets
            // _anchorSubPhase to Transit when non-anchoring, so the
            // sub-phase value alone can't disambiguate).
            float puckDepthForGate = Vector3.Dot(puckPos - NetCenter, InRinkDirection);
            bool inAnchorMode = ShouldAnchorToPost(puckPos, puckDepthForGate);

            switch (_phase)
            {
                case SavingPhase.Defending:
                    input.SlideInput.ServerValue = true;
                    input.StopInput.ServerValue = false;
                    input.MoveInput.ServerValue = new Vector2(turn, 0f);

                    bool offsetLargeEnough = Mathf.Abs(worldXDelta) > LateralDashTrigger;
                    bool staminaOk = body.Stamina.Value >= DashStaminaFloor;
                    bool bodyAligned = Mathf.Abs(body.transform.right.x) >= DashAlignmentThreshold;
                    bool bodySettled = lateralSpeed < SettleSpeedThreshold;
                    // IsSliding lags SlideInput by one FixedUpdate; the body's
                    // DashLeft/Right silently returns if IsSliding is false.
                    // Checking the live value avoids wasted "fire and miss"
                    // transitions to Sliding right after exiting Stopping.
                    bool sliding = body.IsSliding != null && body.IsSliding.Value;
                    // Wait-for-rotation gate (anchor mode only). Without
                    // this, dash 1 fires the instant body.right.x crosses
                    // 0.7 — at body angle ±45° from forward, still mid-
                    // rotation from Set→Transit. The dash impulse then
                    // carries a large Z component (out of the crease).
                    // Holding off until the body has reached the Transit
                    // pose makes dash 1 fire at ~10° outward, with near-
                    // pure X impulse and a small Z drift toward the net.
                    bool facingReady = !inAnchorMode
                        || Mathf.Abs(signedAngle) < AnchorDashAngleTolerance;

                    if (offsetLargeEnough && staminaOk && bodyAligned && bodySettled && sliding && facingReady)
                    {
                        FireDash(body, worldXDelta, goaliePos, desiredPos, puckPos);
                        _dashSignAtFire = Mathf.Sign(worldXDelta);
                        EnterPhase(SavingPhase.Sliding);
                    }
                    else if (offsetLargeEnough)
                    {
                        // Dash is wanted but a gate is failing — surface
                        // which one so the user can see why the goalie
                        // is sitting on an obvious offset.
                        string blocker = !staminaOk    ? "low stamina"
                                       : !sliding     ? "not sliding yet"
                                       : !bodyAligned ? "body misaligned"
                                       : !bodySettled ? "still settling"
                                       : !facingReady ? $"rotating ({signedAngle:F0}°)"
                                       :                "?";
                        SetThought($"Want dash ({worldXDelta:+0.00;-0.00}m) — {blocker}");
                    }
                    else
                    {
                        // No dash wanted — describe what state the body
                        // is in, so the user can see what it's trying to
                        // do (vs the previous bare "Holding butterfly"
                        // which gave no info about anchor pose).
                        if (inAnchorMode)
                        {
                            string side = _lastPostSide > 0 ? "right" : "left";
                            if (_anchorSubPhase == AnchorSubPhase.Set)
                            {
                                float depthErr = ComputeDepthError(goaliePos, desiredPos);
                                float angleGap = Mathf.Abs(signedAngle);
                                if (angleGap > 5f)
                                {
                                    SetThought($"Post hold ({side}) — rotating {angleGap:F0}° to seal");
                                }
                                else if (Mathf.Abs(depthErr) > 0.15f)
                                {
                                    SetThought($"Post hold ({side}) — depth off {depthErr:+0.00;-0.00}m");
                                }
                                else
                                {
                                    SetThought($"Post sealed ({side})");
                                }
                            }
                            else
                            {
                                SetThought($"Anchor transit ({side}) — {Mathf.Abs(worldXDelta):F2}m to post");
                            }
                        }
                        else
                        {
                            SetThought("Holding butterfly");
                        }
                    }
                    break;

                case SavingPhase.Sliding:
                    input.SlideInput.ServerValue = true;
                    input.StopInput.ServerValue = false;
                    input.MoveInput.ServerValue = new Vector2(turn, 0f);

                    // Chain-dash shortcut for anchor Transit. The normal
                    // Sliding→Brake→Defending cycle takes ~1.5s between
                    // dashes; firing dash 2 directly from Sliding once
                    // the body's coasted under AnchorTransitChainSpeed-
                    // Threshold drops that to ~0.3s. Same gates as
                    // Defending (offset/stamina/aligned/facing/sliding)
                    // but with the relaxed speed threshold. Reset
                    // _phaseStartTime so the SlidingMaxDuration safety
                    // cap restarts for the second dash.
                    if (inAnchorMode && _anchorSubPhase == AnchorSubPhase.Transit)
                    {
                        bool chainOffsetLarge = Mathf.Abs(worldXDelta) > LateralDashTrigger;
                        bool chainStaminaOk = body.Stamina.Value >= DashStaminaFloor;
                        bool chainBodyAligned = Mathf.Abs(body.transform.right.x) >= DashAlignmentThreshold;
                        bool chainFacingReady = Mathf.Abs(signedAngle) < AnchorDashAngleTolerance;
                        bool chainSpeedDecayed = lateralSpeed < AnchorTransitChainSpeedThreshold;
                        bool chainSliding = body.IsSliding != null && body.IsSliding.Value;
                        if (chainOffsetLarge && chainStaminaOk && chainBodyAligned
                            && chainFacingReady && chainSpeedDecayed && chainSliding)
                        {
                            FireDash(body, worldXDelta, goaliePos, desiredPos, puckPos);
                            _dashSignAtFire = Mathf.Sign(worldXDelta);
                            _phaseStartTime = Time.time;
                            break;
                        }
                    }

                    bool approached = Mathf.Abs(worldXDelta) < ApproachThreshold;
                    bool overshot = Mathf.Sign(worldXDelta) != _dashSignAtFire
                                    && Mathf.Abs(worldXDelta) > 0.05f;
                    bool slideTimeout = phaseElapsed > SlidingMaxDuration;

                    if (approached || overshot || slideTimeout)
                    {
                        // Close-puck branch: route to ButterflyBrake. Keeps
                        // the body in butterfly (no net exposure) while
                        // setting StopInput so the body's IsStopping kicks
                        // AmbientDrag up to stopDrag=2.5 once the dashDrag
                        // tween clears. Without this, the body coasts at
                        // 0.2 m/s for ~6s under slideDrag — what the user
                        // observed as "drifting while settling".
                        float puckDist = HorizontalDistance(goaliePos, puckPos);
                        if (puckDist < CloseStandupRangeM)
                        {
                            EnterPhase(SavingPhase.ButterflyBrake);
                        }
                        else
                        {
                            EnterPhase(SavingPhase.Stopping);
                        }
                    }
                    break;

                case SavingPhase.Stopping:
                    // Stand up + StopInput. SlideInput=false transitions
                    // out of butterfly; StopInput=true engages stopDrag
                    // (2.5) once HasDashed clears. CancelDash also fires
                    // from OnIsSlidingChanged so any in-flight dashDrag
                    // tween is killed.
                    input.SlideInput.ServerValue = false;
                    input.StopInput.ServerValue = true;
                    input.MoveInput.ServerValue = new Vector2(turn, 0f);

                    bool minDurationElapsed = phaseElapsed >= StoppingMinDuration;
                    bool stopped = lateralSpeed < SettleSpeedThreshold;
                    if (minDurationElapsed && stopped)
                    {
                        EnterPhase(SavingPhase.Defending);
                    }
                    break;

                case SavingPhase.ButterflyBrake:
                    // Stay in butterfly, set StopInput so AmbientDrag
                    // becomes stopDrag (2.5) when HasDashed clears.
                    //
                    // The body's drag formula precedence is:
                    //   HasFallen > HasDashed > IsStopping > IsSliding > 0
                    // So during the ~1s post-dash HasDashed window, the
                    // dashDrag tween (5→0) drives drag. After that,
                    // IsStopping=true overrides IsSliding=true and we get
                    // stopDrag=2.5 — fast brake without leaving butterfly
                    // pose. Net coverage stays intact for any incoming shot.
                    input.SlideInput.ServerValue = true;
                    input.StopInput.ServerValue = true;
                    input.MoveInput.ServerValue = new Vector2(turn, 0f);

                    bool brakeMinElapsed = phaseElapsed >= ButterflyBrakeMinDuration;
                    bool brakeSettled = lateralSpeed < SettleSpeedThreshold;
                    if (brakeMinElapsed && brakeSettled)
                    {
                        EnterPhase(SavingPhase.Defending);
                    }
                    break;
            }
        }

        // Sprint: emergency recovery from large displacement. Stand up,
        // face the target (not the puck), forward-skate when aimed within
        // SprintTurnTolerance. Forward input is gated on alignment so the
        // body doesn't waste the spool-up time skating sideways.
        //
        // Direction priority: face the TARGET, not the puck. Once close
        // enough (SprintExitDistance), arbitration drops back to Saving
        // and normal puck-facing resumes. Real-goalie analogy: when you're
        // way out of position, you sprint home first and worry about
        // facing the play after.
        private void UpdateSprinting(PlayerInput input, PlayerBody body)
        {
            Vector3 goaliePos = body.transform.position;
            Vector3 puckPos = FindThreateningPuckPosition() ?? (NetCenter + InRinkDirection * 10f);

            Vector3 desiredPos, _ignored;
            ComputeSavingPose(puckPos, goaliePos, out desiredPos, out _ignored);
            UpdateDebugVisuals(puckPos, desiredPos);

            Vector3 toTarget = desiredPos - goaliePos;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude < 0.01f)
            {
                input.SlideInput.ServerValue = false;
                input.MoveInput.ServerValue = Vector2.zero;
                return;
            }
            Vector3 facingTarget = toTarget.normalized;

            input.SlideInput.ServerValue = false;
            // StopInput would brake the sprint — explicitly off.
            input.StopInput.ServerValue = false;

            float signedAngle = Vector3.SignedAngle(
                FlattenForward(body.transform.forward), facingTarget, Vector3.up);
            float turn = Mathf.Abs(signedAngle) < TurnDeadzoneAngle
                ? 0f
                : Mathf.Clamp(signedAngle / TurnMaxInputAngle, -1f, 1f);

            // Forward only after the body is roughly pointed at the target.
            // Below tolerance: turn first, sprint after.
            float forwardInput = Mathf.Abs(signedAngle) < SprintTurnTolerance ? 1f : 0f;

            input.MoveInput.ServerValue = new Vector2(turn, forwardInput);
        }

        // Positioning v1: depth recovery via back-skate. Stand up so
        // MoveBackwards/Forwards is ungated (the body checks !IsSliding),
        // continue facing the puck via the same turn calc Saving uses,
        // and drive MoveInput.y opposite the sign of depthError so the body
        // moves toward DefaultDepth along its local backward/forward.
        //
        // Trade-off: standing exposes the net briefly. Accepted for v1 —
        // a real shooter scoring during depth recovery is rarer than a
        // displaced goalie staying displaced forever (the Saving-only
        // failure mode).
        //
        // Lateral drift during recovery: when the body is facing off-axis
        // toward a puck on the wing, body-local backward has a small
        // sideways component (up to sin(MaxFacingAngle) ≈ 50% of speed at
        // 30°). That drift self-corrects when Saving resumes its lateral
        // dash cycle, so we don't compensate for it here.
        private void UpdatePositioning(PlayerInput input, PlayerBody body)
        {
            Vector3 goaliePos = body.transform.position;
            Vector3 puckPos = FindThreateningPuckPosition() ?? (NetCenter + InRinkDirection * 10f);

            // Reuse Saving's pose calc for facing direction AND target
            // depth. The target depth depends on whether we're in an
            // anchor case (AnchorDepth) or a normal save (DefaultDepth),
            // so we drive the depth error from desiredPos rather than
            // hardcoding either value.
            Vector3 desiredPos, facingTarget;
            ComputeSavingPose(puckPos, goaliePos, out desiredPos, out facingTarget);

            UpdateDebugVisuals(puckPos, desiredPos);

            // Stand up — required for MoveForwards / MoveBackwards to take
            // effect (the body gates both on !IsSliding.Value).
            input.SlideInput.ServerValue = false;

            float signedAngle = Vector3.SignedAngle(
                FlattenForward(body.transform.forward), facingTarget, Vector3.up);
            float turn = Mathf.Abs(signedAngle) < TurnDeadzoneAngle
                ? 0f
                : Mathf.Clamp(signedAngle / TurnMaxInputAngle, -1f, 1f);

            float depthError = ComputeDepthError(goaliePos, desiredPos);
            float distToTarget = Mathf.Abs(depthError);

            // Velocity component pointed at the target depth. Used to
            // predict when momentum will carry the body home so we can
            // slam the brakes early instead of skating past and reversing.
            //
            //   depthError > 0 → body too far into rink → wants to move
            //                    along (−InRinkDirection) toward own net.
            //   depthError < 0 → body behind goal line → wants to move
            //                    along (+InRinkDirection) into rink.
            Vector3 toTargetDir = -Mathf.Sign(depthError) * InRinkDirection;
            Vector3 vel = body.Rigidbody != null ? body.Rigidbody.linearVelocity : Vector3.zero;
            float vTowardTarget = Vector3.Dot(vel, toTargetDir);

            // Stopping distance under stopDrag (2.5): integral of
            // v0 * e^(-2.5t) dt from 0 to ∞ = v0 / 2.5. So 5 m/s coasts
            // 2m to stop, 2 m/s coasts 0.8m, etc.
            float stoppingDist = (vTowardTarget > 0.1f) ? vTowardTarget / 2.5f : 0f;

            // Brake when the body's existing momentum will carry it into
            // the depth dead-zone (target ± DepthDefendTolerance), OR when
            // we're already inside the dead-zone (final lock-in to fully
            // settled velocity before handing off to Saving). The 0.5 m/s
            // floor on the predictive path avoids braking from a near-
            // stop — at low speed we wouldn't make it.
            //
            // The dead-zone brake is what fixes the "drift" the user
            // observed: arbitration's exit now requires both depth-in-zone
            // AND velocity-settled, so this branch holds StopInput until
            // the body is truly at rest. Without it, Positioning would
            // exit on depth alone and the residual velocity would coast
            // the body under Saving's slideDrag for several seconds.
            bool insideDeadZone = distToTarget < DepthDefendTolerance;
            bool predictBrake = vTowardTarget > 0.5f
                             && distToTarget <= stoppingDist + DepthDefendTolerance;
            // Also brake if anchoring AND too deep — accept the deep
            // position rather than skate forward into the net frame.
            // (Arbitration exits to Saving on this condition the same
            // frame, but if we're still dispatched here for one tick,
            // don't try to skate.)
            float puckDepthValue = Vector3.Dot(puckPos - NetCenter, InRinkDirection);
            bool anchoring = ShouldAnchorToPost(puckPos, puckDepthValue);
            bool tooDeepBlocked = anchoring && depthError < 0f;
            // Detect a shove away from the target depth — e.g., PhysX
            // resolving a stand-up collider overlap with the net frame.
            // The back-skate spool-up (~2.88s to top speed) is too slow
            // to overcome an impulsive push, so we engage StopInput to
            // brake the unwanted velocity. The MoveInput.y input is
            // still held so the body accelerates in the right direction
            // as soon as the bad velocity is killed.
            bool unwantedPush = vTowardTarget < -PositioningPushVelocityThreshold;

            if (insideDeadZone || predictBrake || tooDeepBlocked)
            {
                input.StopInput.ServerValue = true;
                input.MoveInput.ServerValue = new Vector2(turn, 0f);
                SetThought(
                    tooDeepBlocked ? $"Anchor — too deep ({depthError:F2}m), bracing" :
                    insideDeadZone ? $"Locking in — depth {depthError:F2}m, v={horizontalSpeed(body):F2}m/s" :
                    $"Coasting in — {distToTarget:F2}m, v={vTowardTarget:F1}m/s");
            }
            else if (unwantedPush)
            {
                input.StopInput.ServerValue = true;
                float forwardInput = -Mathf.Sign(depthError);
                input.MoveInput.ServerValue = new Vector2(turn, forwardInput);
                SetThought($"Counter-push — v {-vTowardTarget:F1}m/s wrong way, braking");
            }
            else
            {
                // Skate toward target. forwardInput = -sign(depthError):
                // +1 = body-forward (into rink), -1 = body-backward.
                input.StopInput.ServerValue = false;
                float forwardInput = -Mathf.Sign(depthError);
                input.MoveInput.ServerValue = new Vector2(turn, forwardInput);
            }
        }

        private static float horizontalSpeed(PlayerBody body)
        {
            if (body.Rigidbody == null) return 0f;
            Vector3 v = body.Rigidbody.linearVelocity;
            return new Vector2(v.x, v.z).magnitude;
        }

        private void FireDash(PlayerBody body, float worldXDelta,
            Vector3 goaliePos, Vector3 desiredPos, Vector3 puckPos)
        {
            float bodyLocalProj = worldXDelta * body.transform.right.x;
            string dir = bodyLocalProj >= 0f ? "RIGHT" : "LEFT";
            Debug.Log(
                $"[GoalieNew] Dash {Team} {dir} | stamina={body.Stamina.Value:F2} " +
                $"goalieX={goaliePos.x:F2} targetX={desiredPos.x:F2} dX={worldXDelta:F2} " +
                $"puckXZ=({puckPos.x:F1},{puckPos.z:F1}) bodyRightX={body.transform.right.x:F2}");

            // Oscillation: successive dashes flipping sign within
            // OscillationWindow build up _oscillationStreak. Used in the
            // thought to surface "I keep changing my mind" situations.
            float sign = Mathf.Sign(worldXDelta);
            if (Time.time - _lastDashTime < OscillationWindow
                && _lastDashSign != 0f && sign != _lastDashSign)
            {
                _oscillationStreak++;
            }
            else
            {
                _oscillationStreak = 0;
            }
            _lastDashSign = sign;
            _lastDashTime = Time.time;

            string osc = _oscillationStreak > 0 ? $" [oscillating x{_oscillationStreak}]" : "";
            SetThought($"Dash {dir} {worldXDelta:+0.00;-0.00}m, stam={body.Stamina.Value:F2}{osc}");

            if (bodyLocalProj >= 0f) body.DashRight();
            else body.DashLeft();
        }

        private void EnterPhase(SavingPhase next)
        {
            _phase = next;
            _phaseStartTime = Time.time;
            // Update thought to reflect the phase. Defending's thought is
            // set per-frame in UpdateSaving (depends on whether a dash is
            // blocked, and by what); only Sliding / Stopping set a
            // canonical entry message here.
            switch (next)
            {
                case SavingPhase.Sliding:        SetThought("Sliding on dash"); break;
                case SavingPhase.Stopping:       SetThought("Standing to brake"); break;
                case SavingPhase.ButterflyBrake: SetThought("Butterfly brake (StopInput)"); break;
            }
        }

        // Free-text intent broadcaster. Dedups so the log only sees
        // transitions, not per-frame restates of the same thought.
        private void SetThought(string thought)
        {
            if (_currentThought == thought) return;
            _currentThought = thought;
            Debug.Log($"[GoalieNew] {Team} thought: \"{thought}\"");
        }

        // Determines pose (target position + facing direction) based on
        // whether the puck is in front of or behind the goal line.
        private void ComputeSavingPose(Vector3 puckPos, Vector3 goaliePos,
            out Vector3 target, out Vector3 facing)
        {
            Vector3 puckFromNet = puckPos - NetCenter;
            float puckDepth = Vector3.Dot(puckFromNet, InRinkDirection);
            float defaultPlaneZ = NetCenter.z + InRinkDirection.z * DefaultDepth;

            // Anchor branch — used when puck is behind the goal line
            // (Wraparound) OR when the puck is at a shallow angle off
            // the goal line (~corner). In both cases the optimal pose is
            // shoulder-to-post: the goalie covers the entire shooting
            // angle by sealing the near post, leaving only the far post
            // and the area above the body (covered by stick/glove).
            //
            // Facing reuses Normal saving's clamped-toward-puck calc so
            // body forward stays within ±MaxFacingAngle of InRinkDirection.
            // The stick can't swing through the net (the bug that caused
            // launch-on-rotation in the original Wraparound design).
            //
            // Post side has its own hysteresis (_lastPostSide) so the
            // lateral target doesn't flicker when the puck wobbles near
            // X=0 (behind or in front of the net).
            if (ShouldAnchorToPost(puckPos, puckDepth))
            {
                if (Mathf.Abs(puckPos.x) > PostSideHysteresis)
                {
                    _lastPostSide = puckPos.x >= 0f ? 1f : -1f;
                }
                // Anchor target uses AnchorDepth (~0.2m), NOT DefaultDepth
                // (2m). Shoulder-to-post means the body is pressed against
                // the goal mouth, not sitting out at the normal saving
                // depth.
                float anchorPlaneZ = NetCenter.z + InRinkDirection.z * AnchorDepth;
                target = new Vector3(_lastPostSide * PostX, goaliePos.y, anchorPlaneZ);

                // Signed gap measured along (post − goalie) on the post
                // side: positive = body still short of the post (toward
                // center), negative = body past the post (overshoot).
                // Using a signed value lets overshoot drop straight into
                // Set (so the pad seals rather than flapping back through
                // Transit), and lets us scale the Set angle by overshoot
                // amount to compensate for the wraparound gap left when
                // the body slid past the post target.
                float signedGap = (target.x - goaliePos.x) * _lastPostSide;
                if (_anchorSubPhase == AnchorSubPhase.Set
                    && signedGap > AnchorTransitTrigger)
                {
                    _anchorSubPhase = AnchorSubPhase.Transit;
                    SetThought($"Anchor transit — {signedGap:F2}m to post");
                }
                else if (_anchorSubPhase == AnchorSubPhase.Transit
                    && signedGap <= AnchorSetThreshold)
                {
                    _anchorSubPhase = AnchorSubPhase.Set;
                    SetThought(signedGap < -0.05f
                        ? $"Anchor set — overshoot {-signedGap:F2}m"
                        : signedGap > 0.05f
                            ? $"Anchor set — undershoot {signedGap:F2}m, sealing"
                            : "Anchor set — at post");
                }

                // Effective Transit facing angle. Bumped up by depth
                // error so the diagonal dash to the post simultaneously
                // closes the depth gap — instead of a separate Position-
                // ing back-skate phase. Stays at the small base angle
                // (10°) once depth is already correct (post-to-post
                // transit) so dashes stay near-pure lateral.
                float depthErrForAngle =
                    Vector3.Dot(goaliePos - NetCenter, InRinkDirection) - AnchorDepth;
                float effectiveTransitAngle = Mathf.Clamp(
                    AnchorTransitFacingAngle
                        + Mathf.Max(0f, depthErrForAngle) * AnchorTransitDepthAngleScale,
                    AnchorTransitFacingAngle,
                    AnchorTransitFacingAngleMax);

                // Effective Set facing angle. Bumped up by *either*
                // overshoot or undershoot — both leave a wraparound gap
                // that's partially covered by tilting the pad more
                // outward. The general cap is AnchorOvershootAngleMax;
                // the stick-side post (left post for righties, right
                // for lefties) uses the tighter StickSideAngleCap so
                // the stick can't swing into the net frame as the body
                // over-rotates past a safe threshold.
                float gapMagnitudeForAngle = Mathf.Abs(signedGap);
                bool isStickSidePost =
                    (IsRightHandedGoalie && _lastPostSide < 0f) ||
                    (!IsRightHandedGoalie && _lastPostSide > 0f);
                float setAngleCap = isStickSidePost
                    ? StickSideAngleCap
                    : AnchorOvershootAngleMax;
                float effectiveSetAngle = Mathf.Min(
                    setAngleCap,
                    AnchorFacingAngle + gapMagnitudeForAngle * AnchorOvershootAngleScale);

                // Bias facing toward _lastPostSide when the puck is near
                // centerline. Without this, ComputeClampedFacing hits its
                // degenerate-axis path (cross product zero when netToPuck
                // is parallel to ±InRinkDirection) and returns straight
                // forward — meaning the body never tilts outward, dashes
                // go pure lateral, and no Z gain happens. With the bias,
                // a dead-center wraparound still rotates the body toward
                // the post we're committed to via the hysteresis side.
                Vector3 facingPuck = puckPos;
                if (Mathf.Abs(puckPos.x) < 0.5f)
                {
                    facingPuck = new Vector3(
                        _lastPostSide * 0.5f, puckPos.y, puckPos.z);
                }

                facing = _anchorSubPhase == AnchorSubPhase.Transit
                    ? ComputeClampedFacing(facingPuck, effectiveTransitAngle)
                    : ComputeClampedFacing(facingPuck, effectiveSetAngle);
                return;
            }

            // Not anchoring — reset sub-phase so the next anchor entry
            // starts in Transit (safe default; body squares forward
            // before committing to outward rotation).
            _anchorSubPhase = AnchorSubPhase.Transit;

            // Normal save: target on puck-to-net line at default depth.
            target = ComputeNormalSavingTarget(puckPos, goaliePos.y);
            facing = ComputeClampedFacing(puckPos, MaxFacingAngle);
        }

        // True when the goalie should hug the near post instead of sitting
        // on the puck-to-net line. Two cases:
        //   1. Puck behind goal line (any lateral) — Wraparound coverage.
        //   2. Puck in front but at a shallow angle to the goal line —
        //      angle = atan2(puckDepth, |puckLateral|). Below the
        //      threshold (~20°) the attacker has almost no goal mouth to
        //      shoot at past a post-hugging goalie.
        private bool ShouldAnchorToPost(Vector3 puckPos, float puckDepth)
        {
            if (puckDepth < 0f) return true;

            float puckLateral = Mathf.Abs(puckPos.x);
            if (puckLateral < 0.01f) return false;  // dead-center, never anchor

            float angle = Mathf.Atan2(puckDepth, puckLateral) * Mathf.Rad2Deg;
            return angle < AnchorAngleThreshold;
        }

        // Where the puck-to-net-center line crosses the depth=DefaultDepth
        // plane. Parametric: P(t) = puck + t * (netCenter - puck). Setting
        // depthFromNet(P(t)) = DefaultDepth gives t = 1 − DefaultDepth /
        // puckDepth. Lateral X clamped to ±LateralClamp.
        private Vector3 ComputeNormalSavingTarget(Vector3 puckPos, float currentY)
        {
            Vector3 puckFromNet = puckPos - NetCenter;
            float puckDepth = Vector3.Dot(puckFromNet, InRinkDirection);
            float defaultPlaneZ = NetCenter.z + InRinkDirection.z * DefaultDepth;

            if (puckDepth <= DefaultDepth + 0.01f)
            {
                return new Vector3(
                    Mathf.Clamp(puckPos.x, -LateralClamp, LateralClamp),
                    currentY,
                    defaultPlaneZ);
            }

            float t = 1f - DefaultDepth / puckDepth;
            Vector3 pos = puckPos + t * (NetCenter - puckPos);
            pos.x = Mathf.Clamp(pos.x, -LateralClamp, LateralClamp);
            pos.y = currentY;
            return pos;
        }

        // Facing = net→puck direction, clamped so the body never angles
        // more than `maxAngleDeg` off the rink-normal. Above the clamp
        // body.right.x would dip below cos(maxAngleDeg) and lateral
        // dashes lose effectiveness; also ensures the body never faces
        // backwards toward the net. Called with MaxFacingAngle for
        // normal saves and AnchorFacingAngle for the anchor pose.
        private Vector3 ComputeClampedFacing(Vector3 puckPos, float maxAngleDeg)
        {
            Vector3 netToPuck = puckPos - NetCenter;
            netToPuck.y = 0f;
            if (netToPuck.sqrMagnitude < 0.0001f) return InRinkDirection;
            netToPuck.Normalize();

            float angle = Vector3.Angle(netToPuck, InRinkDirection);
            if (angle <= maxAngleDeg) return netToPuck;

            Vector3 axis = Vector3.Cross(InRinkDirection, netToPuck);
            if (axis.sqrMagnitude < 0.0001f) return InRinkDirection;
            axis.Normalize();
            return Quaternion.AngleAxis(maxAngleDeg, axis) * InRinkDirection;
        }

        // Closest puck to the goalie's own net is the most threatening one
        // (most likely to be shot at this net next).
        private Vector3? FindThreateningPuckPosition()
        {
            var puckManager = PuckManager.Instance;
            if (puckManager == null) return null;
            var pucks = puckManager.GetPucks(false);
            if (pucks == null) return null;

            Puck closest = null;
            float minSq = float.MaxValue;
            foreach (var p in pucks)
            {
                if (p == null) continue;
                float d = (p.transform.position - NetCenter).sqrMagnitude;
                if (d < minSq) { minSq = d; closest = p; }
            }
            return closest != null ? closest.transform.position : (Vector3?)null;
        }

        private static Vector3 FlattenForward(Vector3 forward)
        {
            forward.y = 0f;
            return forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
        }

        // === Debug visualization ============================================

        private void CreateDebugVisuals()
        {
            string label = Team.ToString();

            _angleLine = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _angleLine.name = $"GoalieAngleLine_{label}";
            var col1 = _angleLine.GetComponent<Collider>();
            if (col1 != null) Destroy(col1);
            var rend1 = _angleLine.GetComponent<Renderer>();
            if (rend1 != null) rend1.material = CreateDebugMaterial(Color.cyan);

            _targetMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _targetMarker.name = $"GoalieTargetMarker_{label}";
            var col2 = _targetMarker.GetComponent<Collider>();
            if (col2 != null) Destroy(col2);
            _targetMarker.transform.localScale = new Vector3(0.15f, 1.5f, 0.15f);
            var rend2 = _targetMarker.GetComponent<Renderer>();
            if (rend2 != null) rend2.material = CreateDebugMaterial(Color.green);

            _staminaBarBg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _staminaBarBg.name = $"GoalieStaminaBg_{label}";
            var col3 = _staminaBarBg.GetComponent<Collider>();
            if (col3 != null) Destroy(col3);
            _staminaBarBg.transform.localScale = new Vector3(
                StaminaBarWidth, StaminaBarBgCrossSection, StaminaBarBgCrossSection);
            var rend3 = _staminaBarBg.GetComponent<Renderer>();
            if (rend3 != null)
                rend3.material = CreateDebugMaterial(new Color(0.12f, 0.12f, 0.12f));

            _staminaBarFg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _staminaBarFg.name = $"GoalieStaminaFg_{label}";
            var col4 = _staminaBarFg.GetComponent<Collider>();
            if (col4 != null) Destroy(col4);
            var rend4 = _staminaBarFg.GetComponent<Renderer>();
            if (rend4 != null) rend4.material = CreateDebugMaterial(Color.green);

            // Floating text above the stamina bar showing _currentThought.
            // Billboarded toward Camera.main each frame so it's always
            // readable. Uses the legacy TextMesh component (Unity's built-in
            // 3D text) — sufficient for a single short line; no font asset
            // setup needed since the default Arial font ships with Unity.
            _thoughtTextObj = new GameObject($"GoalieThought_{label}");
            _thoughtText = _thoughtTextObj.AddComponent<TextMesh>();
            _thoughtText.text = "";
            _thoughtText.fontSize = 80;
            _thoughtText.characterSize = 0.03f;
            _thoughtText.anchor = TextAnchor.LowerCenter;
            _thoughtText.alignment = TextAlignment.Center;
            _thoughtText.color = Color.white;
        }

        // Puck is URP — Unity primitives ship with the Standard shader which
        // renders pink under URP. Build a URP/Lit material explicitly.
        private static Material CreateDebugMaterial(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Universal Render Pipeline/Simple Lit")
                ?? Shader.Find("Sprites/Default");
            var mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            return mat;
        }

        private void UpdateDebugVisuals(Vector3 puckPos, Vector3 targetPos)
        {
            if (_angleLine != null)
            {
                Vector3 a = NetCenter + Vector3.up * 0.2f;
                Vector3 b = puckPos;
                Vector3 mid = (a + b) * 0.5f;
                Vector3 dir = b - a;
                float length = dir.magnitude;
                _angleLine.transform.position = mid;
                if (length > 0.001f)
                {
                    _angleLine.transform.rotation =
                        Quaternion.FromToRotation(Vector3.up, dir / length);
                }
                _angleLine.transform.localScale = new Vector3(0.1f, length * 0.5f, 0.1f);
            }

            if (_targetMarker != null)
            {
                _targetMarker.transform.position = targetPos + Vector3.up * 1.5f;
            }

            UpdateStaminaBar();
            UpdateThoughtVisual();
        }

        private void UpdateThoughtVisual()
        {
            if (_thoughtTextObj == null || _thoughtText == null) return;
            if (ControlledPlayer == null || ControlledPlayer.PlayerBody == null) return;

            Vector3 pos = ControlledPlayer.PlayerBody.transform.position
                        + Vector3.up * ThoughtOverhead;
            _thoughtTextObj.transform.position = pos;

            // Billboard the text toward the main camera so it's readable
            // from any angle. LookRotation(forward) sets transform.forward
            // to `forward`; we want forward to point AWAY from the camera
            // so the readable face points TOWARD the camera. Yaw-only
            // (Y=0) so text stays upright even when the camera pitches.
            var cam = Camera.main;
            if (cam != null)
            {
                Vector3 away = pos - cam.transform.position;
                away.y = 0f;
                if (away.sqrMagnitude > 0.0001f)
                {
                    _thoughtTextObj.transform.rotation =
                        Quaternion.LookRotation(away.normalized, Vector3.up);
                }
            }

            if (_thoughtText.text != _currentThought)
            {
                _thoughtText.text = _currentThought;
            }
        }

        private void UpdateStaminaBar()
        {
            if (_staminaBarBg == null || _staminaBarFg == null) return;
            if (ControlledPlayer == null || ControlledPlayer.PlayerBody == null) return;

            Vector3 headPos = ControlledPlayer.PlayerBody.transform.position
                            + Vector3.up * StaminaBarOverhead;

            _staminaBarBg.transform.position = headPos;

            float stamina = Mathf.Clamp01(ControlledPlayer.PlayerBody.Stamina.Value);
            // fg's drawable length is tucked from each end of bg, so fg's
            // left/right faces never share an X plane with bg's. Stamina=1
            // fills the tucked range; the small gray tips on each end of
            // bg are always visible (which doubles as a visual indicator
            // of the bar's full extent).
            float effectiveWidth = StaminaBarWidth - 2f * BarEndTuck;
            float fillWidth = Mathf.Max(0.0001f, effectiveWidth * stamina);
            float leftEdge = headPos.x - StaminaBarWidth * 0.5f + BarEndTuck;
            _staminaBarFg.transform.position = new Vector3(
                leftEdge + fillWidth * 0.5f, headPos.y, headPos.z);
            _staminaBarFg.transform.localScale = new Vector3(
                fillWidth, StaminaBarFgCrossSection, StaminaBarFgCrossSection);

            Color color = stamina < DashStaminaFloor
                ? new Color(0.95f, 0.20f, 0.20f)
                : stamina < 0.5f
                    ? new Color(0.95f, 0.85f, 0.10f)
                    : new Color(0.20f, 0.85f, 0.30f);
            var rend = _staminaBarFg.GetComponent<Renderer>();
            if (rend != null && rend.material != null)
            {
                if (rend.material.HasProperty("_BaseColor"))
                    rend.material.SetColor("_BaseColor", color);
                if (rend.material.HasProperty("_Color"))
                    rend.material.SetColor("_Color", color);
            }
        }
    }
}
