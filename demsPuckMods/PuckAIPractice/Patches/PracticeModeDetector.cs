using System;
using PuckShared;
using Unity.Netcode;

namespace PuckAIPractice.Patches
{
    /// <summary>
    /// B1494+: WebSocketManager.Emit("serverAuthenticateRequest") is gone (backend moved to Puck.SocketIO).
    /// Practice is simply: this client hosts, and the server config selected the "practice" game mode.
    /// </summary>
    public static class PracticeModeDetector
    {
        public static bool IsPracticeMode
        {
            get
            {
                var nm = NetworkManager.Singleton;
                if (nm == null || !nm.IsHost) return false;
                var config = PuckSingletons.Get<ServerManager>()?.ServerConfig;
                if (config == null) return false;
                return string.Equals(config.gameMode, "practice", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(config.name, "PRACTICE", StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
