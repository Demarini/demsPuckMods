using System;
using UnityEngine;

namespace FpsMeter
{
    public class InitializeFpsMeter : IPuckPlugin
    {
        public bool OnEnable()
        {
            try
            {
                FpsSampler.Install();
                Debug.Log("[FpsMeter] Enabled");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[FpsMeter] Failed to enable: {e}");
                return false;
            }
        }

        public bool OnDisable()
        {
            try
            {
                FpsSampler.Uninstall();
                Debug.Log("[FpsMeter] Disabled");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[FpsMeter] Failed to disable: {e}");
                return false;
            }
        }
    }
}
