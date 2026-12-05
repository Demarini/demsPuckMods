using System;
using System.Linq;

// Token: 0x02000234 RID: 564
public class TutorialGameMode<TConfig> : PracticeGameMode<!0>, ITutorialHost where TConfig : TutorialGameModeConfig, new()
{
	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x060011E1 RID: 4577 RVA: 0x000154BD File Offset: 0x000136BD
	protected override bool HasWarmupPucks
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x060011E2 RID: 4578 RVA: 0x000154BD File Offset: 0x000136BD
	protected override PlayerPropAllowance PlayerPropAllowance
	{
		get
		{
			return PlayerPropAllowance.Never;
		}
	}

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x060011E3 RID: 4579 RVA: 0x000154BD File Offset: 0x000136BD
	protected override bool AllowTeamAndPositionChanges
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x060011E4 RID: 4580 RVA: 0x000154BD File Offset: 0x000136BD
	protected override bool CanLeaveWarmup
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x060011E5 RID: 4581 RVA: 0x000154BD File Offset: 0x000136BD
	protected override bool AnnouncePlayers
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x060011E6 RID: 4582 RVA: 0x0002A3B6 File Offset: 0x000285B6
	public float LessonCompleteDelay
	{
		get
		{
			return base.Config.lessonCompleteDelay;
		}
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x0002A3C8 File Offset: 0x000285C8
	public TutorialGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null) : base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x0002A3D8 File Offset: 0x000285D8
	public override bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager)
	{
		if (!base.Initialize(level, serverManager, gameManager, chatManager, replayManager, voteManager, audioManager))
		{
			return false;
		}
		this.coach = new TutorialCoach(this);
		foreach (Player player in PlayerRegistry.GetPlayers(false))
		{
			this.StartTutorial(player);
		}
		return true;
	}

	// Token: 0x060011E9 RID: 4585 RVA: 0x0002A448 File Offset: 0x00028648
	public override bool Dispose()
	{
		if (!base.Dispose())
		{
			return false;
		}
		this.coach.Dispose();
		this.coach = null;
		return true;
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x0002A467 File Offset: 0x00028667
	protected override void HandlePlayerJoined(Player player)
	{
		base.HandlePlayerJoined(player);
		this.StartTutorial(player);
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x0002A477 File Offset: 0x00028677
	protected override void HandlePlayerLeft(Player player)
	{
		base.HandlePlayerLeft(player);
		this.coach.StopRun(player);
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x0002A48C File Offset: 0x0002868C
	protected override void HandlePlayerUIScreenReceived(Player player, UIScreen screen)
	{
		base.HandlePlayerUIScreenReceived(player, screen);
		this.coach.HandleUIScreenReceived(player, screen);
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x0002A4A3 File Offset: 0x000286A3
	protected override void HandlePuckTouched(Puck puck, Player player, bool isStick)
	{
		base.HandlePuckTouched(puck, player, isStick);
		this.coach.HandlePuckTouched(puck, player);
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x0002A4BB File Offset: 0x000286BB
	protected override void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
		base.HandlePuckEnterGoal(team, puck);
		this.coach.HandlePuckEnterGoal(team, puck);
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x0002A4D2 File Offset: 0x000286D2
	protected override void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
		base.HandlePuckShooterFired(puckShooter, puck);
		this.coach.HandlePuckShooterFired(puckShooter, puck);
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x0002A4E9 File Offset: 0x000286E9
	protected override void HandlePlayerTutorialContinueReceived(Player player, int lessonIndex, int objectiveIndex)
	{
		base.HandlePlayerTutorialContinueReceived(player, lessonIndex, objectiveIndex);
		this.coach.HandleContinueReceived(player, lessonIndex, objectiveIndex);
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x0002A502 File Offset: 0x00028702
	protected override bool CanRespawnPuck(Player player)
	{
		return base.CanRespawnPuck(player) && this.coach.CanRespawnPuck(player);
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x0002A51B File Offset: 0x0002871B
	protected override void HandlePuckRespawned(Player player)
	{
		base.HandlePuckRespawned(player);
		this.coach.HandlePuckRespawned(player);
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x0002A530 File Offset: 0x00028730
	protected override void HandlePlayerTutorialLessonSkipRequested(Player player)
	{
		base.HandlePlayerTutorialLessonSkipRequested(player);
		this.coach.SkipLesson(player);
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x0002A545 File Offset: 0x00028745
	private void StartTutorial(Player player)
	{
		if (player.IsBot || !this.SeatPlayer(player, PlayerRole.Attacker))
		{
			return;
		}
		this.coach.StartRun(player);
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x0002A566 File Offset: 0x00028766
	void ITutorialHost.DespawnRespawnedPuck(Player player)
	{
		base.DespawnRespawnedPuck(player);
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x0002A56F File Offset: 0x0002876F
	public void PlayGoalSound(PlayerTeam team)
	{
		if (team == PlayerTeam.Blue)
		{
			this.Level.Server_PlayBlueGoalSound();
			return;
		}
		if (team == PlayerTeam.Red)
		{
			this.Level.Server_PlayRedGoalSound();
		}
	}

	// Token: 0x060011F7 RID: 4599 RVA: 0x0002A590 File Offset: 0x00028790
	public bool SeatPlayer(Player player, PlayerRole role)
	{
		PlayerPosition playerPosition = player.PlayerPosition;
		if (playerPosition != null && playerPosition.Role == role)
		{
			return true;
		}
		PlayerPosition playerPosition2 = TutorialGameMode<!0>.FindOpenPosition(role);
		if (playerPosition2 == null)
		{
			if (playerPosition != null)
			{
				return false;
			}
			PlayerTeam? team = new PlayerTeam?(PlayerTeam.Spectator);
			player.Server_SetGameState(null, team, null, null);
			if (base.CanPlayerEnterPhase(player, PlayerPhase.Spectate))
			{
				PlayerPhase? phase = new PlayerPhase?(PlayerPhase.Spectate);
				team = null;
				player.Server_SetGameState(phase, team, null, null);
			}
			return false;
		}
		else
		{
			if (playerPosition == null)
			{
				PlayerTeam? team = new PlayerTeam?(playerPosition2.Team);
				player.Server_SetGameState(null, team, null, null);
				if (base.CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
				{
					PlayerPhase? phase2 = new PlayerPhase?(PlayerPhase.PositionSelect);
					team = null;
					player.Server_SetGameState(phase2, team, null, null);
				}
				playerPosition2.Server_Claim(player);
				return true;
			}
			playerPosition2.Server_Claim(player);
			playerPosition.Server_Unclaim();
			if (player.IsCharacterSpawned)
			{
				player.Server_SpawnCharacter(playerPosition2.transform.position, playerPosition2.transform.rotation, role);
			}
			return true;
		}
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x0002A6E0 File Offset: 0x000288E0
	private static PlayerPosition FindOpenPosition(PlayerRole role)
	{
		string name = (role == PlayerRole.Goalie) ? "G" : "C";
		PlayerPosition playerPosition = PlayerRegistry.GetPlayerPosition(PlayerTeam.Blue, name);
		if (playerPosition != null && !playerPosition.IsClaimed)
		{
			return playerPosition;
		}
		return PlayerRegistry.GetPlayerPositions().FirstOrDefault((PlayerPosition position) => !position.IsClaimed && position.Team == PlayerTeam.Blue && position.Role == role);
	}

	// Token: 0x04000643 RID: 1603
	private const string PreferredGoaliePositionName = "G";

	// Token: 0x04000644 RID: 1604
	private TutorialCoach coach;
}
