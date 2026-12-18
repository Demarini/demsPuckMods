using System;
using HarmonyLib;
using UnityEngine;
using demsInputControl.Logging;
using demsInputControl.Singletons;
using demsInputControl.Utils;

namespace demsInputControl.InputControl
{
    public static class LocalPlayerLocator
    {
        public static PlayerBody Cached { get; private set; }

        public static bool TryFind()
        {
            // B1494+: the static PlayerRegistry tracks the local player; no scene scan needed.
            var body = PlayerRegistry.LocalPlayer?.PlayerBody;
            if (body != null)
            {
                Cached = body;
                InputControlLogger.Log(LogCategory.StopControl, $"[InputControl] Found local player: {body.name}");
                return true;
            }
            return false;
        }
    }

    [HarmonyPatch]
    public static class StopOverridePatch
    {
        private static float lastStopTime = 0f;
        public static bool IsAutoStopping = false;
        public static bool LastForceStopInput = false;
        public static bool ShouldForceStopInput = false;
        public static StopDirection CurrentStopDirection = StopDirection.None;

        public static bool ShouldForceStopInputChanged
        {
            get { return LastForceStopInput != ShouldForceStopInput; }
        }

        [HarmonyPatch(typeof(PlayerBody), "FixedUpdate")]
        public static class PlayerBodyVelocityTrackerPatch
        {
            static int UpdatePerFrame = 0;
            static int FixedUpdateCount = 0;
            static float TimePassed = 0;

            [HarmonyPostfix]
            public static void Postfix(PlayerBody __instance)
            {
                TimePassed += Time.fixedDeltaTime;
                FixedUpdateCount++;
                if (FixedUpdateCount <= UpdatePerFrame) return;
                FixedUpdateCount = 0;

                if (__instance == null)
                {
                    if (LocalPlayerLocator.Cached == null)
                        LocalPlayerLocator.TryFind();
                    LocalVelocityTracker.Update(__instance);
                    return;
                }

                // PlayerBody.Player is a plain field again in B1494+ but can still be null briefly after spawn.
                var player = __instance.Player;
                if (player == null)
                {
                    InputControlLogger.Log(LogCategory.StopControl, "Player Is Null");
                    return;
                }
                if (!player.IsLocalPlayer)
                    return;

                LocalPlayerLocator.TryFind();
                if (__instance.Rigidbody == null)
                    InputControlLogger.Log(LogCategory.StopControl, "Rigid Body Null");
                else
                    InputControlLogger.Log(LogCategory.StopControl, $"Rigid Body Velo: {__instance.Rigidbody.linearVelocity}");
                LocalVelocityTracker.Update(__instance);
                TimePassed = 0;
            }
        }

        /// <summary>
        /// PlayerInput.Update runs UpdateInputs (reads the keyboard into *.ClientValue) and then
        /// ClientTick (sends whatever HasChanged). Forcing the stop key on between those two steps
        /// lets the game's own tick and latency simulator deliver it, instead of the mod sending
        /// RPCs itself as it did before B1494.
        /// </summary>
        [HarmonyPatch(typeof(PlayerInput), "UpdateInputs")]
        public static class PlayerInputUpdateInputsPatch
        {
            public static void Postfix(PlayerInput __instance)
            {
                if (IsAutoStopping && ShouldForceStopInput)
                {
                    LastForceStopInput = ShouldForceStopInput;
                    __instance.StopInput.ClientValue = true;
                }
            }
        }

        [HarmonyPatch(typeof(PlayerInput), "Update")]
        public static class PlayerInputUpdatePatch
        {
            public static void Postfix(PlayerInput __instance)
            {
                if (!IsAutoStopping)
                    return;

                float localZVel = LocalVelocityTracker.LastLocalZVelocity;
                float veloBeforeStopping = 0.05f;
                bool clearStop = false;
                bool holdingForward = __instance.MoveInput.ClientValue.y > 0.15f;
                bool holdingBackward = __instance.MoveInput.ClientValue.y < -0.15f;
                bool almostStopped = Mathf.Abs(localZVel) < veloBeforeStopping;

                switch (CurrentStopDirection)
                {
                    case StopDirection.FromBackwardToForward:
                        clearStop = (localZVel > veloBeforeStopping && !holdingBackward) || (almostStopped && holdingForward);
                        break;
                    case StopDirection.FromForwardToBackward:
                        clearStop = (localZVel < veloBeforeStopping * -1 && !holdingForward) || (almostStopped && holdingBackward);
                        break;
                }
                if (almostStopped && (holdingForward || holdingBackward))
                    clearStop = true;
                if (!holdingForward && !holdingBackward && almostStopped)
                    clearStop = true;

                if (clearStop)
                {
                    IsAutoStopping = false;
                    ShouldForceStopInput = false;
                    LastForceStopInput = false;
                    CurrentStopDirection = StopDirection.None;
                    __instance.StopInput.ClientValue = false;
                }
            }
        }

        [HarmonyPatch(typeof(PlayerInput), "Client_MoveInputRpc")]
        [HarmonyPrefix]
        private static bool AutoStopWhenReversing(PlayerInput __instance, short x, short y)
        {
            InputControlLogger.Log(LogCategory.StopControl, "[InputControl] MoveInputRPC");
            var forceStopConfig = ConfigData.Instance.ForceStopWhenChangingDirection;
            if (forceStopConfig == null) return true;
            if (!forceStopConfig.ForceStopWhenBackwardsToForwards && !forceStopConfig.ForceStopWhenForwardsToBackwards) return true;

            InputControlLogger.Log(LogCategory.StopControl, $"Player Local Velocity Z {LocalVelocityTracker.LastLocalZVelocity}");
            Vector2 inputDir = new Vector2(
                NetworkUtils.DecompressShortToFloat(x, -1f, 1f),
                NetworkUtils.DecompressShortToFloat(y, -1f, 1f));

            // PlayerInput.TickRate is gone; inputs tick at the server input rate the client was told about (B1692 renamed Server.FrameRate to InputRate, matching PlayerInput.tickAccumulator).
            int frameRate = GlobalStateManager.Server.InputRate;
            float tickRate = frameRate > 0 ? frameRate : 200f;
            float tickInterval = 1f / tickRate;
            float now = Time.time;

            bool pressingForward = inputDir.y > 0.15f;
            bool pressingBackward = inputDir.y < -0.15f;
            float localZVelocity = LocalVelocityTracker.LastLocalZVelocity;
            bool movingBackwards = localZVelocity < -0.15f;
            bool movingForwards = localZVelocity > 0.15f;

            bool shouldStop =
                (forceStopConfig.ForceStopWhenBackwardsToForwards && movingBackwards && pressingForward) ||
                (forceStopConfig.ForceStopWhenForwardsToBackwards && movingForwards && pressingBackward);
            InputControlLogger.Log(LogCategory.StopControl, $"Player Input Dir Y {inputDir.y}");
            InputControlLogger.Log(LogCategory.StopControl, $"Should Stop {shouldStop}");

            const float AutoStopTriggerMinSpeed = 1.0f;
            if (Mathf.Abs(localZVelocity) < AutoStopTriggerMinSpeed)
                shouldStop = false;

            if (shouldStop)
            {
                if (now - lastStopTime >= tickInterval)
                {
                    ShouldForceStopInput = true;
                    InputControlLogger.Log(LogCategory.StopControl, "ShouldForceStopInput True");
                    if (movingBackwards && pressingForward)
                        CurrentStopDirection = StopDirection.FromBackwardToForward;
                    else if (movingForwards && pressingBackward)
                        CurrentStopDirection = StopDirection.FromForwardToBackward;
                    else
                        CurrentStopDirection = StopDirection.None;
                    __instance.StopInput.ClientValue = true;
                    lastStopTime = now;
                    IsAutoStopping = true;
                }
            }
            else if (IsAutoStopping)
            {
                IsAutoStopping = false;
                ShouldForceStopInput = false;
                LastForceStopInput = false;
                CurrentStopDirection = StopDirection.None;
                __instance.StopInput.ClientValue = false;
            }
            return true;
        }
    }

    public enum StopDirection
    {
        None,
        FromBackwardToForward,
        FromForwardToBackward
    }
}
