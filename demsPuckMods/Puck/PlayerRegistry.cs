using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000362 RID: 866
public static class PlayerRegistry
{
	// Token: 0x170004D9 RID: 1241
	// (get) Token: 0x06001E44 RID: 7748 RVA: 0x00050DBE File Offset: 0x0004EFBE
	// (set) Token: 0x06001E45 RID: 7749 RVA: 0x00050DC5 File Offset: 0x0004EFC5
	[AutoStaticsCleanup]
	public static Player LocalPlayer { get; private set; }

	// Token: 0x06001E46 RID: 7750 RVA: 0x00050DCD File Offset: 0x0004EFCD
	public static void Add(Player player)
	{
		PlayerRegistry.players.Add(player);
		if (player.IsReplay)
		{
			PlayerRegistry.replayPlayers.Add(player);
		}
		else
		{
			PlayerRegistry.nonReplayPlayers.Add(player);
		}
		if (player.IsLocalPlayer)
		{
			PlayerRegistry.LocalPlayer = player;
		}
	}

	// Token: 0x06001E47 RID: 7751 RVA: 0x00050E08 File Offset: 0x0004F008
	public static void Remove(Player player)
	{
		PlayerRegistry.players.Remove(player);
		PlayerRegistry.nonReplayPlayers.Remove(player);
		PlayerRegistry.replayPlayers.Remove(player);
		if (PlayerRegistry.LocalPlayer == player)
		{
			PlayerRegistry.LocalPlayer = null;
		}
	}

	// Token: 0x06001E48 RID: 7752 RVA: 0x00050E41 File Offset: 0x0004F041
	public static void AddPlayerBody(PlayerBody playerBody)
	{
		PlayerRegistry.playerBodies.Add(playerBody);
	}

	// Token: 0x06001E49 RID: 7753 RVA: 0x00050E4E File Offset: 0x0004F04E
	public static void RemovePlayerBody(PlayerBody playerBody)
	{
		PlayerRegistry.playerBodies.Remove(playerBody);
	}

	// Token: 0x06001E4A RID: 7754 RVA: 0x00050E5C File Offset: 0x0004F05C
	public static void AddStick(Stick stick)
	{
		PlayerRegistry.sticks.Add(stick);
	}

	// Token: 0x06001E4B RID: 7755 RVA: 0x00050E69 File Offset: 0x0004F069
	public static void RemoveStick(Stick stick)
	{
		PlayerRegistry.sticks.Remove(stick);
	}

	// Token: 0x06001E4C RID: 7756 RVA: 0x00050E77 File Offset: 0x0004F077
	public static void AddPosition(PlayerPosition playerPosition)
	{
		PlayerRegistry.playerPositions.Add(playerPosition);
	}

	// Token: 0x06001E4D RID: 7757 RVA: 0x00050E84 File Offset: 0x0004F084
	public static void RemovePosition(PlayerPosition playerPosition)
	{
		PlayerRegistry.playerPositions.Remove(playerPosition);
	}

	// Token: 0x06001E4E RID: 7758 RVA: 0x00050E92 File Offset: 0x0004F092
	public static IReadOnlyList<PlayerPosition> GetPlayerPositions()
	{
		return PlayerRegistry.playerPositions;
	}

	// Token: 0x06001E4F RID: 7759 RVA: 0x00050E9C File Offset: 0x0004F09C
	public static PlayerPosition GetPlayerPosition(PlayerTeam team, string name)
	{
		for (int i = 0; i < PlayerRegistry.playerPositions.Count; i++)
		{
			if (PlayerRegistry.playerPositions[i].Team == team && PlayerRegistry.playerPositions[i].Name == name)
			{
				return PlayerRegistry.playerPositions[i];
			}
		}
		return null;
	}

	// Token: 0x06001E50 RID: 7760 RVA: 0x00050EF6 File Offset: 0x0004F0F6
	public static IReadOnlyList<Player> GetPlayers(bool includeReplay = false)
	{
		if (!includeReplay)
		{
			return PlayerRegistry.nonReplayPlayers;
		}
		return PlayerRegistry.players;
	}

	// Token: 0x06001E51 RID: 7761 RVA: 0x00050F06 File Offset: 0x0004F106
	public static IReadOnlyList<Player> GetReplayPlayers()
	{
		return PlayerRegistry.replayPlayers;
	}

	// Token: 0x06001E52 RID: 7762 RVA: 0x00050F0D File Offset: 0x0004F10D
	public static IReadOnlyList<PlayerBody> GetPlayerBodies()
	{
		return PlayerRegistry.playerBodies;
	}

	// Token: 0x06001E53 RID: 7763 RVA: 0x00050F14 File Offset: 0x0004F114
	public static IReadOnlyList<Stick> GetSticks()
	{
		return PlayerRegistry.sticks;
	}

	// Token: 0x06001E54 RID: 7764 RVA: 0x00050F1C File Offset: 0x0004F11C
	public static List<Player> GetPlayersByTeam(PlayerTeam team, bool includeReplay = false)
	{
		return (from player in PlayerRegistry.GetPlayers(includeReplay)
		where player.Team == team
		select player).ToList<Player>();
	}

	// Token: 0x06001E55 RID: 7765 RVA: 0x00050F54 File Offset: 0x0004F154
	public static List<Player> GetPlayersByTeams(PlayerTeam[] teams, bool includeReplay = false)
	{
		return (from player in PlayerRegistry.GetPlayers(includeReplay)
		where teams.Contains(player.Team)
		select player).ToList<Player>();
	}

	// Token: 0x06001E56 RID: 7766 RVA: 0x00050F8C File Offset: 0x0004F18C
	public static int CountPlayersByTeam(PlayerTeam team)
	{
		int num = 0;
		using (List<Player>.Enumerator enumerator = PlayerRegistry.nonReplayPlayers.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Team == team)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06001E57 RID: 7767 RVA: 0x00050FE8 File Offset: 0x0004F1E8
	public static Player GetPlayerByClientId(ulong clientId)
	{
		foreach (Player player in PlayerRegistry.nonReplayPlayers)
		{
			if (player.OwnerClientId == clientId)
			{
				return player;
			}
		}
		return null;
	}

	// Token: 0x06001E58 RID: 7768 RVA: 0x00051044 File Offset: 0x0004F244
	public static Player GetPlayerByUsername(string username, bool caseSensitive = false)
	{
		StringComparison comparisonType = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
		foreach (Player player in PlayerRegistry.nonReplayPlayers)
		{
			if (string.Equals(player.Username, username, comparisonType))
			{
				return player;
			}
		}
		return null;
	}

	// Token: 0x06001E59 RID: 7769 RVA: 0x000510B0 File Offset: 0x0004F2B0
	public static Player GetPlayerByNeedle(string needle, bool caseSensitive = true)
	{
		Player player = PlayerRegistry.GetPlayerByUsername(needle, caseSensitive);
		int number;
		if (!player && int.TryParse(needle, out number))
		{
			player = PlayerRegistry.GetPlayerByNumber(number);
		}
		if (!player && SteamIdUtils.IsValidSteamId64(needle))
		{
			player = PlayerRegistry.GetPlayerBySteamId(needle);
		}
		return player;
	}

	// Token: 0x06001E5A RID: 7770 RVA: 0x000510F8 File Offset: 0x0004F2F8
	public static Player GetPlayerBySteamId(string steamId)
	{
		foreach (Player player in PlayerRegistry.nonReplayPlayers)
		{
			if (player.SteamId == steamId)
			{
				return player;
			}
		}
		return null;
	}

	// Token: 0x06001E5B RID: 7771 RVA: 0x00051158 File Offset: 0x0004F358
	public static Player GetReplayPlayerByClientId(ulong clientId)
	{
		foreach (Player player in PlayerRegistry.replayPlayers)
		{
			if (player.OwnerClientId == clientId + 1337UL)
			{
				return player;
			}
		}
		return null;
	}

	// Token: 0x06001E5C RID: 7772 RVA: 0x000511BC File Offset: 0x0004F3BC
	private static Player GetPlayerByNumber(int number)
	{
		foreach (Player player in PlayerRegistry.nonReplayPlayers)
		{
			if (player.Number == number)
			{
				return player;
			}
		}
		return null;
	}

	// Token: 0x06001E5D RID: 7773 RVA: 0x00051218 File Offset: 0x0004F418
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		PlayerRegistry.players.Clear();
		PlayerRegistry.nonReplayPlayers.Clear();
		PlayerRegistry.replayPlayers.Clear();
		PlayerRegistry.playerBodies.Clear();
		PlayerRegistry.sticks.Clear();
		PlayerRegistry.playerPositions.Clear();
		PlayerRegistry.LocalPlayer = null;
	}

	// Token: 0x04000B3A RID: 2874
	[AutoStaticsCleanup]
	private static readonly List<Player> players = new List<Player>();

	// Token: 0x04000B3B RID: 2875
	[AutoStaticsCleanup]
	private static readonly List<Player> nonReplayPlayers = new List<Player>();

	// Token: 0x04000B3C RID: 2876
	[AutoStaticsCleanup]
	private static readonly List<Player> replayPlayers = new List<Player>();

	// Token: 0x04000B3D RID: 2877
	[AutoStaticsCleanup]
	private static readonly List<PlayerBody> playerBodies = new List<PlayerBody>();

	// Token: 0x04000B3E RID: 2878
	[AutoStaticsCleanup]
	private static readonly List<Stick> sticks = new List<Stick>();

	// Token: 0x04000B3F RID: 2879
	[AutoStaticsCleanup]
	private static readonly List<PlayerPosition> playerPositions = new List<PlayerPosition>();

	// Token: 0x04000B41 RID: 2881
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(PlayerRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "PlayerRegistry");
}
