using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class BotManager
{
	public enum BotBehavior
	{
		Chase,
		Rookie,
		Destroy
	}

	private const BotBehavior INITIAL_BOT_BEHAVIOR = BotBehavior.Chase;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	private const ulong BOT_CLIENT_ID_BASE = 100000uL;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ulong nextBotClientId = 100000uL;

	private static readonly string[] BotNames = new string[33]
	{
		"Sauce", "Dangles", "Wheels", "Mitts", "Biscuit", "Tendy", "Pylon", "Duster", "Grinder", "Sniper",
		"Celly", "Flow", "Chirp", "Hoser", "Clapper", "Stretch", "Bardown", "Chiclets", "Lettuce", "Twig",
		"Bucket", "Snipes", "Apple", "Ferda", "Wheelhouse", "Breakaway", "Deke", "Saucer", "Slapshot", "Crease",
		"Chel", "Gongshow", "Beauty"
	};

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		nextBotClientId = 100000uL;
		DefaultBehavior = BotBehavior.Chase;
	}, "BotManager");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static BotBehavior DefaultBehavior { get; private set; } = BotBehavior.Chase;

	public static void Initialize()
	{
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	public static BotBrain CreateBrain(BotBehavior behavior)
	{
		return behavior switch
		{
			BotBehavior.Rookie => new RookieBotBrain(), 
			BotBehavior.Destroy => new DestroyBotBrain(), 
			_ => new ChaseBotBrain(), 
		};
	}

	public static void Server_SetBotBehavior(BotBehavior behavior)
	{
		DefaultBehavior = behavior;
		foreach (Player botPlayer in GetBotPlayers())
		{
			if (botPlayer.TryGetComponent<BotInputDriver>(out var component))
			{
				component.SetBrain(CreateBrain(behavior));
			}
		}
	}

	public static int Server_SpawnBots(int count, PlayerTeam team = PlayerTeam.None)
	{
		List<PlayerPosition> list = (from playerPosition in PlayerRegistry.GetPlayerPositions()
			where !playerPosition.IsClaimed && (team == PlayerTeam.None || playerPosition.Team == team)
			orderby (playerPosition.Role == PlayerRole.Goalie) ? 1 : 0
			select playerPosition).ToList();
		int spawnedCount = 0;
		foreach (PlayerPosition position in list)
		{
			if (spawnedCount >= count)
			{
				break;
			}
			ulong num = nextBotClientId++;
			int num2 = (int)(num - 100000 + 1);
			EventManager.Trigger(new PlayerSpawnRequested(num, new PlayerGameState
			{
				Phase = PlayerPhase.TeamSelect,
				Team = PlayerTeam.None,
				Role = PlayerRole.None
			}, CreateRandomCustomizationState(), PlayerHandedness.Right, $"BOT{num}", GetRandomBotUsername(num2), num2 % 100, 0, 0, 0, IsSupporterLevelHidden: false, IsAdminLevelHidden: false, IsMuted: false, IsServerAdmin: false, IsReplay: false, IsBot: true, delegate(Player botPlayer)
			{
				Server_SetUpBot(botPlayer, position);
				int num3 = spawnedCount;
				spawnedCount = num3 + 1;
			}));
		}
		return spawnedCount;
	}

	private static void Server_SetUpBot(Player botPlayer, PlayerPosition position)
	{
		botPlayer.gameObject.AddComponent<BotInputDriver>();
		PlayerTeam? team = position.Team;
		botPlayer.Server_SetGameState(null, team);
		position.Server_Claim(botPlayer);
	}

	private static string GetRandomBotUsername(int botNumber)
	{
		int num = UnityEngine.Random.Range(0, BotNames.Length);
		for (int i = 0; i < BotNames.Length; i++)
		{
			string text = "Bot" + BotNames[(num + i) % BotNames.Length];
			if (!PlayerRegistry.GetPlayerByUsername(text))
			{
				return text;
			}
		}
		return $"Bot{botNumber}";
	}

	private static int GetRandomItemId(string category, PlayerRole role, float noneChance = 0f)
	{
		if (noneChance > 0f && UnityEngine.Random.value < noneChance)
		{
			return -1;
		}
		List<Item> list = ItemManager.GetItemsByCategories(new string[1] { category }).FindAll((Item item) => !item.IsUnlisted && ((role != PlayerRole.Goalie) ? item.IsAttackerItem : item.IsGoalieItem));
		if (list.Count == 0)
		{
			return -1;
		}
		return list[UnityEngine.Random.Range(0, list.Count)].id;
	}

	private static PlayerCustomizationState CreateRandomCustomizationState()
	{
		return new PlayerCustomizationState
		{
			FlagID = GetRandomItemId("flag", PlayerRole.Attacker),
			HeadgearIDBlueAttacker = GetRandomItemId("headgear", PlayerRole.Attacker),
			HeadgearIDRedAttacker = GetRandomItemId("headgear", PlayerRole.Attacker),
			HeadgearIDBlueGoalie = GetRandomItemId("headgear", PlayerRole.Goalie),
			HeadgearIDRedGoalie = GetRandomItemId("headgear", PlayerRole.Goalie),
			MustacheID = GetRandomItemId("mustache", PlayerRole.Attacker, 0.5f),
			BeardID = GetRandomItemId("beard", PlayerRole.Attacker, 0.5f),
			JerseyIDBlueAttacker = GetRandomItemId("jersey", PlayerRole.Attacker),
			JerseyIDRedAttacker = GetRandomItemId("jersey", PlayerRole.Attacker),
			JerseyIDBlueGoalie = GetRandomItemId("jersey", PlayerRole.Goalie),
			JerseyIDRedGoalie = GetRandomItemId("jersey", PlayerRole.Goalie),
			StickSkinIDBlueAttacker = GetRandomItemId("stickSkin", PlayerRole.Attacker),
			StickSkinIDRedAttacker = GetRandomItemId("stickSkin", PlayerRole.Attacker),
			StickSkinIDBlueGoalie = GetRandomItemId("stickSkin", PlayerRole.Goalie),
			StickSkinIDRedGoalie = GetRandomItemId("stickSkin", PlayerRole.Goalie),
			StickShaftTapeIDBlueAttacker = GetRandomItemId("stickShaftTape", PlayerRole.Attacker, 0.3f),
			StickShaftTapeIDRedAttacker = GetRandomItemId("stickShaftTape", PlayerRole.Attacker, 0.3f),
			StickShaftTapeIDBlueGoalie = GetRandomItemId("stickShaftTape", PlayerRole.Goalie, 0.3f),
			StickShaftTapeIDRedGoalie = GetRandomItemId("stickShaftTape", PlayerRole.Goalie, 0.3f),
			StickBladeTapeIDBlueAttacker = GetRandomItemId("stickBladeTape", PlayerRole.Attacker, 0.3f),
			StickBladeTapeIDRedAttacker = GetRandomItemId("stickBladeTape", PlayerRole.Attacker, 0.3f),
			StickBladeTapeIDBlueGoalie = GetRandomItemId("stickBladeTape", PlayerRole.Goalie, 0.3f),
			StickBladeTapeIDRedGoalie = GetRandomItemId("stickBladeTape", PlayerRole.Goalie, 0.3f)
		};
	}

	private static IEnumerable<Player> GetBotPlayers()
	{
		return from player in PlayerRegistry.GetPlayers()
			where player.IsBot
			select player;
	}

	public static int Server_DespawnBots()
	{
		List<Player> list = GetBotPlayers().ToList();
		foreach (Player item in list)
		{
			Server_DespawnBot(item);
		}
		return list.Count;
	}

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
		botPlayer.NetworkObject.Despawn();
		if (NetworkManager.Singleton.ConnectedClients.ContainsKey(ownerClientId))
		{
			NetworkManager.Singleton.DisconnectClient(ownerClientId);
		}
	}

	private static void OnServerStopped(ServerStopped message)
	{
		DefaultBehavior = BotBehavior.Chase;
		nextBotClientId = 100000uL;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		nextBotClientId = 100000uL;
		DefaultBehavior = BotBehavior.Chase;
	}
}
