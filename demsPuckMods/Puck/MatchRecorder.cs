using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public class MatchRecorder
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MatchRecorder");

	private readonly string gameMode;

	private MatchPhase phase;

	private ServerMatchCreateRequest createRequest;

	private string matchId;

	private bool IsKnownToBackend
	{
		get
		{
			if (matchId == null)
			{
				return createRequest != null;
			}
			return true;
		}
	}

	public MatchRecorder(string gameMode)
	{
		this.gameMode = gameMode;
	}

	public void Create()
	{
		phase = MatchPhase.Created;
		SendCreate();
	}

	public void Start()
	{
		if (!IsKnownToBackend)
		{
			Forget();
			return;
		}
		phase = MatchPhase.Started;
		SendStart();
	}

	public void End(GameResult gameResult)
	{
		if (matchId != null)
		{
			BackendTransportManager.Send(new ServerMatchEndRequest
			{
				matchId = matchId,
				gameResult = gameResult
			});
		}
		Forget();
	}

	public void Cancel(IReadOnlyCollection<PlayerResult> playerResults)
	{
		if (matchId != null)
		{
			BackendTransportManager.Send(new ServerMatchCancelRequest
			{
				matchId = matchId,
				playerResults = playerResults
			});
		}
		Forget();
	}

	public void IssueCooldown(string steamId)
	{
		if (matchId != null)
		{
			BackendTransportManager.Send(new ServerMatchIssueCooldownNotification
			{
				matchId = matchId,
				steamId = steamId
			});
		}
	}

	public void HandleServerMatchCreateResponded(ServerMatchCreateRequest request, ServerMatchCreateResponse response)
	{
		if (request != createRequest)
		{
			return;
		}
		createRequest = null;
		if (!response.success)
		{
			Logger.Warning("Could not create a match: " + response.errorData.message);
			return;
		}
		matchId = response.data.matchId;
		Logger.Info("Created match " + matchId);
		if (phase == MatchPhase.Started)
		{
			SendStart();
		}
	}

	public void HandleServerMatchStartResponded(ServerMatchStartRequest request, ServerMatchStartResponse response)
	{
		LogAnswer(response, "Started", "start", request.matchId);
	}

	public void HandleServerMatchEndResponded(ServerMatchEndRequest request, ServerMatchEndResponse response)
	{
		LogAnswer(response, "Ended", "end", request.matchId);
	}

	public void HandleServerMatchCancelResponded(ServerMatchCancelRequest request, ServerMatchCancelResponse response)
	{
		LogAnswer(response, "Cancelled", "cancel", request.matchId);
	}

	public void HandleServerAuthenticationPhaseChanged(AuthenticationPhase oldAuthenticationPhase, AuthenticationPhase newAuthenticationPhase)
	{
		if (oldAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			if (phase == MatchPhase.Started)
			{
				Forget();
			}
			else
			{
				ForgetBackendMatch();
			}
		}
		else if (newAuthenticationPhase == AuthenticationPhase.Authenticated && phase == MatchPhase.Created)
		{
			SendCreate();
		}
	}

	private static void LogAnswer(EmptyResponse response, string done, string action, string matchId)
	{
		if (response.success)
		{
			Logger.Info(done + " match " + matchId);
			return;
		}
		Logger.Warning("Could not " + action + " match " + matchId + ": " + response.errorData.message);
	}

	private void SendCreate()
	{
		createRequest = new ServerMatchCreateRequest
		{
			gameMode = gameMode
		};
		BackendTransportManager.Send(createRequest);
	}

	private void SendStart()
	{
		if (matchId != null)
		{
			BackendTransportManager.Send(new ServerMatchStartRequest
			{
				matchId = matchId
			});
		}
	}

	private void Forget()
	{
		phase = MatchPhase.None;
		ForgetBackendMatch();
	}

	private void ForgetBackendMatch()
	{
		createRequest = null;
		matchId = null;
	}
}
