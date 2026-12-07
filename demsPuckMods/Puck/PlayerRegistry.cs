using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class PlayerRegistry
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Player> players = new List<Player>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Player> nonReplayPlayers = new List<Player>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Player> replayPlayers = new List<Player>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<PlayerBody> playerBodies = new List<PlayerBody>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Stick> sticks = new List<Stick>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<PlayerPosition> playerPositions = new List<PlayerPosition>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		players.Clear();
		nonReplayPlayers.Clear();
		replayPlayers.Clear();
		playerBodies.Clear();
		sticks.Clear();
		playerPositions.Clear();
		LocalPlayer = null;
	}, "PlayerRegistry");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static Player LocalPlayer { get; private set; }

	public static void Add(Player player)
	{
		players.Add(player);
		if (player.IsReplay)
		{
			replayPlayers.Add(player);
		}
		else
		{
			nonReplayPlayers.Add(player);
		}
		if (player.IsLocalPlayer)
		{
			LocalPlayer = player;
		}
	}

	public static void Remove(Player player)
	{
		players.Remove(player);
		nonReplayPlayers.Remove(player);
		replayPlayers.Remove(player);
		if (LocalPlayer == player)
		{
			LocalPlayer = null;
		}
	}

	public static void AddPlayerBody(PlayerBody playerBody)
	{
		playerBodies.Add(playerBody);
	}

	public static void RemovePlayerBody(PlayerBody playerBody)
	{
		playerBodies.Remove(playerBody);
	}

	public static void AddStick(Stick stick)
	{
		sticks.Add(stick);
	}

	public static void RemoveStick(Stick stick)
	{
		sticks.Remove(stick);
	}

	public static void AddPosition(PlayerPosition playerPosition)
	{
		playerPositions.Add(playerPosition);
	}

	public static void RemovePosition(PlayerPosition playerPosition)
	{
		playerPositions.Remove(playerPosition);
	}

	public static IReadOnlyList<PlayerPosition> GetPlayerPositions()
	{
		return playerPositions;
	}

	public static PlayerPosition GetPlayerPosition(PlayerTeam team, string name)
	{
		for (int i = 0; i < playerPositions.Count; i++)
		{
			if (playerPositions[i].Team == team && playerPositions[i].Name == name)
			{
				return playerPositions[i];
			}
		}
		return null;
	}

	public static IReadOnlyList<Player> GetPlayers(bool includeReplay = false)
	{
		if (!includeReplay)
		{
			return nonReplayPlayers;
		}
		return players;
	}

	public static IReadOnlyList<Player> GetReplayPlayers()
	{
		return replayPlayers;
	}

	public static IReadOnlyList<PlayerBody> GetPlayerBodies()
	{
		return playerBodies;
	}

	public static IReadOnlyList<Stick> GetSticks()
	{
		return sticks;
	}

	public static List<Player> GetPlayersByTeam(PlayerTeam team, bool includeReplay = false)
	{
		return (from player in GetPlayers(includeReplay)
			where player.Team == team
			select player).ToList();
	}

	public static List<Player> GetPlayersByTeams(PlayerTeam[] teams, bool includeReplay = false)
	{
		return (from player in GetPlayers(includeReplay)
			where Enumerable.Contains(teams, player.Team)
			select player).ToList();
	}

	public static int CountPlayersByTeam(PlayerTeam team)
	{
		int num = 0;
		foreach (Player nonReplayPlayer in nonReplayPlayers)
		{
			if (nonReplayPlayer.Team == team)
			{
				num++;
			}
		}
		return num;
	}

	public static Player GetPlayerByClientId(ulong clientId)
	{
		foreach (Player nonReplayPlayer in nonReplayPlayers)
		{
			if (nonReplayPlayer.OwnerClientId == clientId)
			{
				return nonReplayPlayer;
			}
		}
		return null;
	}

	public static Player GetPlayerByUsername(string username, bool caseSensitive = false)
	{
		StringComparison comparisonType = (caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
		foreach (Player nonReplayPlayer in nonReplayPlayers)
		{
			if (string.Equals(nonReplayPlayer.Username, username, comparisonType))
			{
				return nonReplayPlayer;
			}
		}
		return null;
	}

	public static Player GetPlayerByNeedle(string needle, bool caseSensitive = true)
	{
		Player player = GetPlayerByUsername(needle, caseSensitive);
		if (!player && int.TryParse(needle, out var result))
		{
			player = GetPlayerByNumber(result);
		}
		if (!player && SteamIdUtils.IsValidSteamId64(needle))
		{
			player = GetPlayerBySteamId(needle);
		}
		return player;
	}

	public static Player GetPlayerBySteamId(string steamId)
	{
		foreach (Player nonReplayPlayer in nonReplayPlayers)
		{
			if (nonReplayPlayer.SteamId == steamId)
			{
				return nonReplayPlayer;
			}
		}
		return null;
	}

	public static Player GetReplayPlayerByClientId(ulong clientId)
	{
		foreach (Player replayPlayer in replayPlayers)
		{
			if (replayPlayer.OwnerClientId == clientId + 1337)
			{
				return replayPlayer;
			}
		}
		return null;
	}

	private static Player GetPlayerByNumber(int number)
	{
		foreach (Player nonReplayPlayer in nonReplayPlayers)
		{
			if (nonReplayPlayer.Number == number)
			{
				return nonReplayPlayer;
			}
		}
		return null;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		players.Clear();
		nonReplayPlayers.Clear();
		replayPlayers.Clear();
		playerBodies.Clear();
		sticks.Clear();
		playerPositions.Clear();
		LocalPlayer = null;
	}
}
