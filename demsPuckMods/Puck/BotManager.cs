using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000302 RID: 770
public static class BotManager
{
	// Token: 0x17000415 RID: 1045
	// (get) Token: 0x0600198F RID: 6543 RVA: 0x000404A7 File Offset: 0x0003E6A7
	// (set) Token: 0x06001990 RID: 6544 RVA: 0x000404AE File Offset: 0x0003E6AE
	[AutoStaticsCleanup]
	public static BotManager.BotBehavior DefaultBehavior { get; private set; } = BotManager.BotBehavior.Chase;

	// Token: 0x06001991 RID: 6545 RVA: 0x000404B6 File Offset: 0x0003E6B6
	public static void Initialize()
	{
		BotManager.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(BotManager.OnServerStopped));
	}

	// Token: 0x06001992 RID: 6546 RVA: 0x000404CE File Offset: 0x0003E6CE
	public static void Dispose()
	{
		BotManager.eventListener.Dispose();
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x000404DA File Offset: 0x0003E6DA
	public static BotBrain CreateBrain(BotManager.BotBehavior behavior)
	{
		if (behavior == BotManager.BotBehavior.Rookie)
		{
			return new RookieBotBrain();
		}
		if (behavior != BotManager.BotBehavior.Destroy)
		{
			return new ChaseBotBrain();
		}
		return new DestroyBotBrain();
	}

	// Token: 0x06001994 RID: 6548 RVA: 0x000404F8 File Offset: 0x0003E6F8
	public static void Server_SetBotBehavior(BotManager.BotBehavior behavior)
	{
		BotManager.DefaultBehavior = behavior;
		using (IEnumerator<Player> enumerator = BotManager.GetBotPlayers().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				BotInputDriver botInputDriver;
				if (enumerator.Current.TryGetComponent<BotInputDriver>(out botInputDriver))
				{
					botInputDriver.SetBrain(BotManager.CreateBrain(behavior));
				}
			}
		}
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x00040558 File Offset: 0x0003E758
	public static int Server_SpawnBots(int count, PlayerTeam team = PlayerTeam.None)
	{
		List<PlayerPosition> list = (from position in PlayerRegistry.GetPlayerPositions()
		where !position.IsClaimed && (team == PlayerTeam.None || position.Team == team)
		orderby (position.Role == PlayerRole.Goalie) ? 1 : 0
		select position).ToList<PlayerPosition>();
		int spawnedCount = 0;
		using (List<PlayerPosition>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				PlayerPosition position = enumerator.Current;
				if (spawnedCount >= count)
				{
					break;
				}
				ulong num = BotManager.nextBotClientId;
				BotManager.nextBotClientId = num + 1UL;
				ulong num2 = num;
				int num3 = (int)(num2 - 100000UL + 1UL);
				EventManager.Trigger<PlayerSpawnRequested>(new PlayerSpawnRequested(num2, new PlayerGameState
				{
					Phase = PlayerPhase.TeamSelect,
					Team = PlayerTeam.None,
					Role = PlayerRole.None
				}, BotManager.CreateRandomCustomizationState(), PlayerHandedness.Right, string.Format("BOT{0}", num2), BotManager.GetRandomBotUsername(num3), num3 % 100, 0, 0, 0, false, false, false, false, false, true, delegate(Player botPlayer)
				{
					BotManager.Server_SetUpBot(botPlayer, position);
					int spawnedCount = spawnedCount;
					spawnedCount++;
				}));
			}
		}
		return spawnedCount;
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x000406A4 File Offset: 0x0003E8A4
	private static void Server_SetUpBot(Player botPlayer, PlayerPosition position)
	{
		botPlayer.gameObject.AddComponent<BotInputDriver>();
		PlayerTeam? team = new PlayerTeam?(position.Team);
		botPlayer.Server_SetGameState(null, team, null, null);
		position.Server_Claim(botPlayer);
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x000406F4 File Offset: 0x0003E8F4
	private static string GetRandomBotUsername(int botNumber)
	{
		int num = Random.Range(0, BotManager.BotNames.Length);
		for (int i = 0; i < BotManager.BotNames.Length; i++)
		{
			string text = "Bot" + BotManager.BotNames[(num + i) % BotManager.BotNames.Length];
			if (!PlayerRegistry.GetPlayerByUsername(text, false))
			{
				return text;
			}
		}
		return string.Format("Bot{0}", botNumber);
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x00040760 File Offset: 0x0003E960
	private static int GetRandomItemId(string category, PlayerRole role, float noneChance = 0f)
	{
		if (noneChance > 0f && Random.value < noneChance)
		{
			return -1;
		}
		List<Item> list = ItemManager.GetItemsByCategories(new string[]
		{
			category
		}).FindAll(delegate(Item item)
		{
			if (item.IsUnlisted)
			{
				return false;
			}
			if (role != PlayerRole.Goalie)
			{
				return item.IsAttackerItem;
			}
			return item.IsGoalieItem;
		});
		if (list.Count == 0)
		{
			return -1;
		}
		return list[Random.Range(0, list.Count)].id;
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x000407D0 File Offset: 0x0003E9D0
	private static PlayerCustomizationState CreateRandomCustomizationState()
	{
		return new PlayerCustomizationState
		{
			FlagID = BotManager.GetRandomItemId("flag", PlayerRole.Attacker, 0f),
			HeadgearIDBlueAttacker = BotManager.GetRandomItemId("headgear", PlayerRole.Attacker, 0f),
			HeadgearIDRedAttacker = BotManager.GetRandomItemId("headgear", PlayerRole.Attacker, 0f),
			HeadgearIDBlueGoalie = BotManager.GetRandomItemId("headgear", PlayerRole.Goalie, 0f),
			HeadgearIDRedGoalie = BotManager.GetRandomItemId("headgear", PlayerRole.Goalie, 0f),
			MustacheID = BotManager.GetRandomItemId("mustache", PlayerRole.Attacker, 0.5f),
			BeardID = BotManager.GetRandomItemId("beard", PlayerRole.Attacker, 0.5f),
			JerseyIDBlueAttacker = BotManager.GetRandomItemId("jersey", PlayerRole.Attacker, 0f),
			JerseyIDRedAttacker = BotManager.GetRandomItemId("jersey", PlayerRole.Attacker, 0f),
			JerseyIDBlueGoalie = BotManager.GetRandomItemId("jersey", PlayerRole.Goalie, 0f),
			JerseyIDRedGoalie = BotManager.GetRandomItemId("jersey", PlayerRole.Goalie, 0f),
			StickSkinIDBlueAttacker = BotManager.GetRandomItemId("stickSkin", PlayerRole.Attacker, 0f),
			StickSkinIDRedAttacker = BotManager.GetRandomItemId("stickSkin", PlayerRole.Attacker, 0f),
			StickSkinIDBlueGoalie = BotManager.GetRandomItemId("stickSkin", PlayerRole.Goalie, 0f),
			StickSkinIDRedGoalie = BotManager.GetRandomItemId("stickSkin", PlayerRole.Goalie, 0f),
			StickShaftTapeIDBlueAttacker = BotManager.GetRandomItemId("stickShaftTape", PlayerRole.Attacker, 0.3f),
			StickShaftTapeIDRedAttacker = BotManager.GetRandomItemId("stickShaftTape", PlayerRole.Attacker, 0.3f),
			StickShaftTapeIDBlueGoalie = BotManager.GetRandomItemId("stickShaftTape", PlayerRole.Goalie, 0.3f),
			StickShaftTapeIDRedGoalie = BotManager.GetRandomItemId("stickShaftTape", PlayerRole.Goalie, 0.3f),
			StickBladeTapeIDBlueAttacker = BotManager.GetRandomItemId("stickBladeTape", PlayerRole.Attacker, 0.3f),
			StickBladeTapeIDRedAttacker = BotManager.GetRandomItemId("stickBladeTape", PlayerRole.Attacker, 0.3f),
			StickBladeTapeIDBlueGoalie = BotManager.GetRandomItemId("stickBladeTape", PlayerRole.Goalie, 0.3f),
			StickBladeTapeIDRedGoalie = BotManager.GetRandomItemId("stickBladeTape", PlayerRole.Goalie, 0.3f)
		};
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x000409F7 File Offset: 0x0003EBF7
	private static IEnumerable<Player> GetBotPlayers()
	{
		return from player in PlayerRegistry.GetPlayers(false)
		where player.IsBot
		select player;
	}

	// Token: 0x0600199B RID: 6555 RVA: 0x00040A24 File Offset: 0x0003EC24
	public static int Server_DespawnBots()
	{
		List<Player> list = BotManager.GetBotPlayers().ToList<Player>();
		foreach (Player botPlayer in list)
		{
			BotManager.Server_DespawnBot(botPlayer);
		}
		return list.Count;
	}

	// Token: 0x0600199C RID: 6556 RVA: 0x00040A80 File Offset: 0x0003EC80
	public static void Server_DespawnBot(Player botPlayer)
	{
		ulong ownerClientId = botPlayer.OwnerClientId;
		if (botPlayer.PlayerPosition != null)
		{
			botPlayer.PlayerPosition.Server_Unclaim();
		}
		if (botPlayer.IsCharacterSpawned)
		{
			botPlayer.Server_DespawnCharacter();
		}
		botPlayer.NetworkObject.Despawn(true);
		if (NetworkManager.Singleton.ConnectedClients.ContainsKey(ownerClientId))
		{
			NetworkManager.Singleton.DisconnectClient(ownerClientId);
		}
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x00040AE4 File Offset: 0x0003ECE4
	private static void OnServerStopped(ServerStopped message)
	{
		BotManager.DefaultBehavior = BotManager.BotBehavior.Chase;
		BotManager.nextBotClientId = 100000UL;
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x00040AF7 File Offset: 0x0003ECF7
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		BotManager.nextBotClientId = 100000UL;
		BotManager.DefaultBehavior = BotManager.BotBehavior.Chase;
	}

	// Token: 0x040009C6 RID: 2502
	private const BotManager.BotBehavior INITIAL_BOT_BEHAVIOR = BotManager.BotBehavior.Chase;

	// Token: 0x040009C7 RID: 2503
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x040009C9 RID: 2505
	private const ulong BOT_CLIENT_ID_BASE = 100000UL;

	// Token: 0x040009CA RID: 2506
	[AutoStaticsCleanup]
	private static ulong nextBotClientId = 100000UL;

	// Token: 0x040009CB RID: 2507
	private static readonly string[] BotNames = new string[]
	{
		"Sauce",
		"Dangles",
		"Wheels",
		"Mitts",
		"Biscuit",
		"Tendy",
		"Pylon",
		"Duster",
		"Grinder",
		"Sniper",
		"Celly",
		"Flow",
		"Chirp",
		"Hoser",
		"Clapper",
		"Stretch",
		"Bardown",
		"Chiclets",
		"Lettuce",
		"Twig",
		"Bucket",
		"Snipes",
		"Apple",
		"Ferda",
		"Wheelhouse",
		"Breakaway",
		"Deke",
		"Saucer",
		"Slapshot",
		"Crease",
		"Chel",
		"Gongshow",
		"Beauty"
	};

	// Token: 0x040009CC RID: 2508
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(BotManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "BotManager");

	// Token: 0x02000303 RID: 771
	public enum BotBehavior
	{
		// Token: 0x040009CE RID: 2510
		Chase,
		// Token: 0x040009CF RID: 2511
		Rookie,
		// Token: 0x040009D0 RID: 2512
		Destroy
	}
}
