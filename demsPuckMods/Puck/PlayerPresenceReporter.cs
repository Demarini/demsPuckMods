using System;

// Token: 0x020001FA RID: 506
internal sealed class PlayerPresenceReporter
{
	// Token: 0x06000F2B RID: 3883 RVA: 0x00020D30 File Offset: 0x0001EF30
	public PlayerPresenceReporter()
	{
		this.eventListener.Subscribe<PlayerSpawned>(new Action<PlayerSpawned>(this.OnPlayerSpawned));
		this.eventListener.Subscribe<PlayerAuthenticationPhaseChanged>(new Action<PlayerAuthenticationPhaseChanged>(this.OnPlayerAuthenticationPhaseChanged));
		this.eventListener.Subscribe<ServerChanged>(new Action<ServerChanged>(this.OnServerChanged));
		this.eventListener.Subscribe<ConnectionStateChanged>(new Action<ConnectionStateChanged>(this.OnConnectionStateChanged));
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x00020DAA File Offset: 0x0001EFAA
	public void Dispose()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06000F2D RID: 3885 RVA: 0x00020DB7 File Offset: 0x0001EFB7
	private void OnPlayerSpawned(PlayerSpawned message)
	{
		if (!message.Player.IsLocalPlayer || this.isJoinReported)
		{
			return;
		}
		this.isJoinReported = true;
		this.ReportJoin();
	}

	// Token: 0x06000F2E RID: 3886 RVA: 0x00020DDD File Offset: 0x0001EFDD
	private void OnPlayerAuthenticationPhaseChanged(PlayerAuthenticationPhaseChanged message)
	{
		if (this.isJoinReported && message.NewAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			this.ReportJoin();
		}
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x00020DF8 File Offset: 0x0001EFF8
	private void OnServerChanged(ServerChanged message)
	{
		if (message.OldServer.AuthenticationPhase != AuthenticationPhase.Authenticated && message.NewServer.AuthenticationPhase == AuthenticationPhase.Authenticated && this.isJoinReported && GlobalStateManager.PlayerState.AuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			this.ReportJoin();
		}
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x00020E48 File Offset: 0x0001F048
	private void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		if (!this.isJoinReported || message.NewConnectionState.Phase != ConnectionPhase.Disconnected)
		{
			return;
		}
		this.isJoinReported = false;
		BackendTransportManager.Send(new PlayerServerLeftNotification());
	}

	// Token: 0x06000F31 RID: 3889 RVA: 0x00020E80 File Offset: 0x0001F080
	private void ReportJoin()
	{
		Connection connection = GlobalStateManager.ConnectionState.Connection;
		EndPoint endPoint = ((connection != null) ? connection.EndPoint : null) ?? ConnectionUtils.GetHostLoopbackEndPoint();
		BackendTransportManager.Send(new PlayerServerJoinedNotification
		{
			ipAddress = endPoint.ipAddress,
			port = endPoint.port
		});
	}

	// Token: 0x04000549 RID: 1353
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x0400054A RID: 1354
	private bool isJoinReported;
}
