using HarmonyLib;
using System;
using MOTD.Behaviors;
using MOTD.Config;
using MOTD.Patches;
using MOTD.Singletons;
using UnityEngine;
using UnityEngine.Rendering;

namespace MOTD
{
    public class MOTDInitialize : IPuckPlugin
    {
        static readonly Harmony harmony = new Harmony("GAFURIX.MOTD");

        public bool OnEnable()
        {
            try
            {
                harmony.PatchAll();
                MOTDConfig.Initialize();
                ConfigData.Load();
                MotdWelcome.Subscribe();
                if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null)
                    SimpleModal.Install();
                return true;
            }
            catch (Exception e)
            {
                // Never swallow this silently: a quiet false hides a broken game build for a whole release.
                Debug.LogError($"[MOTD] OnEnable failed: {e}");
                return false;
            }
        }

        public bool OnDisable()
        {
            try
            {
                MotdWelcome.Unsubscribe();
                harmony.UnpatchSelf();
                SimpleModal.Uninstall();
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[MOTD] OnDisable failed: {e}");
                return false;
            }
        }
    }
}
