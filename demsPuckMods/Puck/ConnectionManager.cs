using System.Collections;
using System.Text;
using System.Text.Json;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class ConnectionManager : MonoBehaviourSingleton<ConnectionManager>
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ConnectionManager");

	private readonly EventListener eventListener = new EventListener();

	[HideInInspector]
	public UnityTransport UnityTransport;

	private ClientStop clientStop;

	private Connection lastConnection;

	private Connection pendingConnection;

	private JoinTicketRequester joinTicketRequester;

	private JoinRequestRouter joinRequestRouter;

	private ReconnectionCoordinator reconnectionCoordinator;

	private PlayerPresenceReporter playerPresenceReporter;

	public override void Awake()
	{
		base.Awake();
		UnityTransportReceiveHarmonyPatch.Patch();
		joinTicketRequester = new JoinTicketRequester(ConnectWithJoinTicket, RejectJoinWithoutTicket);
		joinRequestRouter = new JoinRequestRouter();
		reconnectionCoordinator = new ReconnectionCoordinator();
		playerPresenceReporter = new PlayerPresenceReporter();
		eventListener.Subscribe<ServerJoinRequested>(OnServerJoinRequested);
		eventListener.Subscribe<DisconnectRequested>(OnDisconnectRequested);
		eventListener.Subscribe<DebugChanged>(OnDebugChanged);
		eventListener.Subscribe<ReconnectRequested>(OnReconnectRequested);
		eventListener.Subscribe<ServerConnectionRejected>(OnServerConnectionRejected);
		eventListener.Subscribe<ClientStarted>(OnClientStarted);
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
		eventListener.Subscribe<ClientSceneSynchronizeStarted>(OnClientSceneSynchronizeStarted);
		eventListener.Subscribe<ClientConnected>(OnClientConnected);
	}

	private void Start()
	{
		UnityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();
		NetworkManager.Singleton.OnClientStarted += Client_OnClientStarted;
		NetworkManager.Singleton.OnClientStopped += Client_OnClientStopped;
		NetworkManager.Singleton.OnClientDisconnectCallback += Client_OnClientDisconnect;
		NetworkManager.Singleton.NetworkConfig.ProtocolVersion = ApplicationManager.Version;
		NetworkManager.Singleton.NetworkConfig.NetworkProfilingMetrics = IsUsingProfilingMetrics(SettingsManager.Debug);
	}

	private void OnDestroy()
	{
		if (NetworkManager.Singleton != null)
		{
			NetworkManager.Singleton.OnClientStarted -= Client_OnClientStarted;
			NetworkManager.Singleton.OnClientStopped -= Client_OnClientStopped;
			NetworkManager.Singleton.OnClientDisconnectCallback -= Client_OnClientDisconnect;
		}
		UnityTransportReceiveHarmonyPatch.Unpatch();
		playerPresenceReporter.Dispose();
		reconnectionCoordinator.Dispose();
		joinRequestRouter.Dispose();
		joinTicketRequester.Dispose();
		eventListener.Dispose();
	}

	public void Client_StartClient(string ipAddress, ushort port, string password = null)
	{
		Logger.Info($"Starting client {ipAddress}:{port}");
		Connection connection = new Connection
		{
			EndPoint = new EndPoint(ipAddress, port),
			Password = password
		};
		if (NetworkManager.Singleton.IsClient)
		{
			pendingConnection = connection;
			Client_Disconnect();
		}
		else
		{
			StartJoin(connection);
		}
	}

	private void StartJoin(Connection connection)
	{
		pendingConnection = null;
		GlobalStateManager.ConnectionState = new ConnectionState
		{
			Connection = connection,
			Phase = ConnectionPhase.RequestingTicket
		};
		joinTicketRequester.Request(connection.EndPoint);
	}

	private void ConnectWithJoinTicket(string joinTicket)
	{
		SetLocalPlayerConnectionData(joinTicket);
		ConnectClient();
	}

	private void RejectJoinWithoutTicket(string message)
	{
		RejectJoin(ConnectionRejectionCode.Unknown, message);
	}

	private void RejectJoin(ConnectionRejectionCode code, string message = null)
	{
		Logger.Info("Join rejected: " + ConnectionUtils.GetConnectionRejectionMessage(code, message));
		MarkDisconnected();
		EventManager.Trigger(new ConnectionRejected(new ConnectionRejection
		{
			code = code,
			message = message
		}));
	}

	private void SetLocalPlayerConnectionData(string joinTicket)
	{
		string s = JsonSerializer.Serialize(ConnectionData.CreateForLocalPlayer(GlobalStateManager.ConnectionState.Connection.Password, joinTicket));
		NetworkManager.Singleton.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(s);
	}

	private void ConnectClient()
	{
		EndPoint endPoint = GlobalStateManager.ConnectionState.Connection.EndPoint;
		UnityTransport.SetConnectionData(endPoint.ipAddress, endPoint.port);
		if (!NetworkManager.Singleton.StartClient())
		{
			RejectJoin(ConnectionRejectionCode.Unreachable);
		}
	}

	private void Client_OnClientStarted()
	{
		clientStop = default(ClientStop);
		EventManager.Trigger<ClientStarted>();
	}

	private void Client_OnClientDisconnect(ulong clientId)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			clientStop = clientStop with
			{
				DisconnectEvent = NetworkManager.Singleton.DisconnectEvent,
				TransportMessage = UnityTransport.DisconnectEventMessage,
				Reason = NetworkManager.Singleton.DisconnectReason
			};
		}
	}

	private void Client_OnClientStopped(bool wasHost)
	{
		clientStop = clientStop with
		{
			Reason = (clientStop.Reason ?? NetworkManager.Singleton.DisconnectReason)
		};
		StartCoroutine(DelayedOnClientStopped(wasHost));
	}

	private IEnumerator DelayedOnClientStopped(bool wasHost)
	{
		yield return new WaitForEndOfFrame();
		EventManager.Trigger(new ClientStopped(wasHost));
	}

	public void Client_Disconnect()
	{
		if (NetworkManager.Singleton.IsClient)
		{
			clientStop = clientStop with
			{
				IsDisconnectRequested = true
			};
			Logger.Info($"Puck ({ApplicationManager.Version}) network shutdown");
			NetworkManager.Singleton.Shutdown(discardMessageQueue: true);
		}
	}

	private void OnServerJoinRequested(ServerJoinRequested message)
	{
		Client_StartClient(message.IpAddress, message.Port, message.Password);
	}

	private void OnDisconnectRequested(DisconnectRequested message)
	{
		pendingConnection = null;
		if (joinTicketRequester.IsRequesting)
		{
			RejectJoin(ConnectionRejectionCode.Cancelled);
		}
		else
		{
			Client_Disconnect();
		}
	}

	private void OnDebugChanged(DebugChanged message)
	{
		NetworkManager.Singleton.NetworkConfig.NetworkProfilingMetrics = IsUsingProfilingMetrics(message.NewValue);
	}

	private void OnReconnectRequested(ReconnectRequested message)
	{
		if (lastConnection != null)
		{
			Client_StartClient(lastConnection.EndPoint.ipAddress, lastConnection.EndPoint.port, message.Password ?? lastConnection.Password);
		}
	}

	private void OnServerConnectionRejected(ServerConnectionRejected message)
	{
		ConnectionApproval connectionApproval = message.ConnectionApproval;
		if (connectionApproval.IsHost)
		{
			clientStop = clientStop with
			{
				Reason = connectionApproval.Response.Reason
			};
			Client_Disconnect();
			HandleConnectionRejection();
		}
	}

	private void OnClientStarted(ClientStarted message)
	{
		SetConnectionPhase(ConnectionPhase.Connecting);
	}

	private void OnClientSceneSynchronizeStarted(ClientSceneSynchronizeStarted message)
	{
		SetConnectionPhase(ConnectionPhase.Synchronizing);
	}

	private void OnClientConnected(ClientConnected message)
	{
		SetConnectionPhase(ConnectionPhase.Connected);
	}

	private void OnClientStopped(ClientStopped message)
	{
		ConnectionPhase phase = GlobalStateManager.ConnectionState.Phase;
		if (ClientStopInterpreter.IsSessionEnd(phase, clientStop))
		{
			HandleDisconnection();
		}
		else if (phase == ConnectionPhase.Connecting || phase == ConnectionPhase.Synchronizing)
		{
			HandleConnectionRejection();
		}
		if (pendingConnection != null)
		{
			Client_StartClient(pendingConnection.EndPoint.ipAddress, pendingConnection.EndPoint.port, pendingConnection.Password);
		}
	}

	private void SetConnectionPhase(ConnectionPhase phase)
	{
		GlobalStateManager.ConnectionState = GlobalStateManager.ConnectionState with
		{
			Phase = phase
		};
	}

	private void HandleConnectionRejection()
	{
		ConnectionRejection connectionRejection = ClientStopInterpreter.InterpretRejection(clientStop, GlobalStateManager.ConnectionState.Phase == ConnectionPhase.Synchronizing);
		Logger.Info($"Connection rejected: {connectionRejection.code} " + $"(phase {GlobalStateManager.ConnectionState.Phase}, transport {connectionRejection.disconnectEvent})");
		MarkDisconnected();
		EventManager.Trigger(new ConnectionRejected(connectionRejection));
	}

	private void HandleDisconnection()
	{
		Disconnection disconnection = ClientStopInterpreter.InterpretDisconnection(clientStop);
		MarkDisconnected();
		EventManager.Trigger(new Disconnected(disconnection));
	}

	private void MarkDisconnected()
	{
		joinTicketRequester.Cancel();
		lastConnection = GlobalStateManager.ConnectionState.Connection;
		GlobalStateManager.ConnectionState = new ConnectionState
		{
			Phase = ConnectionPhase.Disconnected
		};
	}

	private static bool IsUsingProfilingMetrics(DebugMode debugMode)
	{
		if (debugMode != DebugMode.Off)
		{
			return !ApplicationManager.IsDedicatedGameServer;
		}
		return false;
	}
}
