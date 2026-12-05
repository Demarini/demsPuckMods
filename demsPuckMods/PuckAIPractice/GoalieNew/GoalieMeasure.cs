using PuckAIPractice.Utilities;
using UnityEngine;

namespace PuckAIPractice.GoalieNew
{
    // Scripted measurement harness for goalie body physics. Spawned by
    // /goalieMeasure <test> at center ice; replaces GoalieAINew on the bot.
    //
    // Why this exists: Positioning mode needs a cost function over recovery
    // options (back-skate vs single dash vs super-slide vs chained dashes).
    // Without measured constants for turn rates, dash travel, super-slide
    // travel, back-skate top speed, and chain-dash limit, that cost function
    // is just guesses. Each test below isolates one constant.
    //
    // Lifecycle:
    //
    //   Settling (1s): inputs zeroed, body comes to rest after the spawn
    //   teleport. BotSpawnSettler also runs in parallel (kinematic + AI
    //   disabled for 0.2s) and re-enables this MonoBehaviour when done;
    //   the OnEnable below resets the settle clock so the full 1s runs
    //   after AI comes back online.
    //
    //   Running: drives the active test's inputs, samples position/velocity
    //   /stamina at SampleInterval, logs a final summary line on completion.
    //
    //   Complete: inputs zeroed, body idle. Test is one-shot — to re-run,
    //   issue /goalieMeasure <test> again (it despawns + respawns).
    //
    // All tests share an origin/yaw/clock baseline that's set by
    // MarkMeasurementStart, which each test calls at the moment "real"
    // measurement begins (e.g., the dash test calls it on the frame
    // DashRight fires, NOT on entry to Running, so the substate-0 wait for
    // IsSliding doesn't pollute travel/time numbers).
    public class GoalieMeasure : MonoBehaviour
    {
        public Player ControlledPlayer;
        public string TestName;

        private enum Phase { Settling, Running, Complete }
        private Phase _phase = Phase.Settling;
        private float _phaseStartTime;

        private float _measureStartTime;
        private Vector3 _origin;
        private float _initialYaw;

        private float _lastLogTime;
        private float _peakSpeed;
        private float _peakSpeedTime;
        private float _peakDistance;

        // Per-test substate machine. Reset to 0 on entry to Running.
        private int _substate;
        private float _substateStartTime;
        private int _dashCount;

        // 1 second of doing nothing after spawn + teleport, so the body is
        // fully at rest before measurement begins. BotSpawnSettler's 0.2s
        // kinematic window happens IN PARALLEL with this; OnEnable resets
        // _phaseStartTime so the full 1s runs after the settler releases.
        private const float SettleDuration = 1.0f;
        private const float SampleInterval = 0.1f;

        // Super-slide recipe timings. After dash fires:
        //   - hold slide for DashHoldDuration so dash velocity is established
        //   - stand for StandWindowDuration (cancels dashDrag tween, drag=0)
        //   - crouch back; measure (slideDrag=0.2 means very long coast)
        // If the "super" effect needs different timing, tune these and re-run.
        private const float SuperSlideDashHold = 0.05f;
        private const float SuperSlideStandWindow = 0.10f;

        void OnEnable()
        {
            // Called by BotSpawnSettler when its window expires. Reset the
            // settle clock so Settling runs its full duration AFTER the
            // settler has released kinematic + AI.
            _phaseStartTime = Time.time;
        }

        void Start()
        {
            Debug.Log($"[GoalieMeasure] Test '{TestName}' settling for {SettleDuration:F1}s before run");
        }

        void Update()
        {
            if (ControlledPlayer == null || !ControlledPlayer.IsSpawned) return;
            var input = ControlledPlayer.PlayerInput;
            var body = ControlledPlayer.PlayerBody;
            if (input == null || body == null) return;

            switch (_phase)
            {
                case Phase.Settling:
                    input.SlideInput.ServerValue = false;
                    input.MoveInput.ServerValue = Vector2.zero;
                    if (Time.time - _phaseStartTime >= SettleDuration)
                    {
                        EnterRunning(body);
                    }
                    break;

                case Phase.Running:
                    RunTest(input, body);
                    break;

                case Phase.Complete:
                    input.SlideInput.ServerValue = false;
                    input.MoveInput.ServerValue = Vector2.zero;
                    break;
            }
        }

        private void EnterRunning(PlayerBody body)
        {
            _phase = Phase.Running;
            _substate = 0;
            _substateStartTime = Time.time;
            MarkMeasurementStart(body);
            Debug.Log($"[GoalieMeasure] Test '{TestName}' STARTED | origin=({_origin.x:F2},{_origin.z:F2}) yaw={_initialYaw:F1}°");
        }

        // Reset the measurement baseline. Tests with a "wind-up" phase
        // (dash, superSlide, chainDash) call this at the moment travel
        // measurement should begin so substate-0 setup doesn't pollute
        // distance/time totals.
        private void MarkMeasurementStart(PlayerBody body)
        {
            _measureStartTime = Time.time;
            _origin = body.transform.position;
            _initialYaw = body.transform.eulerAngles.y;
            _lastLogTime = Time.time;
            _peakSpeed = 0f;
            _peakSpeedTime = 0f;
            _peakDistance = 0f;
        }

        private float TestElapsed() => Time.time - _measureStartTime;
        private float SubElapsed() => Time.time - _substateStartTime;

        private void NextSubstate()
        {
            _substate++;
            _substateStartTime = Time.time;
        }

        private void RunTest(PlayerInput input, PlayerBody body)
        {
            switch (TestName.ToLowerInvariant())
            {
                case "butterflyturn": Test_TurnInPlace(input, body, slide: true); break;
                case "standturn":     Test_TurnInPlace(input, body, slide: false); break;
                case "backskate":     Test_BackSkate(input, body); break;
                case "dash":          Test_Dash(input, body); break;
                case "superslide":    Test_SuperSlide(input, body); break;
                case "chaindash":     Test_ChainDash(input, body); break;
                default:
                    Debug.LogWarning($"[GoalieMeasure] Unknown test '{TestName}'");
                    Complete($"unknown test '{TestName}'");
                    break;
            }
        }

        // Turn 180° in either butterfly (slide=true) or standing (slide=false).
        // Reports time to reach 178° of yaw delta and the resulting deg/sec rate.
        private void Test_TurnInPlace(PlayerInput input, PlayerBody body, bool slide)
        {
            input.SlideInput.ServerValue = slide;
            input.MoveInput.ServerValue = new Vector2(1f, 0f);

            float deltaYaw = Mathf.Abs(Mathf.DeltaAngle(_initialYaw, body.transform.eulerAngles.y));
            PeriodicLog($"deltaYaw={deltaYaw:F1}°");

            bool reached = deltaYaw >= 178f;
            bool timedOut = TestElapsed() > 8f;
            if (reached || timedOut)
            {
                float rate = deltaYaw / Mathf.Max(0.001f, TestElapsed());
                string tag = slide ? "butterflyTurn" : "standTurn";
                Complete(reached
                    ? $"{tag} | time={TestElapsed():F3}s deltaYaw={deltaYaw:F1}° rate={rate:F1}°/s"
                    : $"{tag} TIMEOUT | t={TestElapsed():F2}s deltaYaw={deltaYaw:F1}°");
            }
        }

        // Hold MoveInput.y = -1 while standing. Body must be standing
        // because MoveBackwards is gated on !IsSliding (see PlayerBody Update).
        // Reports peak speed, time-to-3m, time-to-10m, total time.
        private void Test_BackSkate(PlayerInput input, PlayerBody body)
        {
            input.SlideInput.ServerValue = false;
            input.MoveInput.ServerValue = new Vector2(0f, -1f);

            Vector3 vel = body.Rigidbody != null ? body.Rigidbody.linearVelocity : Vector3.zero;
            vel.y = 0f;
            float speed = vel.magnitude;
            float distance = HorizontalDistance(body.transform.position, _origin);

            if (speed > _peakSpeed) { _peakSpeed = speed; _peakSpeedTime = TestElapsed(); }
            if (distance > _peakDistance) _peakDistance = distance;

            PeriodicLog($"dist={distance:F2}m speed={speed:F2}m/s peak={_peakSpeed:F2}@{_peakSpeedTime:F2}s");

            if (distance >= 15f || TestElapsed() > 6f)
            {
                Complete($"backSkate | dist={distance:F2}m t={TestElapsed():F3}s peakSpeed={_peakSpeed:F2}m/s @ t={_peakSpeedTime:F2}s");
            }
        }

        // Single dash, then continue holding crouch and coast until settled.
        // Substates:
        //   0: SlideInput=true, wait for IsSliding to flip true (one FixedUpdate).
        //   1: fire DashRight, reset measurement baseline, advance.
        //   2: hold slide, measure peakSpeedX and total travel until |vX|<0.05
        //      AND at least 0.3s has elapsed (avoids quitting on the first
        //      pre-impulse frame).
        private void Test_Dash(PlayerInput input, PlayerBody body)
        {
            switch (_substate)
            {
                case 0:
                    input.SlideInput.ServerValue = true;
                    input.MoveInput.ServerValue = Vector2.zero;
                    if (IsSliding(body)) NextSubstate();
                    else if (SubElapsed() > 1f) Complete("dash FAILED — IsSliding never went true");
                    break;

                case 1:
                    PlayerBodyAccess.DashRight(body);
                    _dashCount = 1;
                    MarkMeasurementStart(body);
                    NextSubstate();
                    break;

                case 2:
                    input.SlideInput.ServerValue = true;
                    input.MoveInput.ServerValue = Vector2.zero;
                    SampleDashTravel(body, "dash");
                    bool settled = body.Rigidbody != null
                        && Mathf.Abs(body.Rigidbody.linearVelocity.x) < 0.05f
                        && TestElapsed() > 0.3f;
                    if (settled || TestElapsed() > 5f)
                    {
                        Complete($"dash | totalDist={_peakDistance:F2}m t={TestElapsed():F3}s peakVx={_peakSpeed:F2}m/s @ t={_peakSpeedTime:F2}s");
                    }
                    break;
            }
        }

        // Super-slide hypothesis: dash, then quickly stand (cancels the
        // dashDrag tween — AmbientDrag drops to 0 while standing instead
        // of decaying from 5 → 0), then crouch back (AmbientDrag=slideDrag
        // =0.2). Net effect: most of the 6m/s impulse persists for several
        // seconds instead of being braked. Travel should significantly
        // exceed the plain dash test.
        //
        // Substates:
        //   0: crouch, wait for IsSliding.
        //   1: fire DashRight, mark baseline, advance.
        //   2: hold slide for SuperSlideDashHold (lets impulse settle).
        //   3: stand for SuperSlideStandWindow (drag tween cancelled here).
        //   4: crouch back, measure until settled.
        private void Test_SuperSlide(PlayerInput input, PlayerBody body)
        {
            switch (_substate)
            {
                case 0:
                    input.SlideInput.ServerValue = true;
                    input.MoveInput.ServerValue = Vector2.zero;
                    if (IsSliding(body)) NextSubstate();
                    else if (SubElapsed() > 1f) Complete("superSlide FAILED — IsSliding never went true");
                    break;

                case 1:
                    PlayerBodyAccess.DashRight(body);
                    _dashCount = 1;
                    MarkMeasurementStart(body);
                    Debug.Log("[GoalieMeasure] superSlide: dash fired");
                    NextSubstate();
                    break;

                case 2:
                    input.SlideInput.ServerValue = true;
                    input.MoveInput.ServerValue = Vector2.zero;
                    SampleDashTravel(body, "superSlide.dash");
                    if (SubElapsed() >= SuperSlideDashHold)
                    {
                        Debug.Log("[GoalieMeasure] superSlide: standing");
                        NextSubstate();
                    }
                    break;

                case 3:
                    input.SlideInput.ServerValue = false;
                    input.MoveInput.ServerValue = Vector2.zero;
                    SampleDashTravel(body, "superSlide.stand");
                    if (SubElapsed() >= SuperSlideStandWindow)
                    {
                        Debug.Log("[GoalieMeasure] superSlide: crouching back");
                        NextSubstate();
                    }
                    break;

                case 4:
                    input.SlideInput.ServerValue = true;
                    input.MoveInput.ServerValue = Vector2.zero;
                    SampleDashTravel(body, "superSlide.coast");
                    bool settled = body.Rigidbody != null
                        && Mathf.Abs(body.Rigidbody.linearVelocity.x) < 0.05f
                        && TestElapsed() > 0.6f;
                    if (settled || TestElapsed() > 10f)
                    {
                        Complete($"superSlide | totalDist={_peakDistance:F2}m t={TestElapsed():F3}s peakVx={_peakSpeed:F2}m/s @ t={_peakSpeedTime:F2}s");
                    }
                    break;
            }
        }

        // Spam DashRight every frame until stamina drops below the body's
        // dashStaminaDrain gate (0.125). Counts successful dashes by watching
        // for stamina decrements; stops counting once the body silently
        // rejects. Continues sampling travel until velocity settles, so
        // peakDistance captures the full coast.
        private void Test_ChainDash(PlayerInput input, PlayerBody body)
        {
            switch (_substate)
            {
                case 0:
                    input.SlideInput.ServerValue = true;
                    input.MoveInput.ServerValue = Vector2.zero;
                    if (IsSliding(body))
                    {
                        MarkMeasurementStart(body);
                        NextSubstate();
                    }
                    else if (SubElapsed() > 1f) Complete("chainDash FAILED — IsSliding never went true");
                    break;

                case 1:
                    input.SlideInput.ServerValue = true;
                    input.MoveInput.ServerValue = Vector2.zero;

                    float pre = body.Stamina;
                    if (pre >= 0.125f)
                    {
                        PlayerBodyAccess.DashRight(body);
                        if (body.Stamina < pre) _dashCount++;
                    }

                    SampleDashTravel(body, $"chainDash#{_dashCount}");

                    bool exhausted = body.Stamina < 0.125f;
                    bool stopped = body.Rigidbody != null
                        && Mathf.Abs(body.Rigidbody.linearVelocity.x) < 0.3f;
                    if (exhausted && stopped && TestElapsed() > 0.5f)
                    {
                        Complete($"chainDash | dashes={_dashCount} peakDist={_peakDistance:F2}m t={TestElapsed():F3}s peakVx={_peakSpeed:F2}m/s finalStamina={body.Stamina:F3}");
                    }
                    else if (TestElapsed() > 12f)
                    {
                        Complete($"chainDash TIMEOUT | dashes={_dashCount} peakDist={_peakDistance:F2}m peakVx={_peakSpeed:F2}m/s");
                    }
                    break;
            }
        }

        private void SampleDashTravel(PlayerBody body, string tag)
        {
            if (body.Rigidbody == null) return;
            float speedX = Mathf.Abs(body.Rigidbody.linearVelocity.x);
            float distance = HorizontalDistance(body.transform.position, _origin);
            if (speedX > _peakSpeed) { _peakSpeed = speedX; _peakSpeedTime = TestElapsed(); }
            if (distance > _peakDistance) _peakDistance = distance;
            PeriodicLog($"{tag} dist={distance:F2}m vX={speedX:F2}m/s stam={body.Stamina:F2}");
        }

        private void PeriodicLog(string msg)
        {
            if (Time.time - _lastLogTime < SampleInterval) return;
            _lastLogTime = Time.time;
            Debug.Log($"[GoalieMeasure] {TestName} t={TestElapsed():F2}s | {msg}");
        }

        private void Complete(string summary)
        {
            Debug.Log($"[GoalieMeasure] ====== {summary} ======");
            _phase = Phase.Complete;
            var input = ControlledPlayer?.PlayerInput;
            if (input != null)
            {
                input.SlideInput.ServerValue = false;
                input.MoveInput.ServerValue = Vector2.zero;
            }
        }

        private static bool IsSliding(PlayerBody body) =>
            body.IsSliding;

        private static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
