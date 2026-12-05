using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000227 RID: 551
public class MatchRecorder
{
	// Token: 0x170002DC RID: 732
	// (get) Token: 0x06001114 RID: 4372 RVA: 0x0002739D File Offset: 0x0002559D
	private bool IsKnownToBackend
	{
		get
		{
			return this.matchId != null || this.createRequest != null;
		}
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x000273B2 File Offset: 0x000255B2
	public MatchRecorder(string gameMode)
	{
		this.gameMode = gameMode;
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x000273C1 File Offset: 0x000255C1
	public void Create()
	{
		this.phase = MatchPhase.Created;
		this.SendCreate();
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x000273D0 File Offset: 0x000255D0
	public void Start()
	{
		if (!this.IsKnownToBackend)
		{
			this.Forget();
			return;
		}
		this.phase = MatchPhase.Started;
		this.SendStart();
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x000273EE File Offset: 0x000255EE
	public void End(GameResult gameResult)
	{
		if (this.matchId != null)
		{
			BackendTransportManager.Send(new ServerMatchEndRequest
			{
				matchId = this.matchId,
				gameResult = gameResult
			});
		}
		this.Forget();
	}

	// Token: 0x06001119 RID: 4377 RVA: 0x0002741B File Offset: 0x0002561B
	public void Cancel(IReadOnlyCollection<PlayerResult> playerResults)
	{
		if (this.matchId != null)
		{
			BackendTransportManager.Send(new ServerMatchCancelRequest
			{
				matchId = this.matchId,
				playerResults = playerResults
			});
		}
		this.Forget();
	}

	// Token: 0x0600111A RID: 4378 RVA: 0x00027448 File Offset: 0x00025648
	public void IssueCooldown(string steamId)
	{
		if (this.matchId == null)
		{
			return;
		}
		BackendTransportManager.Send(new ServerMatchIssueCooldownNotification
		{
			matchId = this.matchId,
			steamId = steamId
		});
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x00027470 File Offset: 0x00025670
	public void HandleServerMatchCreateResponded(ServerMatchCreateRequest request, ServerMatchCreateResponse response)
	{
		if (request != this.createRequest)
		{
			return;
		}
		this.createRequest = null;
		if (!response.success)
		{
			MatchRecorder.Logger.Warning("Could not create a match: " + response.errorData.message);
			return;
		}
		this.matchId = response.data.matchId;
		MatchRecorder.Logger.Info("Created match " + this.matchId);
		if (this.phase == MatchPhase.Started)
		{
			this.SendStart();
		}
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x000274F0 File Offset: 0x000256F0
	public void HandleServerMatchStartResponded(ServerMatchStartRequest request, ServerMatchStartResponse response)
	{
		MatchRecorder.LogAnswer(response, "Started", "start", request.matchId);
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x00027508 File Offset: 0x00025708
	public void HandleServerMatchEndResponded(ServerMatchEndRequest request, ServerMatchEndResponse response)
	{
		MatchRecorder.LogAnswer(response, "Ended", "end", request.matchId);
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x00027520 File Offset: 0x00025720
	public void HandleServerMatchCancelResponded(ServerMatchCancelRequest request, ServerMatchCancelResponse response)
	{
		MatchRecorder.LogAnswer(response, "Cancelled", "cancel", request.matchId);
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x00027538 File Offset: 0x00025738
	public void HandleServerAuthenticationPhaseChanged(AuthenticationPhase oldAuthenticationPhase, AuthenticationPhase newAuthenticationPhase)
	{
		if (oldAuthenticationPhase != AuthenticationPhase.Authenticated)
		{
			if (newAuthenticationPhase == AuthenticationPhase.Authenticated && this.phase == MatchPhase.Created)
			{
				this.SendCreate();
			}
			return;
		}
		if (this.phase == MatchPhase.Started)
		{
			this.Forget();
			return;
		}
		this.ForgetBackendMatch();
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x00027568 File Offset: 0x00025768
	private static void LogAnswer(EmptyResponse response, string done, string action, string matchId)
	{
		if (response.success)
		{
			MatchRecorder.Logger.Info(done + " match " + matchId);
			return;
		}
		MatchRecorder.Logger.Warning(string.Concat(new string[]
		{
			"Could not ",
			action,
			" match ",
			matchId,
			": ",
			response.errorData.message
		}));
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x000275D7 File Offset: 0x000257D7
	private void SendCreate()
	{
		this.createRequest = new ServerMatchCreateRequest
		{
			gameMode = this.gameMode
		};
		BackendTransportManager.Send(this.createRequest);
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x000275FB File Offset: 0x000257FB
	private void SendStart()
	{
		if (this.matchId != null)
		{
			BackendTransportManager.Send(new ServerMatchStartRequest
			{
				matchId = this.matchId
			});
		}
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x0002761B File Offset: 0x0002581B
	private void Forget()
	{
		this.phase = MatchPhase.None;
		this.ForgetBackendMatch();
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x0002762A File Offset: 0x0002582A
	private void ForgetBackendMatch()
	{
		this.createRequest = null;
		this.matchId = null;
	}

	// Token: 0x0400061C RID: 1564
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MatchRecorder");

	// Token: 0x0400061D RID: 1565
	private readonly string gameMode;

	// Token: 0x0400061E RID: 1566
	private MatchPhase phase;

	// Token: 0x0400061F RID: 1567
	private ServerMatchCreateRequest createRequest;

	// Token: 0x04000620 RID: 1568
	private string matchId;
}
