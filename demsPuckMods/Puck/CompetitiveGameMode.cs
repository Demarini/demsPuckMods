using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200021A RID: 538
public class CompetitiveGameMode<TConfig> : StandardGameMode<!0> where TConfig : CompetitiveGameModeConfig, new()
{
	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x0600109C RID: 4252 RVA: 0x000154BD File Offset: 0x000136BD
	protected override bool AllowVoteKick
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002CA RID: 714
	// (get) Token: 0x0600109D RID: 4253 RVA: 0x00025FF9 File Offset: 0x000241F9
	protected override bool CanCreateMatch
	{
		get
		{
			return base.CanCreateMatch && !this.isLineupFinished;
		}
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x0600109E RID: 4254 RVA: 0x00026010 File Offset: 0x00024210
	private MatchLineup matchmakingLineup
	{
		get
		{
			ServerData serverData = GlobalStateManager.ServerState.ServerData;
			if (serverData == null)
			{
				return null;
			}
			return serverData.MatchmakingLineup;
		}
	}

	// Token: 0x0600109F RID: 4255 RVA: 0x00026035 File Offset: 0x00024235
	public CompetitiveGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null) : base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x00026050 File Offset: 0x00024250
	public override bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager)
	{
		if (!base.Initialize(level, serverManager, gameManager, chatManager, replayManager, voteManager, audioManager))
		{
			return false;
		}
		this.abandonment = new LineupAbandonment(chatManager);
		this.abandonment.PlayerAbandoned += this.IssueCooldown;
		this.abandonment.TeamAbandoned += this.ForfeitGame;
		return true;
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x000260AF File Offset: 0x000242AF
	public override bool Dispose()
	{
		if (!base.Dispose())
		{
			return false;
		}
		this.abandonment.Clear();
		this.abandonment = null;
		this.isLineupFinished = false;
		return true;
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x000260D8 File Offset: 0x000242D8
	private PlayerTeam GetAssignedPlayerTeam(Player player)
	{
		foreach (PlayerTeam playerTeam in this.teamAssignments.Keys)
		{
			if (this.teamAssignments[playerTeam].Contains(player.SteamId))
			{
				return playerTeam;
			}
		}
		return PlayerTeam.None;
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x0002614C File Offset: 0x0002434C
	private void ApplyLineup()
	{
		if (this.matchmakingLineup == null)
		{
			return;
		}
		this.teamAssignments = this.matchmakingLineup.TeamAssignments;
		this.ServerManager.WhitelistManager.AddWhitelistedSteamIds(this.matchmakingLineup.SteamIds);
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x00026184 File Offset: 0x00024384
	private void IssueCooldown(string steamId)
	{
		base.IssueMatchCooldown(steamId);
		MatchLineup matchmakingLineup = this.matchmakingLineup;
		PlayerIdentity playerIdentity = (matchmakingLineup != null) ? matchmakingLineup.GetPlayerBySteamId(steamId) : null;
		MatchLineup matchmakingLineup2 = this.matchmakingLineup;
		PlayerTeam? playerTeam = (matchmakingLineup2 != null) ? matchmakingLineup2.GetTeamBySteamId(steamId) : null;
		if (playerIdentity != null && playerTeam != null)
		{
			this.ChatManager.Server_BroadcastChatMessage(PlayerUtils.WrapInTeamColor(playerIdentity.username, playerTeam.Value) + " has been issued a matchmaking cooldown", "#b8b8b8");
		}
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x00026200 File Offset: 0x00024400
	private void FinishLineup()
	{
		this.abandonment.Clear();
		if (this.matchmakingLineup == null)
		{
			return;
		}
		this.isLineupFinished = true;
		EventManager.Trigger<ServerTerminationRequested>();
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x00026224 File Offset: 0x00024424
	private bool CancelMatchForNoShows()
	{
		string[] steamIds = this.matchmakingLineup.SteamIds;
		string[] array = (from steamId in steamIds
		where !PlayerRegistry.GetPlayerBySteamId(steamId)
		select steamId).ToArray<string>();
		if (array.Length == 0)
		{
			return false;
		}
		this.ChatManager.Server_BroadcastChatMessage("Cancelling match due to players failing to join in time", "#b8b8b8");
		if (array.Length < steamIds.Length)
		{
			foreach (string steamId2 in array)
			{
				this.IssueCooldown(steamId2);
			}
		}
		base.CancelMatch();
		this.GameManager.Server_StopTicking();
		return true;
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x000262BA File Offset: 0x000244BA
	protected override void HandleConfigLoaded()
	{
		base.HandleConfigLoaded();
		this.teamAssignments = base.Config.teamAssignments;
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x000262D8 File Offset: 0x000244D8
	protected override void HandleMatchCreated()
	{
		base.HandleMatchCreated();
		this.ApplyLineup();
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x000262E6 File Offset: 0x000244E6
	protected override void HandleMatchEnded(GameResult gameResult)
	{
		base.HandleMatchEnded(gameResult);
		this.abandonment.Clear();
		if (this.matchmakingLineup != null)
		{
			this.isLineupFinished = true;
		}
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x00026309 File Offset: 0x00024509
	protected override void HandleMatchCancelled()
	{
		base.HandleMatchCancelled();
		this.FinishLineup();
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x00026317 File Offset: 0x00024517
	protected override void HandleWarmupTimedOut()
	{
		if (base.MatchPhase == MatchPhase.Created && this.matchmakingLineup != null)
		{
			if (this.CancelMatchForNoShows())
			{
				return;
			}
			this.abandonment.Begin(this.matchmakingLineup);
		}
		base.HandleWarmupTimedOut();
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x0002634A File Offset: 0x0002454A
	protected override void HandlePostGameTimedOut()
	{
		if (this.matchmakingLineup == null)
		{
			base.HandlePostGameTimedOut();
			return;
		}
		this.FinishLineup();
		this.GameManager.Server_StopTicking();
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x0002636C File Offset: 0x0002456C
	protected override void HandlePlayerJoined(Player player)
	{
		base.HandlePlayerJoined(player);
		this.abandonment.HandlePlayerJoined(player);
		PlayerTeam assignedPlayerTeam = this.GetAssignedPlayerTeam(player);
		switch (assignedPlayerTeam)
		{
		case PlayerTeam.None:
		case PlayerTeam.Spectator:
		{
			PlayerTeam? team = new PlayerTeam?(PlayerTeam.Spectator);
			player.Server_SetGameState(null, team, null, null);
			if (base.CanPlayerEnterPhase(player, PlayerPhase.Spectate))
			{
				PlayerPhase? phase = new PlayerPhase?(PlayerPhase.Spectate);
				team = null;
				player.Server_SetGameState(phase, team, null, null);
			}
			break;
		}
		case PlayerTeam.Blue:
		case PlayerTeam.Red:
		{
			PlayerTeam? team = new PlayerTeam?(assignedPlayerTeam);
			player.Server_SetGameState(null, team, null, null);
			if (base.CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				PlayerPhase? phase2 = new PlayerPhase?(PlayerPhase.PositionSelect);
				team = null;
				player.Server_SetGameState(phase2, team, null, null);
				return;
			}
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x00026469 File Offset: 0x00024669
	protected override void HandlePlayerLeft(Player player)
	{
		base.HandlePlayerLeft(player);
		this.abandonment.HandlePlayerLeft(player);
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x0002647E File Offset: 0x0002467E
	protected override void HandleServerDataChanged(ServerData oldServerData, ServerData newServerData)
	{
		base.HandleServerDataChanged(oldServerData, newServerData);
		if (((oldServerData != null) ? oldServerData.MatchmakingLineup : null) == null && ((newServerData != null) ? newServerData.MatchmakingLineup : null) != null)
		{
			this.ApplyLineup();
		}
	}

	// Token: 0x040005E7 RID: 1511
	private Dictionary<PlayerTeam, string[]> teamAssignments = new Dictionary<PlayerTeam, string[]>();

	// Token: 0x040005E8 RID: 1512
	private LineupAbandonment abandonment;

	// Token: 0x040005E9 RID: 1513
	private bool isLineupFinished;
}
