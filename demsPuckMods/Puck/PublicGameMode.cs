using System;

public class PublicGameMode<TConfig> : StandardGameMode<TConfig> where TConfig : PublicGameModeConfig, new()
{
	public PublicGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null)
		: base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	protected override void HandleWarmupTimedOut()
	{
		if (CanLeaveWarmup && (PlayerRegistry.CountPlayersByTeam(PlayerTeam.Blue) == 0 || PlayerRegistry.CountPlayersByTeam(PlayerTeam.Red) == 0))
		{
			GameManager.Server_SetGameState(GamePhase.Warmup, base.Config.phaseDurationMap[GamePhase.Warmup]);
			ChatManager.Server_BroadcastChatMessage("Not enough players to start the game. Extending warmup...", "#ffe97f");
		}
		else
		{
			base.HandleWarmupTimedOut();
		}
	}

	protected override void HandlePlayerJoined(Player player)
	{
		base.HandlePlayerJoined(player);
		if (AllowTeamAndPositionChanges && CanPlayerEnterPhase(player, PlayerPhase.TeamSelect))
		{
			player.Server_SetGameState(PlayerPhase.TeamSelect);
		}
	}

	protected override void HandlePlayerTeamSelectRequested(Player player)
	{
		base.HandlePlayerTeamSelectRequested(player);
		if (AllowTeamAndPositionChanges && CanPlayerEnterPhase(player, PlayerPhase.TeamSelect))
		{
			player.Server_SetGameState(PlayerPhase.TeamSelect, PlayerTeam.None);
		}
	}

	protected override void HandlePlayerTeamChangeRequested(Player player, PlayerTeam team)
	{
		base.HandlePlayerTeamChangeRequested(player, team);
		if (!AllowTeamAndPositionChanges)
		{
			return;
		}
		switch (team)
		{
		case PlayerTeam.Blue:
		case PlayerTeam.Red:
		{
			PlayerTeam? team2 = team;
			player.Server_SetGameState(null, team2);
			if (CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				player.Server_SetGameState(PlayerPhase.PositionSelect);
			}
			break;
		}
		case PlayerTeam.Spectator:
		{
			PlayerTeam? team2 = team;
			player.Server_SetGameState(null, team2);
			if (CanPlayerEnterPhase(player, PlayerPhase.Spectate))
			{
				player.Server_SetGameState(PlayerPhase.Spectate);
			}
			break;
		}
		}
	}

	private void CastOrStartMatchVote(Player player, string name, string title, string description, string question, Action enact)
	{
		CastOrStartVote(player, new VoteProposal(name, title, description, question, new PlayerTeam[2]
		{
			PlayerTeam.Blue,
			PlayerTeam.Red
		}, enact));
	}

	protected override void RegisterChatCommands()
	{
		base.RegisterChatCommands();
		if (CanLeaveWarmup)
		{
			base.ChatCommands.Add(new ChatCommand(new string[2] { "/vs", "/votestart" }, "", "Start a vote to start the game", RunVoteStartCommand));
			base.ChatCommands.Add(new ChatCommand(new string[2] { "/vw", "/votewarmup" }, "", "Start a vote to return to warmup", RunVoteWarmupCommand));
		}
	}

	private void RunVoteStartCommand(Player player, string[] args)
	{
		CastOrStartMatchVote(player, "start", "Start", "use /vs or /votestart", "Start the game?", delegate
		{
			StartGame(GamePhase.PreGame);
		});
	}

	private void RunVoteWarmupCommand(Player player, string[] args)
	{
		CastOrStartMatchVote(player, "warmup", "Warmup", "use /vw or /votewarmup", "Return to warmup?", delegate
		{
			StartGame();
		});
	}
}
