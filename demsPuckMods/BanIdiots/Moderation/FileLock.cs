using System;
using System.IO;
using System.Threading;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Cross-process advisory lock for the shared state files, built on atomic file
    /// creation because that is the one primitive that behaves identically on every
    /// filesystem. FileShare/flock semantics under Mono on Linux are not dependable enough
    /// to bet ban state on.
    ///
    /// Deliberately fails open. Three game servers wedged because one died holding a lock
    /// would be far worse than the occasional lost strike, so after the timeout we proceed
    /// anyway and say so in the log. A lock older than the stale threshold is assumed
    /// abandoned and broken.
    /// </summary>
    public sealed class FileLock : IDisposable
    {
        private const int DefaultTimeoutMs = 2000;
        private const int RetryDelayMs = 25;
        private const int StaleSeconds = 30;

        private readonly string _lockPath;
        private readonly bool _held;

        private FileLock(string lockPath, bool held)
        {
            _lockPath = lockPath;
            _held = held;
        }

        public static FileLock Acquire(string targetPath)
        {
            if (string.IsNullOrEmpty(targetPath)) return new FileLock(null, false);

            string lockPath = targetPath + ".lock";
            int waited = 0;

            while (waited < DefaultTimeoutMs)
            {
                try
                {
                    // CreateNew is atomic: exactly one process can win this call.
                    using (new FileStream(lockPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                    }

                    return new FileLock(lockPath, true);
                }
                catch (IOException)
                {
                    if (BreakIfStale(lockPath)) continue;

                    Thread.Sleep(RetryDelayMs);
                    waited += RetryDelayMs;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"{ModPaths.LogPrefix} Lock acquire failed for {lockPath}, proceeding unlocked: {ex}");
                    return new FileLock(null, false);
                }
            }

            Debug.LogWarning($"{ModPaths.LogPrefix} Timed out waiting for {Path.GetFileName(lockPath)}; proceeding without the lock.");
            return new FileLock(null, false);
        }

        private static bool BreakIfStale(string lockPath)
        {
            try
            {
                var info = new FileInfo(lockPath);
                if (!info.Exists) return true;
                if ((DateTime.UtcNow - info.CreationTimeUtc).TotalSeconds < StaleSeconds) return false;

                Debug.LogWarning($"{ModPaths.LogPrefix} Breaking stale lock {Path.GetFileName(lockPath)}.");
                File.Delete(lockPath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            if (!_held || string.IsNullOrEmpty(_lockPath)) return;

            try
            {
                File.Delete(_lockPath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to release {_lockPath}: {ex}");
            }
        }
    }
}
