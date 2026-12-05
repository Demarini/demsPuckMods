using System;

// Token: 0x0200022D RID: 557
public class PublicGameMode<TConfig> : StandardGameMode<!0> where TConfig : PublicGameModeConfig, new()
{
	// Token: 0x0600114C RID: 4428 RVA: 0x00027ADB File Offset: 0x00025CDB
	public PublicGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null) : base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x00027AE8 File Offset: 0x00025CE8
	protected override void HandleWarmupTimedOut()
	{
		if (this.CanLeaveWarmup && (PlayerRegistry.CountPlayersByTeam(PlayerTeam.Blue) == 0 || PlayerRegistry.CountPlayersByTeam(PlayerTeam.Red) == 0))
		{
			this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.Warmup), new int?(base.Config.phaseDurationMap[GamePhase.Warmup]), null, null, null, null);
			this.ChatManager.Server_BroadcastChatMessage("Not enough players to start the game. Extending warmup...", "#ffe97f");
			return;
		}
		base.HandleWarmupTimedOut();
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x00027B7C File Offset: 0x00025D7C
	protected override void HandlePlayerJoined(Player player)
	{
		base.HandlePlayerJoined(player);
		if (this.AllowTeamAndPositionChanges && base.CanPlayerEnterPhase(player, PlayerPhase.TeamSelect))
		{
			player.Server_SetGameState(new PlayerPhase?(PlayerPhase.TeamSelect), null, null, null);
		}
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x00027BCC File Offset: 0x00025DCC
	protected override void HandlePlayerTeamSelectRequested(Player player)
	{
		base.HandlePlayerTeamSelectRequested(player);
		if (!this.AllowTeamAndPositionChanges)
		{
			return;
		}
		if (base.CanPlayerEnterPhase(player, PlayerPhase.TeamSelect))
		{
			player.Server_SetGameState(new PlayerPhase?(PlayerPhase.TeamSelect), new PlayerTeam?(PlayerTeam.None), null, null);
		}
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x00027C18 File Offset: 0x00025E18
	protected override void HandlePlayerTeamChangeRequested(Player player, PlayerTeam team)
	{
		base.HandlePlayerTeamChangeRequested(player, team);
		if (!this.AllowTeamAndPositionChanges)
		{
			return;
		}
		if (team - PlayerTeam.Blue > 1)
		{
			if (team != PlayerTeam.Spectator)
			{
				return;
			}
			PlayerTeam? team2 = new PlayerTeam?(team);
			player.Server_SetGameState(null, team2, null, null);
			if (base.CanPlayerEnterPhase(player, PlayerPhase.Spectate))
			{
				PlayerPhase? phase = new PlayerPhase?(PlayerPhase.Spectate);
				team2 = null;
				player.Server_SetGameState(phase, team2, null, null);
			}
		}
		else
		{
			PlayerTeam? team2 = new PlayerTeam?(team);
			player.Server_SetGameState(null, team2, null, null);
			if (base.CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				PlayerPhase? phase2 = new PlayerPhase?(PlayerPhase.PositionSelect);
				team2 = null;
				player.Server_SetGameState(phase2, team2, null, null);
				return;
			}
		}
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x00027CFC File Offset: 0x00025EFC
	private void CastOrStartMatchVote(Player player, string name, string title, string description, string question, Action enact)
	{
		base.CastOrStartVote(player, new VoteProposal(name, title, description, question, new PlayerTeam[]
		{
			PlayerTeam.Blue,
			PlayerTeam.Red
		}, enact, ""));
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x00027D30 File Offset: 0x00025F30
	protected override void RegisterChatCommands()
	{
		base.RegisterChatCommands();
		if (!this.CanLeaveWarmup)
		{
			return;
		}
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/vs",
			"/votestart"
		}, "", "Start a vote to start the game", new Action<Player, string[]>(this.RunVoteStartCommand), PlayerPermission.Everyone, 0));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/vw",
			"/votewarmup"
		}, "", "Start a vote to return to warmup", new Action<Player, string[]>(this.RunVoteWarmupCommand), PlayerPermission.Everyone, 0));
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x00027DC8 File Offset: 0x00025FC8
	private void RunVoteStartCommand(Player player, string[] args)
	{
		this.CastOrStartMatchVote(player, "start", "Start", "use /vs or /votestart", "Start the game?", delegate
		{
			this.StartGame(GamePhase.PreGame);
		});
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x00027DF1 File Offset: 0x00025FF1
	private void RunVoteWarmupCommand(Player player, string[] args)
	{
		this.CastOrStartMatchVote(player, "warmup", "Warmup", "use /vw or /votewarmup", "Return to warmup?", delegate
		{
			this.StartGame(GamePhase.Warmup);
		});
	}
}
