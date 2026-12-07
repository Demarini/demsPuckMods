using System.Collections.Generic;
using System.Linq;

public class CompetitiveGameMode<TConfig> : StandardGameMode<TConfig> where TConfig : CompetitiveGameModeConfig, new()
{
	private Dictionary<PlayerTeam, string[]> teamAssignments = new Dictionary<PlayerTeam, string[]>();

	private LineupAbandonment abandonment;

	private bool isLineupFinished;

	protected override bool AllowVoteKick => false;

	protected override bool CanCreateMatch
	{
		get
		{
			if (base.CanCreateMatch)
			{
				return !isLineupFinished;
			}
			return false;
		}
	}

	private MatchLineup matchmakingLineup => GlobalStateManager.ServerState.ServerData?.MatchmakingLineup;

	public CompetitiveGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null)
		: base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	public override bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager)
	{
		if (!base.Initialize(level, serverManager, gameManager, chatManager, replayManager, voteManager, audioManager))
		{
			return false;
		}
		abandonment = new LineupAbandonment(chatManager);
		abandonment.PlayerAbandoned += IssueCooldown;
		abandonment.TeamAbandoned += ForfeitGame;
		return true;
	}

	public override bool Dispose()
	{
		if (!base.Dispose())
		{
			return false;
		}
		abandonment.Clear();
		abandonment = null;
		isLineupFinished = false;
		return true;
	}

	private PlayerTeam GetAssignedPlayerTeam(Player player)
	{
		foreach (PlayerTeam key in teamAssignments.Keys)
		{
			if (teamAssignments[key].Contains(player.SteamId))
			{
				return key;
			}
		}
		return PlayerTeam.None;
	}

	private void ApplyLineup()
	{
		if (matchmakingLineup != null)
		{
			teamAssignments = matchmakingLineup.TeamAssignments;
			ServerManager.WhitelistManager.AddWhitelistedSteamIds(matchmakingLineup.SteamIds);
		}
	}

	private void IssueCooldown(string steamId)
	{
		IssueMatchCooldown(steamId);
		PlayerIdentity playerIdentity = matchmakingLineup?.GetPlayerBySteamId(steamId);
		PlayerTeam? playerTeam = matchmakingLineup?.GetTeamBySteamId(steamId);
		if (playerIdentity != null && playerTeam.HasValue)
		{
			ChatManager.Server_BroadcastChatMessage(PlayerUtils.WrapInTeamColor(playerIdentity.username, playerTeam.Value) + " has been issued a matchmaking cooldown", "#b8b8b8");
		}
	}

	private void FinishLineup()
	{
		abandonment.Clear();
		if (matchmakingLineup != null)
		{
			isLineupFinished = true;
			EventManager.Trigger<ServerTerminationRequested>();
		}
	}

	private bool CancelMatchForNoShows()
	{
		string[] steamIds = matchmakingLineup.SteamIds;
		string[] array = steamIds.Where((string steamId2) => !PlayerRegistry.GetPlayerBySteamId(steamId2)).ToArray();
		if (array.Length == 0)
		{
			return false;
		}
		ChatManager.Server_BroadcastChatMessage("Cancelling match due to players failing to join in time", "#b8b8b8");
		if (array.Length < steamIds.Length)
		{
			string[] array2 = array;
			foreach (string steamId in array2)
			{
				IssueCooldown(steamId);
			}
		}
		CancelMatch();
		GameManager.Server_StopTicking();
		return true;
	}

	protected override void HandleConfigLoaded()
	{
		base.HandleConfigLoaded();
		teamAssignments = base.Config.teamAssignments;
	}

	protected override void HandleMatchCreated()
	{
		base.HandleMatchCreated();
		ApplyLineup();
	}

	protected override void HandleMatchEnded(GameResult gameResult)
	{
		base.HandleMatchEnded(gameResult);
		abandonment.Clear();
		if (matchmakingLineup != null)
		{
			isLineupFinished = true;
		}
	}

	protected override void HandleMatchCancelled()
	{
		base.HandleMatchCancelled();
		FinishLineup();
	}

	protected override void HandleWarmupTimedOut()
	{
		if (base.MatchPhase == MatchPhase.Created && matchmakingLineup != null)
		{
			if (CancelMatchForNoShows())
			{
				return;
			}
			abandonment.Begin(matchmakingLineup);
		}
		base.HandleWarmupTimedOut();
	}

	protected override void HandlePostGameTimedOut()
	{
		if (matchmakingLineup == null)
		{
			base.HandlePostGameTimedOut();
			return;
		}
		FinishLineup();
		GameManager.Server_StopTicking();
	}

	protected override void HandlePlayerJoined(Player player)
	{
		base.HandlePlayerJoined(player);
		abandonment.HandlePlayerJoined(player);
		PlayerTeam assignedPlayerTeam = GetAssignedPlayerTeam(player);
		switch (assignedPlayerTeam)
		{
		case PlayerTeam.Blue:
		case PlayerTeam.Red:
		{
			PlayerTeam? team = assignedPlayerTeam;
			player.Server_SetGameState(null, team);
			if (CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				player.Server_SetGameState(PlayerPhase.PositionSelect);
			}
			break;
		}
		case PlayerTeam.None:
		case PlayerTeam.Spectator:
		{
			PlayerTeam? team = PlayerTeam.Spectator;
			player.Server_SetGameState(null, team);
			if (CanPlayerEnterPhase(player, PlayerPhase.Spectate))
			{
				player.Server_SetGameState(PlayerPhase.Spectate);
			}
			break;
		}
		}
	}

	protected override void HandlePlayerLeft(Player player)
	{
		base.HandlePlayerLeft(player);
		abandonment.HandlePlayerLeft(player);
	}

	protected override void HandleServerDataChanged(ServerData oldServerData, ServerData newServerData)
	{
		base.HandleServerDataChanged(oldServerData, newServerData);
		if (oldServerData?.MatchmakingLineup == null && newServerData?.MatchmakingLineup != null)
		{
			ApplyLineup();
		}
	}
}
