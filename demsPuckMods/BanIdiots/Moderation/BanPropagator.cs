using System;
using System.Collections.Generic;
using System.IO;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Pushes ban list changes into every server's ban list on this machine: permanent bans
    /// in, expired temp bans out.
    ///
    /// Fire-and-forget by design. A permanent ban is written once and then belongs to
    /// whoever maintains the list - if an admin later unbans someone by hand, nothing here
    /// puts them back. A temp ban expiry is likewise pushed to every peer once, by whichever
    /// server's sweep detects it first, because detecting it also deletes the shared store
    /// entry that would have told the other servers.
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

        /// <summary>
        /// Removes a Steam ID from every server's ban list on this machine. Used when a temp
        /// ban expires: whichever server sweeps first lifts the ban for all peers, so the
        /// shared store entry can be deleted immediately without stranding peers that sweep
        /// later - or that are stopped and would otherwise never see the expiry at all.
        /// </summary>
        public static void PropagateUnban(string steamId, string username)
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

                    bool removed = false;

                    using (FileLock.Acquire(path))
                    {
                        List<string> ids = JsonStore.ReadListOrDefault(path);

                        // Our own list is usually already clean - BanManager removed it - so
                        // this is a no-op there, same as PropagatePerma in the other direction.
                        if (ids.Remove(steamId))
                        {
                            JsonStore.WriteAtomic(path, ids);
                            removed = true;
                        }
                    }

                    if (removed)
                    {
                        // mv does not fire the watcher; a touch does.
                        File.SetLastWriteTimeUtc(path, DateTime.UtcNow);
                        Debug.Log($"{ModPaths.LogPrefix} Propagated unban of {username} ({steamId}) to {path}.");
                        ModPaths.AppendActionLog($"UNBANNED {steamId} ({username}) -> {path}");
                    }
                }
                catch (Exception ex)
                {
                    // One unreachable peer must not stop the others; its stale entry can still
                    // be removed by hand, and the sweep already lifted the ban locally.
                    Debug.LogError($"{ModPaths.LogPrefix} Failed to propagate unban of {steamId} to '{path}': {ex}");
                }
            }
        }
    }
}
