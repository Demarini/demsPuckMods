using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class MuteListManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MuteListManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly HashSet<string> steamIds = new HashSet<string>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		steamIds.Clear();
	}, "MuteListManager");

	public static void Initialize()
	{
		Load();
		eventListener.Subscribe<MuteListChangeRequested>(OnMuteListChangeRequested);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	public static bool IsMuted(string steamId)
	{
		return steamIds.Contains(steamId);
	}

	private static void Load()
	{
		steamIds.Clear();
		string text = SaveManager.GetString("muteList", null);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			steamIds.UnionWith(JsonSerializer.Deserialize<string[]>(text) ?? Array.Empty<string>());
		}
		catch (JsonException ex)
		{
			Logger.Error("Failed to load the mute list, starting with nobody muted: " + ex.Message);
		}
	}

	private static void Save()
	{
		SaveManager.SetString("muteList", JsonSerializer.Serialize(steamIds));
	}

	private static void OnMuteListChangeRequested(MuteListChangeRequested message)
	{
		string steamId = message.SteamId;
		if (string.IsNullOrEmpty(steamId))
		{
			Logger.Error("Failed to change the mute list: missing Steam ID");
			return;
		}
		bool flag = steamIds.Contains(steamId);
		if (flag != message.IsMuted)
		{
			if (message.IsMuted)
			{
				steamIds.Add(steamId);
			}
			else
			{
				steamIds.Remove(steamId);
			}
			Save();
			EventManager.Trigger(new MuteListChanged(steamId, flag, message.IsMuted));
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		steamIds.Clear();
	}
}
