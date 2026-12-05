using System;
using System.Collections;
using System.Text;
using System.Text.Json;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020001ED RID: 493
public class ConnectionManager : MonoBehaviourSingleton<ConnectionManager>
{
	// Token: 0x06000EAC RID: 3756 RVA: 0x0001F944 File Offset: 0x0001DB44
	public override void Awake()
	{
		base.Awake();
		this.joinTicketRequester = new JoinTicketRequester(new Action<string>(this.ConnectWithJoinTicket), new Action<string>(this.RejectJoinWithoutTicket));
		this.joinRequestRouter = new JoinRequestRouter();
		this.reconnectionCoordinator = new ReconnectionCoordinator();
		this.playerPresenceReporter = new PlayerPresenceReporter();
		this.eventListener.Subscribe<ServerJoinRequested>(new Action<ServerJoinRequested>(this.OnServerJoinRequested));
		this.eventListener.Subscribe<DisconnectRequested>(new Action<DisconnectRequested>(this.OnDisconnectRequested));
		this.eventListener.Subscribe<DebugChanged>(new Action<DebugChanged>(this.OnDebugChanged));
		this.eventListener.Subscribe<ReconnectRequested>(new Action<ReconnectRequested>(this.OnReconnectRequested));
		this.eventListener.Subscribe<ServerConnectionRejected>(new Action<ServerConnectionRejected>(this.OnServerConnectionRejected));
		this.eventListener.Subscribe<ClientStarted>(new Action<ClientStarted>(this.OnClientStarted));
		this.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(this.OnClientStopped));
		this.eventListener.Subscribe<ClientSceneSynchronizeStarted>(new Action<ClientSceneSynchronizeStarted>(this.OnClientSceneSynchronizeStarted));
		this.eventListener.Subscribe<ClientConnected>(new Action<ClientConnected>(this.OnClientConnected));
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x0001FA6C File Offset: 0x0001DC6C
	private void Start()
	{
		this.UnityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();
		NetworkManager.Singleton.OnClientStarted += this.Client_OnClientStarted;
		NetworkManager.Singleton.OnClientStopped += this.Client_OnClientStopped;
		NetworkManager.Singleton.OnClientDisconnectCallback += this.Client_OnClientDisconnect;
		NetworkManager.Singleton.NetworkConfig.ProtocolVersion = ApplicationManager.Version;
		NetworkManager.Singleton.NetworkConfig.NetworkProfilingMetrics = ConnectionManager.IsUsingProfilingMetrics(SettingsManager.Debug);
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x0001FAF8 File Offset: 0x0001DCF8
	private void OnDestroy()
	{
		if (NetworkManager.Singleton != null)
		{
			NetworkManager.Singleton.OnClientStarted -= this.Client_OnClientStarted;
			NetworkManager.Singleton.OnClientStopped -= this.Client_OnClientStopped;
			NetworkManager.Singleton.OnClientDisconnectCallback -= this.Client_OnClientDisconnect;
		}
		this.playerPresenceReporter.Dispose();
		this.reconnectionCoordinator.Dispose();
		this.joinRequestRouter.Dispose();
		this.joinTicketRequester.Dispose();
		this.eventListener.Dispose();
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x0001FB8C File Offset: 0x0001DD8C
	public void Client_StartClient(string ipAddress, ushort port, string password = null)
	{
		ConnectionManager.Logger.Info(string.Format("Starting client {0}:{1}", ipAddress, port));
		Connection connection = new Connection
		{
			EndPoint = new EndPoint(ipAddress, port),
			Password = password
		};
		if (NetworkManager.Singleton.IsClient)
		{
			this.pendingConnection = connection;
			this.Client_Disconnect();
			return;
		}
		this.StartJoin(connection);
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x0001FBF0 File Offset: 0x0001DDF0
	private void StartJoin(Connection connection)
	{
		this.pendingConnection = null;
		GlobalStateManager.ConnectionState = new ConnectionState
		{
			Connection = connection,
			Phase = ConnectionPhase.RequestingTicket
		};
		this.joinTicketRequester.Request(connection.EndPoint);
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x0001FC32 File Offset: 0x0001DE32
	private void ConnectWithJoinTicket(string joinTicket)
	{
		this.SetLocalPlayerConnectionData(joinTicket);
		this.ConnectClient();
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x0001FC41 File Offset: 0x0001DE41
	private void RejectJoinWithoutTicket(string message)
	{
		this.RejectJoin(ConnectionRejectionCode.Unknown, message);
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x0001FC4C File Offset: 0x0001DE4C
	private void RejectJoin(ConnectionRejectionCode code, string message = null)
	{
		ConnectionManager.Logger.Info("Join rejected: " + ConnectionUtils.GetConnectionRejectionMessage(code, message));
		this.MarkDisconnected();
		EventManager.Trigger<ConnectionRejected>(new ConnectionRejected(new ConnectionRejection
		{
			code = code,
			message = message
		}));
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x0001FC8C File Offset: 0x0001DE8C
	private void SetLocalPlayerConnectionData(string joinTicket)
	{
		string s = JsonSerializer.Serialize<ConnectionData>(ConnectionData.CreateForLocalPlayer(GlobalStateManager.ConnectionState.Connection.Password, joinTicket), null);
		NetworkManager.Singleton.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(s);
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x0001FCD4 File Offset: 0x0001DED4
	private void ConnectClient()
	{
		EndPoint endPoint = GlobalStateManager.ConnectionState.Connection.EndPoint;
		this.UnityTransport.SetConnectionData(endPoint.ipAddress, endPoint.port, null);
		if (!NetworkManager.Singleton.StartClient())
		{
			this.RejectJoin(ConnectionRejectionCode.Unreachable, null);
		}
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x0001FD20 File Offset: 0x0001DF20
	private void Client_OnClientStarted()
	{
		this.clientStop = default(ClientStop);
		EventManager.Trigger<ClientStarted>();
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x0001FD34 File Offset: 0x0001DF34
	private void Client_OnClientDisconnect(ulong clientId)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			return;
		}
		ClientStop clientStop = this.clientStop;
		clientStop.DisconnectEvent = new NetworkTransport.DisconnectEvents?(NetworkManager.Singleton.DisconnectEvent);
		clientStop.TransportMessage = this.UnityTransport.DisconnectEventMessage;
		clientStop.Reason = NetworkManager.Singleton.DisconnectReason;
		this.clientStop = clientStop;
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x0001FD98 File Offset: 0x0001DF98
	private void Client_OnClientStopped(bool wasHost)
	{
		ClientStop clientStop = this.clientStop;
		clientStop.Reason = (this.clientStop.Reason ?? NetworkManager.Singleton.DisconnectReason);
		this.clientStop = clientStop;
		base.StartCoroutine(this.DelayedOnClientStopped(wasHost));
	}

	// Token: 0x06000EB9 RID: 3769 RVA: 0x0001FDE1 File Offset: 0x0001DFE1
	private IEnumerator DelayedOnClientStopped(bool wasHost)
	{
		yield return new WaitForEndOfFrame();
		EventManager.Trigger<ClientStopped>(new ClientStopped(wasHost));
		yield break;
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x0001FDF0 File Offset: 0x0001DFF0
	public void Client_Disconnect()
	{
		if (!NetworkManager.Singleton.IsClient)
		{
			return;
		}
		ClientStop clientStop = this.clientStop;
		clientStop.IsDisconnectRequested = true;
		this.clientStop = clientStop;
		ConnectionManager.Logger.Info(string.Format("Puck ({0}) network shutdown", ApplicationManager.Version));
		NetworkManager.Singleton.Shutdown(true);
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x0001FE49 File Offset: 0x0001E049
	private void OnServerJoinRequested(ServerJoinRequested message)
	{
		this.Client_StartClient(message.IpAddress, message.Port, message.Password);
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x0001FE66 File Offset: 0x0001E066
	private void OnDisconnectRequested(DisconnectRequested message)
	{
		this.pendingConnection = null;
		if (this.joinTicketRequester.IsRequesting)
		{
			this.RejectJoin(ConnectionRejectionCode.Cancelled, null);
			return;
		}
		this.Client_Disconnect();
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x0001FE8C File Offset: 0x0001E08C
	private void OnDebugChanged(DebugChanged message)
	{
		NetworkManager.Singleton.NetworkConfig.NetworkProfilingMetrics = ConnectionManager.IsUsingProfilingMetrics(message.NewValue);
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x0001FEAC File Offset: 0x0001E0AC
	private void OnReconnectRequested(ReconnectRequested message)
	{
		if (this.lastConnection == null)
		{
			return;
		}
		this.Client_StartClient(this.lastConnection.EndPoint.ipAddress, this.lastConnection.EndPoint.port, message.Password ?? this.lastConnection.Password);
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x0001FF00 File Offset: 0x0001E100
	private void OnServerConnectionRejected(ServerConnectionRejected message)
	{
		ConnectionApproval connectionApproval = message.ConnectionApproval;
		if (connectionApproval.IsHost)
		{
			ClientStop clientStop = this.clientStop;
			clientStop.Reason = connectionApproval.Response.Reason;
			this.clientStop = clientStop;
			this.Client_Disconnect();
			this.HandleConnectionRejection();
		}
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x0001FF49 File Offset: 0x0001E149
	private void OnClientStarted(ClientStarted message)
	{
		this.SetConnectionPhase(ConnectionPhase.Connecting);
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x0001FF52 File Offset: 0x0001E152
	private void OnClientSceneSynchronizeStarted(ClientSceneSynchronizeStarted message)
	{
		this.SetConnectionPhase(ConnectionPhase.Synchronizing);
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x0001FF5B File Offset: 0x0001E15B
	private void OnClientConnected(ClientConnected message)
	{
		this.SetConnectionPhase(ConnectionPhase.Connected);
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x0001FF64 File Offset: 0x0001E164
	private void OnClientStopped(ClientStopped message)
	{
		ConnectionPhase phase = GlobalStateManager.ConnectionState.Phase;
		if (ClientStopInterpreter.IsSessionEnd(phase, this.clientStop))
		{
			this.HandleDisconnection();
		}
		else if (phase == ConnectionPhase.Connecting || phase == ConnectionPhase.Synchronizing)
		{
			this.HandleConnectionRejection();
		}
		if (this.pendingConnection != null)
		{
			this.Client_StartClient(this.pendingConnection.EndPoint.ipAddress, this.pendingConnection.EndPoint.port, this.pendingConnection.Password);
		}
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x0001FFDC File Offset: 0x0001E1DC
	private void SetConnectionPhase(ConnectionPhase phase)
	{
		ConnectionState connectionState = GlobalStateManager.ConnectionState;
		connectionState.Phase = phase;
		GlobalStateManager.ConnectionState = connectionState;
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x00020000 File Offset: 0x0001E200
	private void HandleConnectionRejection()
	{
		ConnectionRejection connectionRejection = ClientStopInterpreter.InterpretRejection(this.clientStop, GlobalStateManager.ConnectionState.Phase == ConnectionPhase.Synchronizing);
		ConnectionManager.Logger.Info(string.Format("Connection rejected: {0} ", connectionRejection.code) + string.Format("(phase {0}, transport {1})", GlobalStateManager.ConnectionState.Phase, connectionRejection.disconnectEvent));
		this.MarkDisconnected();
		EventManager.Trigger<ConnectionRejected>(new ConnectionRejected(connectionRejection));
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00020085 File Offset: 0x0001E285
	private void HandleDisconnection()
	{
		Disconnection disconnection = ClientStopInterpreter.InterpretDisconnection(this.clientStop);
		this.MarkDisconnected();
		EventManager.Trigger<Disconnected>(new Disconnected(disconnection));
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x000200A4 File Offset: 0x0001E2A4
	private void MarkDisconnected()
	{
		this.joinTicketRequester.Cancel();
		ConnectionState connectionState = GlobalStateManager.ConnectionState;
		this.lastConnection = connectionState.Connection;
		connectionState = new ConnectionState
		{
			Phase = ConnectionPhase.Disconnected
		};
		GlobalStateManager.ConnectionState = connectionState;
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x000200E4 File Offset: 0x0001E2E4
	private static bool IsUsingProfilingMetrics(DebugMode debugMode)
	{
		return debugMode != DebugMode.Off && !ApplicationManager.IsDedicatedGameServer;
	}

	// Token: 0x04000511 RID: 1297
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ConnectionManager");

	// Token: 0x04000512 RID: 1298
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000513 RID: 1299
	[HideInInspector]
	public UnityTransport UnityTransport;

	// Token: 0x04000514 RID: 1300
	private ClientStop clientStop;

	// Token: 0x04000515 RID: 1301
	private Connection lastConnection;

	// Token: 0x04000516 RID: 1302
	private Connection pendingConnection;

	// Token: 0x04000517 RID: 1303
	private JoinTicketRequester joinTicketRequester;

	// Token: 0x04000518 RID: 1304
	private JoinRequestRouter joinRequestRouter;

	// Token: 0x04000519 RID: 1305
	private ReconnectionCoordinator reconnectionCoordinator;

	// Token: 0x0400051A RID: 1306
	private PlayerPresenceReporter playerPresenceReporter;
}
