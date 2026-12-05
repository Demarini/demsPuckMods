using DG.Tweening;
using HarmonyLib;
using PuckAIPractice.AI;
using PuckAIPractice.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using static PuckAIPractice.Patches.SimulateDashHelper;

namespace PuckAIPractice.Patches
{
    /// <summary>
    /// Fake-bot bodies are moved by the mod (kinematic rigidbodies for the classic goalie), so the game's
    /// force-based dash would do nothing useful for them. SimulateDash reproduces the dash as a tweened
    /// translation while mirroring the body's synced state the way PlayerBody.Dash does.
    ///
    /// B1494+: the body's synced state (isSliding, hasFallen, speed, isExtended*) lives in private
    /// NetworkVariables, written through PlayerBodyAccess; DashLeft/DashRight collapsed into the private
    /// Dash(float direction); HandleInputs became ApplyInputs(PlayerInput).
    /// </summary>
    public static class SimulateDashHelper
    {
        public class SimulateDashState : MonoBehaviour
        {
            public Tween MoveTween;
            public Tween DragTween;
            public Tween LegTween;
            public bool IsDashing;
        }

        public static bool SimulateDash(PlayerBody __instance, Vector3 dashDir)
        {
            var state = __instance.GetComponent<SimulateDashState>() ??
                        __instance.gameObject.AddComponent<SimulateDashState>();

            if (!PlayerBodyAccess.GetPrivateBool(__instance, "canDash", true) || !__instance.IsSliding)
                return false;

            state.IsDashing = true;
            Rigidbody rb = __instance.Rigidbody;
            float dashVelocity = PlayerBodyAccess.GetPrivateFloat(__instance, "dashVelocity", 6f);
            float dashDragTime = PlayerBodyAccess.GetPrivateFloat(__instance, "dashDragTime", 1f);
            float originalZ = rb.position.z;
            Vector3 dashTarget = rb.position + dashDir * dashVelocity;
            dashTarget.z = originalZ;

            state.MoveTween?.Kill();
            state.DragTween?.Kill();
            state.LegTween?.Kill();

            __instance.StartCoroutine(MoveFakePlayer(__instance, dashTarget, dashDragTime));

            state.DragTween = DOTween.To(() => __instance.Movement.AmbientDrag,
                                         v => __instance.Movement.AmbientDrag = v,
                                         0f, dashDragTime)
                                    .OnComplete(() => __instance.HasDashed = false)
                                    .SetEase(Ease.Linear);
            PlayerBodyAccess.SetPrivate(__instance, "dashDragTween", state.DragTween);

            state.LegTween = DOVirtual.DelayedCall(dashDragTime / 4f, () =>
            {
                __instance.HasDashExtended = false;
            }, true);
            PlayerBodyAccess.SetPrivate(__instance, "dashLegPadTween", state.LegTween);

            __instance.HasDashed = true;
            __instance.Movement.AmbientDrag = PlayerBodyAccess.GetPrivateFloat(__instance, "dashDrag", 5f);
            __instance.HasDashExtended = true;
            PlayerBodyAccess.SetExtendedLeft(__instance, dashDir.x < 0);
            PlayerBodyAccess.SetExtendedRight(__instance, dashDir.x > 0);
            return true;
        }

        // B1494+: net positions from the scene (GoalRegistry); the old ±40.23 constants were off on B1551.
        static Vector3 redNetCenter => PuckAIPractice.Utilities.RinkGeometry.NetCenter(PlayerTeam.Red, 0.8f);
        static Vector3 blueNetCenter => PuckAIPractice.Utilities.RinkGeometry.NetCenter(PlayerTeam.Blue, 0.8f);
        static float overshootDistanceThreshold = 2f;
        public static bool IsBehindNetRed;
        public static float SignedLateralOffsetRed;
        public static bool IsBehindNetBlue;
        public static float SignedLateralOffsetBlue;
        public static Vector3 ProjectedPointRed;
        public static Vector3 ProjectedPointBlue;

        private static IEnumerator MoveFakePlayer(PlayerBody body, Vector3 target, float duration)
        {
            const float slideTurnMultiplier = 2f;
            const float jumpTurnMultiplier = 5f;
            const float fallenDrag = 0.2f;
            const float stopDrag = 2.5f;
            const float slideDrag = 0.2f;
            const float hoverDistance = 1.2f;
            const float slideHoverDistance = 0.8f;

            float elapsed = 0f;
            Vector3 start = body.transform.position;
            List<Vector3> positionHistory = new List<Vector3>();
            const int maxHistoryFrames = 5;

            var state = body.GetComponent<SimulateDashState>() ??
                        body.gameObject.AddComponent<SimulateDashState>();
            state.IsDashing = true;

            PlayerBodyAccess.SetSliding(body, true);
            body.HasSlipped = true;
            PlayerBodyAccess.SetFallen(body, false);
            PlayerBodyAccess.SetSpeed(body, body.Movement.Speed);
            body.Movement.Sprint = body.IsSprinting;
            body.Movement.TurnMultiplier = body.IsSliding ? slideTurnMultiplier :
                                            body.IsJumping ? jumpTurnMultiplier : 1f;
            body.Movement.AmbientDrag = body.HasFallen ? fallenDrag :
                                         body.HasDashed ? body.Movement.AmbientDrag :
                                         body.IsStopping ? stopDrag :
                                         body.IsSliding ? slideDrag : 0f;
            body.Hover.TargetDistance = body.IsSliding ? slideHoverDistance :
                                        body.KeepUpright.Balance * hoverDistance;
            body.Skate.Intensity = (body.IsSliding || body.IsStopping || !body.IsGrounded) ?
                                    0f : body.KeepUpright.Balance;
            body.VelocityLean.AngularIntensity = Mathf.Max(0.1f, body.Movement.NormalizedMaximumSpeed) /
                                                 (body.IsSliding ? 2f : (body.IsJumping ? 2f : 1f));
            body.VelocityLean.Inverted = !body.IsJumping && !body.IsSliding && body.Movement.IsMovingBackwards;
            body.VelocityLean.UseWorldLinearVelocity = body.IsJumping || body.IsSliding;
            PlayerBodyAccess.UpdateAudio(body);

            while (elapsed < duration && state.IsDashing)
            {
                var player = body.Player;
                if (player == null) break;
                bool isRed = player.Team == PlayerTeam.Red;
                Vector3 pos = body.transform.position;
                positionHistory.Add(pos);
                if (positionHistory.Count > maxHistoryFrames)
                    positionHistory.RemoveAt(0);
                Vector3 historyMoveDir = Vector3.zero;
                if (positionHistory.Count >= 2)
                    historyMoveDir = (pos - positionHistory[0]).normalized;

                pos.y = 0f;
                if (isRed) ProjectedPointRed.y = 0f; else ProjectedPointBlue.y = 0f;

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                Vector3 toTarget = ((isRed ? ProjectedPointRed : ProjectedPointBlue) - pos).normalized;
                float alignment = Vector3.Dot(historyMoveDir, toTarget);

                if (isRed ? IsBehindNetRed : IsBehindNetBlue)
                {
                    Vector3 goalRight = isRed ? Vector3.left : Vector3.right;
                    float signedOffset = isRed ? SignedLateralOffsetRed : SignedLateralOffsetBlue;
                    if (historyMoveDir.sqrMagnitude > 0.001f)
                    {
                        float directionalAlignment = Vector3.Dot(historyMoveDir, goalRight * Mathf.Sign(signedOffset));
                        if (directionalAlignment < -0.5f)
                            break;
                    }
                }
                if (t > 0.05f && alignment < -0.5f)
                    break;

                body.transform.position = Vector3.Lerp(start, target, EaseOutQuad(t));
                PlayerBodyAccess.UpdateAudio(body);
                yield return null;
            }

            state.IsDashing = false;
            PlayerBodyAccess.SetSliding(body, false);
            body.HasSlipped = false;
            PlayerBodyAccess.UpdateAudio(body);
        }

        private static float EaseOutQuad(float t)
        {
            return 1 - (1 - t) * (1 - t);
        }
    }

    [HarmonyPatch(typeof(Movement), "FixedUpdate")]
    public class MovementFixedUpdatePatch
    {
        static bool Prefix(Movement __instance)
        {
            // Movement.PlayerBody is gone; the body is on the same GameObject (PlayerBody.Movement points back here).
            var playerBody = __instance.GetComponent<PlayerBody>();
            if (playerBody != null && FakePlayerRegistry.IsFake(playerBody.Player))
            {
                return false; // skip FixedUpdate entirely
            }
            return true;
        }
    }

    /// <summary>DashLeft/DashRight became Dash(float direction): direction &lt; 0 is left, &gt; 0 is right.</summary>
    [HarmonyPatch(typeof(PlayerBody), "Dash", new[] { typeof(float) })]
    public static class DashSimPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(PlayerBody __instance, float direction)
        {
            if (!NetworkManager.Singleton.IsServer || !FakePlayerRegistry.IsFake(__instance.Player))
                return true;
            Vector3 dashDir = direction < 0f ? -__instance.transform.right : __instance.transform.right;
            return !SimulateDash(__instance, dashDir);
        }
    }

    [HarmonyPatch(typeof(PlayerBody), "CancelDash")]
    public static class CancelDashSimPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(PlayerBody __instance)
        {
            if (!NetworkManager.Singleton.IsServer)
                return false;
            if (!FakePlayerRegistry.IsFake(__instance.Player))
                return true;

            var state = __instance.GetComponent<SimulateDashState>();
            if (state == null)
                return false;

            state.MoveTween?.Kill();
            state.MoveTween = null;
            state.DragTween?.Kill();
            state.DragTween = null;
            state.LegTween?.Kill();
            state.LegTween = null;
            state.IsDashing = false;
            __instance.HasDashed = false;
            __instance.HasDashExtended = false;
            PlayerBodyAccess.SetExtendedLeft(__instance, false);
            PlayerBodyAccess.SetExtendedRight(__instance, false);
            __instance.Movement.AmbientDrag = 0f;
            return false; // skip original
        }
    }

    [HarmonyPatch(typeof(PlayerBody), "FixedUpdate")]
    public static class PlayerBody_FixedUpdate_Patch
    {
        [HarmonyPrefix]
        public static bool Prefix(PlayerBody __instance)
        {
            if (FakePlayerRegistry.IsFake(__instance.Player))
            {
                RunCustomFixedUpdate(__instance);
                return false; // skip original
            }
            return true;
        }

        private static void RunCustomFixedUpdate(PlayerBody __instance)
        {
            if (!__instance.Player)
                return;
            var playerInput = __instance.Player.PlayerInput;
            if (!playerInput)
                return;
            if (!__instance.Player.IsReplay)
            {
                try
                {
                    PlayerBodyAccess.ApplyInputs(__instance, playerInput);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[PuckAIPractice] ApplyInputs failed for fake bot: {e.Message}");
                }
            }
            PlayerBodyAccess.UpdateAudio(__instance);
        }
    }
}
