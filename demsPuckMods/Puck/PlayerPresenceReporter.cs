internal sealed class PlayerPresenceReporter
{
	private readonly EventListener eventListener = new EventListener();

	private bool isJoinReported;

	public PlayerPresenceReporter()
	{
		eventListener.Subscribe<PlayerSpawned>(OnPlayerSpawned);
		eventListener.Subscribe<PlayerAuthenticationPhaseChanged>(OnPlayerAuthenticationPhaseChanged);
		eventListener.Subscribe<ServerChanged>(OnServerChanged);
		eventListener.Subscribe<ConnectionStateChanged>(OnConnectionStateChanged);
	}

	public void Dispose()
	{
		eventListener.Dispose();
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		if (message.Player.IsLocalPlayer && !isJoinReported)
		{
			isJoinReported = true;
			ReportJoin();
		}
	}

	private void OnPlayerAuthenticationPhaseChanged(PlayerAuthenticationPhaseChanged message)
	{
		if (isJoinReported && message.NewAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			ReportJoin();
		}
	}

	private void OnServerChanged(ServerChanged message)
	{
		if (message.OldServer.AuthenticationPhase != AuthenticationPhase.Authenticated && message.NewServer.AuthenticationPhase == AuthenticationPhase.Authenticated && isJoinReported && GlobalStateManager.PlayerState.AuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			ReportJoin();
		}
	}

	private void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		if (isJoinReported && message.NewConnectionState.Phase == ConnectionPhase.Disconnected)
		{
			isJoinReported = false;
			BackendTransportManager.Send(new PlayerServerLeftNotification());
		}
	}

	private void ReportJoin()
	{
		EndPoint endPoint = GlobalStateManager.ConnectionState.Connection?.EndPoint ?? ConnectionUtils.GetHostLoopbackEndPoint();
		BackendTransportManager.Send(new PlayerServerJoinedNotification
		{
			ipAddress = endPoint.ipAddress,
			port = endPoint.port
		});
	}
}
