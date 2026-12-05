using System;
using HarmonyLib;
using UnityEngine;
using demsInputControl.Config;
using demsInputControl.Patches;
using demsInputControl.Singletons;
using demsInputControl.UnityPlugins;

namespace demsInputControl
{
    public class InitializeInputControl : IPuckPlugin
    {
        private static readonly Harmony harmony = new Harmony("GAFURIX.InputControl");

        public bool OnEnable()
        {
            try
            {
                Debug.Log("[InputControl] Mod enabled");
                InputControlModConfig.Initialize();
                ConfigData.Load();
                PluginBehaviour.Initialize();
                harmony.PatchAll();
                DelayChatCommand.Register();
                Debug.Log("[InputControl] Harmony patches applied");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[InputControl] OnEnable failed: {e}");
                return false;
            }
        }

        public bool OnDisable()
        {
            try
            {
                DelayChatCommand.Unregister();
                harmony.UnpatchSelf();
                Debug.Log("[InputControl] Mod disabled");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[InputControl] OnDisable failed: {e}");
                return false;
            }
        }
    }
}
