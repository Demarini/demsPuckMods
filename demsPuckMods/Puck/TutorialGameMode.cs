using System.Linq;

public class TutorialGameMode<TConfig> : PracticeGameMode<TConfig>, ITutorialHost where TConfig : TutorialGameModeConfig, new()
{
	private const string PreferredGoaliePositionName = "G";

	private TutorialCoach coach;

	protected override bool HasWarmupPucks => false;

	protected override PlayerPropAllowance PlayerPropAllowance => PlayerPropAllowance.Never;

	protected override bool AllowTeamAndPositionChanges => false;

	protected override bool CanLeaveWarmup => false;

	protected override bool AnnouncePlayers => false;

	public float LessonCompleteDelay => base.Config.lessonCompleteDelay;

	public TutorialGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null)
		: base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	public override bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager)
	{
		if (!base.Initialize(level, serverManager, gameManager, chatManager, replayManager, voteManager, audioManager))
		{
			return false;
		}
		coach = new TutorialCoach(this);
		foreach (Player player in PlayerRegistry.GetPlayers())
		{
			StartTutorial(player);
		}
		return true;
	}

	public override bool Dispose()
	{
		if (!base.Dispose())
		{
			return false;
		}
		coach.Dispose();
		coach = null;
		return true;
	}

	protected override void HandlePlayerJoined(Player player)
	{
		base.HandlePlayerJoined(player);
		StartTutorial(player);
	}

	protected override void HandlePlayerLeft(Player player)
	{
		base.HandlePlayerLeft(player);
		coach.StopRun(player);
	}

	protected override void HandlePlayerUIScreenReceived(Player player, UIScreen screen)
	{
		base.HandlePlayerUIScreenReceived(player, screen);
		coach.HandleUIScreenReceived(player, screen);
	}

	protected override void HandlePuckTouched(Puck puck, Player player, bool isStick)
	{
		base.HandlePuckTouched(puck, player, isStick);
		coach.HandlePuckTouched(puck, player);
	}

	protected override void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
		base.HandlePuckEnterGoal(team, puck);
		coach.HandlePuckEnterGoal(team, puck);
	}

	protected override void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
		base.HandlePuckShooterFired(puckShooter, puck);
		coach.HandlePuckShooterFired(puckShooter, puck);
	}

	protected override void HandlePlayerTutorialContinueReceived(Player player, int lessonIndex, int objectiveIndex)
	{
		base.HandlePlayerTutorialContinueReceived(player, lessonIndex, objectiveIndex);
		coach.HandleContinueReceived(player, lessonIndex, objectiveIndex);
	}

	protected override bool CanRespawnPuck(Player player)
	{
		if (base.CanRespawnPuck(player))
		{
			return coach.CanRespawnPuck(player);
		}
		return false;
	}

	protected override void HandlePuckRespawned(Player player)
	{
		base.HandlePuckRespawned(player);
		coach.HandlePuckRespawned(player);
	}

	protected override void HandlePlayerTutorialLessonSkipRequested(Player player)
	{
		base.HandlePlayerTutorialLessonSkipRequested(player);
		coach.SkipLesson(player);
	}

	private void StartTutorial(Player player)
	{
		if (!player.IsBot && SeatPlayer(player, PlayerRole.Attacker))
		{
			coach.StartRun(player);
		}
	}

	void ITutorialHost.DespawnRespawnedPuck(Player player)
	{
		DespawnRespawnedPuck(player);
	}

	public void PlayGoalSound(PlayerTeam team)
	{
		switch (team)
		{
		case PlayerTeam.Blue:
			Level.Server_PlayBlueGoalSound();
			break;
		case PlayerTeam.Red:
			Level.Server_PlayRedGoalSound();
			break;
		}
	}

	public bool SeatPlayer(Player player, PlayerRole role)
	{
		PlayerPosition playerPosition = player.PlayerPosition;
		if (playerPosition != null && playerPosition.Role == role)
		{
			return true;
		}
		PlayerPosition playerPosition2 = FindOpenPosition(role);
		if (playerPosition2 == null)
		{
			if (playerPosition != null)
			{
				return false;
			}
			PlayerTeam? team = PlayerTeam.Spectator;
			player.Server_SetGameState(null, team);
			if (CanPlayerEnterPhase(player, PlayerPhase.Spectate))
			{
				player.Server_SetGameState(PlayerPhase.Spectate);
			}
			return false;
		}
		if (playerPosition == null)
		{
			PlayerTeam? team = playerPosition2.Team;
			player.Server_SetGameState(null, team);
			if (CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				player.Server_SetGameState(PlayerPhase.PositionSelect);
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

	private static PlayerPosition FindOpenPosition(PlayerRole role)
	{
		string name = ((role == PlayerRole.Goalie) ? "G" : "C");
		PlayerPosition playerPosition = PlayerRegistry.GetPlayerPosition(PlayerTeam.Blue, name);
		if (playerPosition != null && !playerPosition.IsClaimed)
		{
			return playerPosition;
		}
		return PlayerRegistry.GetPlayerPositions().FirstOrDefault((PlayerPosition position) => !position.IsClaimed && position.Team == PlayerTeam.Blue && position.Role == role);
	}
}
