using System;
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
