using System;
using System.Collections.Generic;
using PuckAIPractice.Utilities;
using PuckShared;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Chaser
{
    /// <summary>/chaser &lt;LW|C|RW|LD|RD&gt; | /chaser clear [position]. Host only. (ChatCommand registration, B1494+.)</summary>
    public static class ChaserCommands
    {
        private static readonly HashSet<string> AllowedPositions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LW", "C", "RW", "LD", "RD"
        };

        public static void Register()
        {
            PuckChatCommands.Register(new ChatCommand(new[] { "/chaser" }, "<LW|C|RW|LD|RD> | clear [position]",
                "Spawn a puck-chasing bot opposite you (host only)", Run, PlayerPermission.Everyone, 0));
        }

        static void Run(Player player, string[] args)
        {
            var nm = NetworkManager.Singleton;
            ulong senderId = player.OwnerClientId;
            if (nm == null || !nm.IsServer || senderId != nm.LocalClientId)
            {
                Debug.Log($"[Chaser] /chaser ignored: caller {senderId} is not host");
                return;
            }
            Debug.Log("[Chaser] /chaser received");

            if (args == null || args.Length < 1)
            {
                // Legacy no-arg form: one chaser attacker for blue (what ProcessChatCommands used to do).
                BotSpawning.SpawnChaser(PlayerTeam.Blue, PlayerRole.Attacker);
                return;
            }

            var first = args[0].ToUpperInvariant();
            if (first == "CLEAR")
            {
                if (args.Length >= 2)
                {
                    var targetPos = args[1].ToUpperInvariant();
                    if (!AllowedPositions.Contains(targetPos))
                    {
                        Debug.Log($"[Chaser] invalid position '{args[1]}'. Allowed: LW, C, RW, LD, RD");
                        return;
                    }
                    ChaserSpawner.DespawnAt(targetPos);
                }
                else
                {
                    ChaserSpawner.DespawnAll();
                }
                return;
            }

            if (!AllowedPositions.Contains(first))
            {
                Debug.Log($"[Chaser] invalid position '{args[0]}'. Allowed: LW, C, RW, LD, RD");
                return;
            }

            var callerTeam = player.Team;
            var botTeam = (callerTeam == PlayerTeam.Red) ? PlayerTeam.Blue : PlayerTeam.Red;
            ChaserSpawner.Spawn(botTeam, first, senderId);
        }
    }
}
