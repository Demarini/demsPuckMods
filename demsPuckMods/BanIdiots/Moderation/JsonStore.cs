using System;
using System.Collections.Generic;
using System.IO;
using BanIdiots.Config;
using Newtonsoft.Json;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Small JSON read/write helper for the mod's state files.
    ///
    /// Writes go to a temp file and are then moved into place, so a crash or a full disk
    /// mid-write leaves the previous good file intact rather than a truncated one. These
    /// files hold ban state; a corrupted write means someone's punishment silently vanishes.
    /// </summary>
    public static class JsonStore
    {
        /// <summary>
        /// Read-modify-write under a lock, which is the only safe way to touch a file three
        /// servers share.
        ///
        /// The naive alternative - keep the dataset in memory and write it whole - loses
        /// data continuously rather than occasionally: a server that loaded at boot would
        /// erase every change the other two made since, on every single write. Always
        /// re-reading immediately before mutating is what makes sharing viable at all.
        /// </summary>
        public static void Mutate<T>(string path, Action<T> mutate) where T : class, new()
        {
            if (string.IsNullOrEmpty(path) || mutate == null) return;

            using (FileLock.Acquire(path))
            {
                T data = ReadOrDefault<T>(path);
                mutate(data);
                WriteAtomic(path, data);
            }
        }

        public static void WriteAtomic<T>(string path, T value)
        {
            if (string.IsNullOrEmpty(path)) return;

            string tmp = path + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(value, Formatting.Indented));

            if (File.Exists(path))
            {
                // Replace() is atomic on NTFS and preserves the original as nothing
                // (no backup file requested), which is what we want here.
                File.Replace(tmp, path, null);
            }
            else
            {
                File.Move(tmp, path);
            }
        }

        /// <summary>
        /// Reads a bare JSON array of strings, which is the shape of the game's own
        /// banned_steam_ids.json. Returns empty rather than throwing so a malformed peer
        /// list cannot take down the ban that is already in progress.
        /// </summary>
        public static List<string> ReadListOrDefault(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return new List<string>();

            try
            {
                return JsonConvert.DeserializeObject<List<string>>(File.ReadAllText(path)) ?? new List<string>();
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Could not read list from {path}: {ex}");
                return new List<string>();
            }
        }

        /// <summary>
        /// Reads and deserialises, returning a fresh instance when the file is missing.
        /// A corrupt file is renamed aside rather than deleted so it can be inspected,
        /// and the caller starts from empty instead of crashing the mod on load.
        /// </summary>
        public static T ReadOrDefault<T>(string path) where T : class, new()
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return new T();

            try
            {
                return JsonConvert.DeserializeObject<T>(File.ReadAllText(path)) ?? new T();
            }
            catch (Exception ex)
            {
                string quarantine = path + ".corrupt";
                Debug.LogError($"{ModPaths.LogPrefix} {Path.GetFileName(path)} is unreadable, moving to {Path.GetFileName(quarantine)} and starting empty: {ex}");

                try
                {
                    if (File.Exists(quarantine)) File.Delete(quarantine);
                    File.Move(path, quarantine);
                }
                catch (Exception moveEx)
                {
                    Debug.LogError($"{ModPaths.LogPrefix} Could not quarantine {path}: {moveEx}");
                }

                return new T();
            }
        }
    }
}
