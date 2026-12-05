using System;
using System.Collections.Generic;
using PuckShared;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Defender
{
    /// <summary>/defender &lt;LW|C|RW|LD|RD&gt; | /defender all | /defender clear [position]. Host only. (ChatCommand registration, B1494+.)</summary>
    public static class DefenderCommands
    {
        private static readonly HashSet<string> AllowedPositions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LW", "C", "RW", "LD", "RD"
        };

        public static void Register()
        {
            PuckChatCommands.Register(new ChatCommand(new[] { "/defender" }, "<LW|C|RW|LD|RD> | all | clear [position]",
                "Spawn a defending bot opposite you (host only)", Run, PlayerPermission.Everyone, 1));
        }

        static void Run(Player player, string[] args)
        {
            var nm = NetworkManager.Singleton;
            ulong senderId = player.OwnerClientId;
            if (nm == null || !nm.IsServer || senderId != nm.LocalClientId)
            {
                Debug.Log($"[Defender] /defender ignored: caller {senderId} is not host");
                return;
            }
            Debug.Log("[Defender] /defender received");

            var first = args[0].ToUpperInvariant();
            if (first == "CLEAR")
            {
                if (args.Length >= 2)
                {
                    var targetPos = args[1].ToUpperInvariant();
                    if (!AllowedPositions.Contains(targetPos))
                    {
                        Debug.Log($"[Defender] invalid position '{args[1]}'. Allowed: LW, C, RW, LD, RD");
                        return;
                    }
                    DefenderSpawner.DespawnAt(targetPos);
                }
                else
                {
                    DefenderSpawner.DespawnAll();
                }
                return;
            }

            var callerTeam = player.Team;
            var botTeam = (callerTeam == PlayerTeam.Red) ? PlayerTeam.Blue : PlayerTeam.Red;

            if (first == "ALL")
            {
                var positions = new[] { "LD", "RD", "C", "LW", "RW" };
                int spawned = 0;
                foreach (var pos in positions)
                {
                    if (DefenderSpawner.Spawn(botTeam, pos, senderId) != null) spawned++;
                }
                Debug.Log($"[Defender] /defender all: spawned {spawned} of {positions.Length} on team {botTeam}");
                return;
            }

            if (!AllowedPositions.Contains(first))
            {
                Debug.Log($"[Defender] invalid position '{args[0]}'. Allowed: LW, C, RW, LD, RD, or 'all'");
                return;
            }
            DefenderSpawner.Spawn(botTeam, first, senderId);
        }
    }
}
