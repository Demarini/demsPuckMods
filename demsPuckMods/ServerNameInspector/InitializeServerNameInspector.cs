using HarmonyLib;
using System;
using UnityEngine;

namespace ServerNameInspector
{
    public class InitializeServerNameInspector : IPuckPlugin
    {
        static readonly Harmony harmony = new Harmony("dem.ServerNameInspector");

        public bool OnEnable()
        {
            Debug.Log("[ServerNameInspector] Enabled");
            try
            {
                harmony.PatchAll();
            }
            catch (Exception e)
            {
                Debug.LogError($"[ServerNameInspector] Harmony patch failed: {e}");
                return false;
            }
            return true;
        }

        public bool OnDisable()
        {
            try
            {
                harmony.UnpatchSelf();
            }
            catch (Exception e)
            {
                Debug.LogError($"[ServerNameInspector] Harmony unpatch failed: {e}");
                return false;
            }
            return true;
        }
    }
}
