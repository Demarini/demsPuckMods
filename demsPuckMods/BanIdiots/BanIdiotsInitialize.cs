using System;
using BanIdiots.Config;
using HarmonyLib;
using UnityEngine;

namespace BanIdiots
{
    public class BanIdiots : IPuckPlugin
    {
        private static readonly Harmony harmony = new Harmony("com.dem.BanIdiots");

        public bool OnEnable()
        {
            try
            {
                ModPaths.Initialize();
                ConfigData.Load();

                // Must follow the config load: the config always lives beside the DLL, but
                // the state files may be shared with the other servers on this box.
                ModPaths.ApplySharedState(ConfigData.Instance.SharedStatePath);

                WordList.Load();
                StrikeStore.Load();
                TempBanStore.Load();
                BanRecords.Load();
                VoteGuard.Reset();

                // A ban that ran out while the server was stopped has to lift on the way
                // back up, not merely on the next timer tick.
                TempBanStore.Sweep();

                harmony.PatchAll();
                BanIdiotsTicker.Install();
                GameEvents.Install();

                ConfigData config = ConfigData.Instance;
                Debug.Log($"{ModPaths.LogPrefix} Enabled. {WordList.LoadedWordCount} words loaded, " +
                          $"{TempBanStore.ActiveCount} temp bans active, {BanRecords.TrackedPlayers} on the ban record, " +
                          $"dryRun={config.DryRun}.");

                VoteGuardConfig vote = config.VoteGuard;
                Debug.Log($"{ModPaths.LogPrefix} Vote guard {(vote.Enabled ? "on" : "off")}: min {vote.MinimumPlayers} players, " +
                          $"{vote.JoinGraceSeconds}s join grace, {vote.InitiatorCooldownSeconds}s initiator cooldown, " +
                          $"{vote.RecentlyKickedMinutes}min recently-kicked window.");

                if (config.DryRun)
                {
                    Debug.LogWarning($"{ModPaths.LogPrefix} DRY RUN is on - matches are logged to " +
                                     "BanIdiotsActions.log but nobody is banned. Set \"DryRun\": false in " +
                                     "BanIdiotsConfig.local.json to start enforcing.");
                }

                return true;
            }
            catch (Exception ex)
            {
                // Returning false without logging is how the b897 minimap regression hid for
                // an entire game build. The loader shows nothing useful, so say it here.
                Debug.LogError($"{ModPaths.LogPrefix} OnEnable failed: {ex}");
                return false;
            }
        }

        public bool OnDisable()
        {
            try
            {
                GameEvents.Uninstall();
                BanIdiotsTicker.Uninstall();
                harmony.UnpatchSelf();
                Debug.Log($"{ModPaths.LogPrefix} Disabled.");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} OnDisable failed: {ex}");
                return false;
            }
        }
    }
}
