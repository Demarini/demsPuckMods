using System;
using System.Collections.Generic;
using System.IO;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Pushes a permanent ban into every server's ban list on this machine.
    ///
    /// Fire-and-forget by design, unlike temp bans. Temp bans are reconciled continuously
    /// because the shared store is their source of truth; a permanent ban is written once
    /// and then belongs to whoever maintains the list. If an admin later unbans someone by
    /// hand, nothing here puts them back.
    ///
    /// Each peer's BanManager is watching its own file, so touching it after the write is
    /// what makes the ban take effect without a restart - the same mechanism used to hot
    /// reload manual bans.
    /// </summary>
    public static class BanPropagator
    {
        public static void PropagatePerma(string steamId, string username)
        {
            List<string> peers = ConfigData.Instance.PeerBanListPaths;
            if (string.IsNullOrEmpty(steamId) || peers == null || peers.Count == 0) return;

            foreach (string path in peers)
            {
                try
                {
                    if (string.IsNullOrEmpty(path) || !File.Exists(path))
                    {
                        Debug.LogWarning($"{ModPaths.LogPrefix} Peer ban list '{path}' not found; skipping.");
                        continue;
                    }

                    bool added = false;

                    using (FileLock.Acquire(path))
                    {
                        List<string> ids = JsonStore.ReadListOrDefault(path);

                        // Our own list already contains it - BanManager wrote it - so this is
                        // a no-op there and the write is byte-identical. Simpler than trying
                        // to work out which of these paths belongs to this server.
                        if (!ids.Contains(steamId))
                        {
                            ids.Add(steamId);
                            JsonStore.WriteAtomic(path, ids);
                            added = true;
                        }
                    }

                    if (added)
                    {
                        // mv does not fire the watcher; a touch does.
                        File.SetLastWriteTimeUtc(path, DateTime.UtcNow);
                        Debug.Log($"{ModPaths.LogPrefix} Propagated permanent ban of {username} ({steamId}) to {path}.");
                        ModPaths.AppendActionLog($"PROPAGATED {steamId} ({username}) -> {path}");
                    }
                }
                catch (Exception ex)
                {
                    // One unreachable peer must not stop the others, and the ban has already
                    // landed locally regardless.
                    Debug.LogError($"{ModPaths.LogPrefix} Failed to propagate ban of {steamId} to '{path}': {ex}");
                }
            }
        }
    }
}
