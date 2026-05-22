using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020000ED RID: 237
public class PlayerManager : MonoBehaviourSingleton<PlayerManager>
{
	// Token: 0x06000708 RID: 1800 RVA: 0x00023120 File Offset: 0x00021320
	public void AddPlayer(Player player)
	{
		this.players.Add(player);
		EventManager.TriggerEvent("Event_Everyone_OnPlayerAdded", new Dictionary<string, object>
		{
			{
				"player",
				player
			}
		});
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x00023149 File Offset: 0x00021349
	public void RemovePlayer(Player player)
	{
		this.players.Remove(player);
		EventManager.TriggerEvent("Event_Everyone_OnPlayerRemoved", new Dictionary<string, object>
		{
			{
				"player",
				player
			}
		});
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x00023174 File Offset: 0x00021374
	public List<Player> GetPlayers(bool includeReplay = false)
	{
		this.players.RemoveAll((Player player) => !player || !player.NetworkObject.IsSpawned);
		if (includeReplay)
		{
			return this.players;
		}
		return (from player in this.players
		where !player.IsReplay.Value
		select player).ToList<Player>();
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x000231E8 File Offset: 0x000213E8
	public List<Player> GetPlayersByPhase(PlayerPhase phase, bool includeReplay = false)
	{
		return (from player in this.GetPlayers(includeReplay)
		where player.Phase == phase
		select player).ToList<Player>();
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x00023220 File Offset: 0x00021420
	public List<Player> GetPlayersByPhases(PlayerPhase[] phases, bool includeReplay = false)
	{
		return (from player in this.GetPlayers(includeReplay)
		where phases.Contains(player.Phase)
		select player).ToList<Player>();
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x00023258 File Offset: 0x00021458
	public List<Player> GetPlayersByTeam(PlayerTeam team, bool includeReplay = false)
	{
		return (from player in this.GetPlayers(includeReplay)
		where player.Team == team
		select player).ToList<Player>();
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x00023290 File Offset: 0x00021490
	public List<Player> GetPlayersByTeams(PlayerTeam[] team, bool includeReplay = false)
	{
		return (from player in this.GetPlayers(includeReplay)
		where team.Contains(player.Team)
		select player).ToList<Player>();
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x000232C8 File Offset: 0x000214C8
	public Player GetPlayerByClientId(ulong clientId)
	{
		return this.GetPlayers(false).Find((Player player) => player.OwnerClientId == clientId);
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x000232FC File Offset: 0x000214FC
	public Player GetPlayerByUsername(FixedString32Bytes username, bool caseSensitive = false)
	{
		return this.GetPlayers(false).Find((Player player) => (caseSensitive ? player.Username.Value.ToString() : player.Username.Value.ToString().ToLower()) == (caseSensitive ? username.ToString() : username.ToString().ToLower()));
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x00023338 File Offset: 0x00021538
	public Player GetPlayerByNumber(int number)
	{
		return this.GetPlayers(false).Find((Player player) => player.Number.Value == number);
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x0002336C File Offset: 0x0002156C
	public Player GetPlayerByNeedle(string needle, bool caseSensitive = true)
	{
		Player player = this.GetPlayerByUsername(needle, caseSensitive);
		int number;
		if (!player && int.TryParse(needle, out number))
		{
			player = this.GetPlayerByNumber(number);
		}
		return player;
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x000233A4 File Offset: 0x000215A4
	public Player GetPlayerBySteamId(FixedString32Bytes steamId)
	{
		return this.GetPlayers(false).Find(delegate(Player player)
		{
			FixedString32Bytes value = player.SteamId.Value;
			return value == steamId;
		});
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x000233D6 File Offset: 0x000215D6
	public List<Player> GetReplayPlayers()
	{
		return (from player in this.GetPlayers(true)
		where player.IsReplay.Value
		select player).ToList<Player>();
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x00023408 File Offset: 0x00021608
	public Player GetReplayPlayerByClientId(ulong clientId)
	{
		return this.GetReplayPlayers().Find((Player player) => player.OwnerClientId == clientId + 1337UL);
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x00023439 File Offset: 0x00021639
	public Player GetLocalPlayer()
	{
		return this.GetPlayers(false).Find((Player player) => player.IsLocalPlayer);
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x00023466 File Offset: 0x00021666
	public List<Player> GetSpawnedPlayers(bool includeReplay = false)
	{
		return this.GetPlayers(includeReplay).FindAll((Player player) => player.IsCharacterSpawned);
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x00023494 File Offset: 0x00021694
	public List<Player> GetSpawnedPlayersByTeam(PlayerTeam team, bool includeReplay = false)
	{
		return (from player in this.GetSpawnedPlayers(includeReplay)
		where player.Team == team
		select player).ToList<Player>();
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x000234CC File Offset: 0x000216CC
	public void Server_SpawnPlayer(ulong clientId, PlayerGameState gameState, PlayerCustomizationState customizationState, PlayerHandedness handedness, string steamID, string username, int number, int patreonLevel, int adminLevel, bool isMuted = false, bool isReplay = false)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player player = Object.Instantiate<Player>(this.playerPrefab);
		Player player2 = player;
		FixedString32Bytes steamID2 = steamID;
		FixedString32Bytes username2 = username;
		player2.InitializeNetworkVariables(gameState, customizationState, handedness, steamID2, username2, number, patreonLevel, adminLevel, 0, 0, 0UL, default(NetworkObjectReference), isMuted, isReplay);
		if (isReplay)
		{
			player.NetworkObject.SpawnWithOwnership(1337UL + clientId, false);
			PlayerManager.Logger.Info(string.Format("Spawned replay player ({0})", clientId));
			return;
		}
		player.NetworkObject.SpawnAsPlayerObject(clientId, false);
		PlayerManager.Logger.Info(string.Format("Spawned player ({0})", clientId));
	}

	// Token: 0x04000448 RID: 1096
	private static readonly global::Logger Logger = new global::Logger("PlayerManager");

	// Token: 0x04000449 RID: 1097
	[Header("Prefabs")]
	[SerializeField]
	private Player playerPrefab;

	// Token: 0x0400044A RID: 1098
	private List<Player> players = new List<Player>();
}
