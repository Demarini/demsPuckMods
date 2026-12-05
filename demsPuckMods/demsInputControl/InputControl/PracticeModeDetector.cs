using System;
using PuckShared;
using Unity.Netcode;

namespace demsInputControl.InputControl
{
    public static class PracticeModeDetector
    {
        /// <summary>True while this client hosts a practice session.</summary>
        public static bool IsPracticeMode
        {
            get
            {
                var nm = NetworkManager.Singleton;
                if (nm == null || !nm.IsHost) return false;

                // B1494+: ServerManager has no public Instance; the practice server is the host's own
                // ServerManager whose config selects the "practice" game mode.
                var config = PuckSingletons.Get<ServerManager>()?.ServerConfig;
                if (config == null) return false;
                return string.Equals(config.gameMode, "practice", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(config.name, "PRACTICE", StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
