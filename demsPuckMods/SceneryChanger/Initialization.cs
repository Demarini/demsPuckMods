using HarmonyLib;
using SceneryChanger.Patches;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SceneryChanger
{
    public class Initialization : IPuckPlugin
    {
        static readonly Harmony harmony = new Harmony("GAFURIX.SceneryChanger");
        static readonly bool NOOP = false;

        public bool OnEnable()
        {
            if (NOOP)
            {
                Debug.Log("[SceneryChanger] NOOP mode — mod loaded but doing nothing");
                return true;
            }
            try
            {
                return DoEnable();
            }
            catch (Exception e)
            {
                // Never swallow: a quiet false hides a broken game build for a whole release.
                Debug.LogError($"[SceneryChanger] OnEnable failed: {e}");
                return false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        bool DoEnable()
        {
            Debug.Log("Entering On Enable");
            harmony.PatchAll();
            // B1494+: typed events / command router replace the old Harmony string targets.
            UIChatControllerPatch.Subscribe();      // server: !LoadMap on ClientSceneSynchronizeComplete
            Patch_LevelController.Subscribe();      // client: arena lights + cheer on GameStateChanged
            SceneryCommandPatch.Register();         // server: /sl* chat commands
            SceneryLoader.Config.ModConfig.Initialize();
            SceneryLoader.Singletons.ConfigData.Load();
            SceneryChanger.Behaviors.CoroutineRunner.Install();
            SceneryLoader.Behaviors.RinkOnlyPruner.Install();
            SceneryChanger.Behaviors.DetectGameState.Install();
            SceneryChanger.Behaviors.UpdateAudioSources.Install();
            Application.backgroundLoadingPriority = ThreadPriority.BelowNormal;
            QualitySettings.asyncUploadBufferSize = 64;
            QualitySettings.asyncUploadTimeSlice = 4;
            QualitySettings.asyncUploadPersistentBuffer = true;
            return true;
        }

        public bool OnDisable()
        {
            if (NOOP) return true;
            try { Services.RinkSceneLoader.RestoreCrowdDensity(); }
            catch (Exception e) { Debug.LogWarning($"[SceneryLoader] Crowd density restore on disable failed: {e.Message}"); }
            try
            {
                SceneryCommandPatch.Unregister();
                Patch_LevelController.Unsubscribe();
                UIChatControllerPatch.Unsubscribe();
            }
            catch (Exception e) { Debug.LogWarning($"[SceneryLoader] Event/command teardown failed: {e}"); }
            harmony.UnpatchSelf();
            try
            {
                SceneryChanger.Behaviors.CoroutineRunner.Uninstall();
                SceneryLoader.Behaviors.RinkOnlyPruner.Uninstall();
                SceneryChanger.Behaviors.DetectGameState.Uninstall();
                SceneryChanger.Behaviors.UpdateAudioSources.Uninstall();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SceneryLoader] OnDisable teardown failed: {e}");
            }
            return true;
        }
    }
}
