using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[RequireComponent(typeof(DeploymentManager))]
[RequireComponent(typeof(ConnectionApprovalManager))]
[RequireComponent(typeof(TimeoutManager))]
[RequireComponent(typeof(BanManager))]
[RequireComponent(typeof(AdminManager))]
public class ServerManager : NetworkBehaviourSingleton<ServerManager>
{
	private readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ServerManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger uPnPLogger = new Logger("uPnPHelper");

	[HideInInspector]
	public UnityTransport UnityTransport;

	[HideInInspector]
	public DeploymentManager DeploymentManager;

	[HideInInspector]
	public ConnectionApprovalManager ConnectionApprovalManager;

	[HideInInspector]
	public TimeoutManager TimeoutManager;

	[HideInInspector]
	public BanManager BanManager;

	[HideInInspector]
	public AdminManager AdminManager;

	[HideInInspector]
	public WhitelistManager WhitelistManager;

	private readonly NetworkVariable<Server> Server = new NetworkVariable<Server>();

	[NonSerialized]
	public TCPServer TcpServer;

	[HideInInspector]
	public string IpAddress;

	[NonSerialized]
	public ServerConfig ServerConfig;

	private string trustKey;

	private readonly Backoff authenticationRetry = new Backoff();

	public ushort PublicPort
	{
		get
		{
			if (!DeploymentManager.IsDeployment)
			{
				return ServerConfig.port;
			}
			return DeploymentManager.DeploymentPort;
		}
	}

	public ushort BindPort
	{
		get
		{
			if (!DeploymentManager.BindsDeploymentPort)
			{
				return ServerConfig.port;
			}
			return DeploymentManager.DeploymentPort;
		}
	}

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<ClientConnectedToServer>(OnClientConnectedToServer);
		eventListener.Subscribe<BackendConnected>(OnBackendConnected);
		eventListener.Subscribe<ServerKickPlayerReceived>(OnServerKickPlayerReceived);
		eventListener.Subscribe<ServerMutePlayerReceived>(OnServerMutePlayerReceived);
		eventListener.Subscribe<ServerUnmutePlayerReceived>(OnServerUnmutePlayerReceived);
		eventListener.Subscribe<ServerTerminateReceived>(OnServerTerminateReceived);
		eventListener.Subscribe<ServerTerminationRequested>(OnServerTerminationRequested);
		eventListener.Subscribe<ClientDisconnectedFromServer>(OnClientDisconnectedFromServer);
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		eventListener.Subscribe<ApplicationDiagnosticsSampled>(OnApplicationDiagnosticsSampled);
		eventListener.Subscribe<ServerNetworkDiagnostics>(OnServerNetworkDiagnostics);
		eventListener.Subscribe<ServerObjectSynchronizationDiagnostics>(OnServerObjectSynchronizationDiagnostics);
		eventListener.Subscribe<ServerAuthenticationPhaseChanged>(OnServerAuthenticationPhaseChanged);
		eventListener.Subscribe<ServerAuthenticationRefused>(OnServerAuthenticationRefused);
		eventListener.Subscribe<ServerDataChanged>(OnServerDataChanged);
		eventListener.Subscribe<ServerHostRequested>(OnServerHostRequested);
		eventListener.Subscribe<SelfHostedServerRequested>(OnSelfHostedServerRequested);
		eventListener.Subscribe<PracticeHostRequested>(OnPracticeHostRequested);
		eventListener.Subscribe<TutorialHostRequested>(OnTutorialHostRequested);
		if (ApplicationManager.IsDedicatedGameServer)
		{
			LoadConfig("./server_config.json", "--serverConfigPath", "--serverConfig", "PUCK_SERVER_CONFIG");
		}
		trustKey = Environment.GetEnvironmentVariable("PUCK_TRUST_KEY") ?? CommandLineUtils.GetCommandLineArgument("--trustKey");
		DeploymentManager = GetComponent<DeploymentManager>();
		ConnectionApprovalManager = GetComponent<ConnectionApprovalManager>();
		TimeoutManager = GetComponent<TimeoutManager>();
		BanManager = GetComponent<BanManager>();
		AdminManager = GetComponent<AdminManager>();
		WhitelistManager = GetComponent<WhitelistManager>();
		uPnPHelper.DebugMode = true;
		uPnPHelper.LogErrors = true;
		NetworkVariable<Server> server = Server;
		server.OnValueChanged = (NetworkVariable<Server>.OnValueChangedDelegate)Delegate.Combine(server.OnValueChanged, new NetworkVariable<Server>.OnValueChangedDelegate(OnServerValueChanged));
	}

	private void Start()
	{
		UnityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();
		NetworkManager.Singleton.OnServerStarted += Server_OnServerStarted;
		NetworkManager.Singleton.OnServerStopped += Server_OnServerStopped;
		NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
		NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
		NetworkManager.Singleton.OnTransportFailure += OnTransportFailure;
	}

	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		Server.Reset();
		base.OnNetworkPreSpawn(ref networkManager);
	}

	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	public override void OnNetworkDespawn()
	{
		GlobalStateManager.ResetServer();
		base.OnNetworkDespawn();
	}

	public override void OnDestroy()
	{
		if (NetworkManager.Singleton != null)
		{
			NetworkManager.Singleton.OnServerStarted -= Server_OnServerStarted;
			NetworkManager.Singleton.OnServerStopped -= Server_OnServerStopped;
			NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
			NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
			NetworkManager.Singleton.OnTransportFailure -= OnTransportFailure;
		}
		uPnPHelper.CloseAll();
		PrintUPnPLogs();
		eventListener.Dispose();
		base.OnDestroy();
	}

	private void ProcessInitialNetworkVariableValues()
	{
		GlobalStateManager.Server = Server.Value;
	}

	private void LoadConfig(string defaultFilePath, string filePathCliArgument = null, string cliArgument = null, string envVariable = null)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(envVariable);
		string commandLineArgument = CommandLineUtils.GetCommandLineArgument(cliArgument);
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			Logger.Info("Deserializing server config from environment variable (" + envVariable + ")");
			ServerConfig = ConfigUtils.LoadConfigFromSerializedString<ServerConfig>(environmentVariable, "environment variable " + envVariable);
		}
		else if (!string.IsNullOrEmpty(commandLineArgument))
		{
			Logger.Info("Deserializing server config from CLI argument (" + cliArgument + ")");
			ServerConfig = ConfigUtils.LoadConfigFromSerializedString<ServerConfig>(commandLineArgument, "CLI argument " + cliArgument);
		}
		else
		{
			string text = CommandLineUtils.GetCommandLineArgument(filePathCliArgument) ?? defaultFilePath;
			Logger.Info("Deserializing server config from file (" + text + ")");
			ServerConfig = ConfigUtils.LoadConfigFromFile<ServerConfig>(text);
		}
		if (ServerConfig == null)
		{
			Logger.Error("Server config is invalid (see the error above), refusing to start");
			Application.Quit(1);
		}
	}

	private bool StartListener(ushort port, bool forwardPorts = false)
	{
		if (NetworkManager.Singleton.IsListening)
		{
			Logger.Error($"Failed to start server on port {port}, the network is already listening");
			EventManager.Trigger(new ServerStartFailed(port));
			return false;
		}
		Logger.Info("Puck " + ApplicationManager.VersionName);
		if (forwardPorts)
		{
			StartPortForwarding(port);
		}
		UnityTransport.SetConnectionData(forceOverrideCommandLineArgs: true, "0.0.0.0", port);
		Logger.Info(string.Format("Started UDP listener on {0}:{1}", "0.0.0.0", port));
		return true;
	}

	private void StartHost(ushort port, string name, int maxPlayers, string password, bool isPublic, bool useVoip, bool forwardPorts = false, string gameMode = "public")
	{
		if (!StartListener(port, forwardPorts))
		{
			return;
		}
		ServerConfig = new ServerConfig
		{
			port = port,
			name = name,
			maxPlayers = maxPlayers,
			password = password,
			isPublic = isPublic,
			useVoip = useVoip,
			gameMode = gameMode
		};
		if (GlobalStateManager.PlayerState.PlayerData == null)
		{
			HandleStartFailure();
			return;
		}
		SetLocalPlayerConnectionData();
		if (!NetworkManager.Singleton.StartHost())
		{
			HandleStartFailure();
		}
		else
		{
			Authenticate();
		}
	}

	private void SetLocalPlayerConnectionData()
	{
		string s = JsonSerializer.Serialize(ConnectionData.CreateForLocalPlayer(ServerConfig.password, null));
		NetworkManager.Singleton.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(s);
	}

	private void StartServer(ushort port, bool forwardPorts = false)
	{
		if (StartListener(port, forwardPorts))
		{
			if (!NetworkManager.Singleton.StartServer())
			{
				HandleStartFailure();
			}
			else
			{
				Authenticate();
			}
		}
	}

	private void HandleStartFailure()
	{
		Logger.Error($"Failed to start server on port {ServerConfig.port}");
		StopPortForwarding();
		Unauthenticate();
		EventManager.Trigger(new ServerStartFailed(ServerConfig.port));
	}

	private void StartPortForwarding(ushort port)
	{
		Logger.Info($"Starting uPnP port forwarding for TCP & UDP port {port}");
		uPnPHelper.Start(uPnPHelper.Protocol.UDP, port, 0, "Puck");
		PrintUPnPLogs();
		uPnPHelper.Start(uPnPHelper.Protocol.TCP, port, 0, "Puck");
		PrintUPnPLogs();
	}

	private void StopPortForwarding()
	{
		Logger.Info("Stopping uPnP port forwarding");
		uPnPHelper.CloseAll();
		PrintUPnPLogs();
	}

	private static void PrintUPnPLogs()
	{
		if (uPnPHelper.DebugMode)
		{
			List<string> debugMessageArray = uPnPHelper.GetDebugMessageArray();
			foreach (string item in debugMessageArray.ToList())
			{
				uPnPLogger.Info(item ?? "");
			}
			debugMessageArray.Clear();
		}
		List<string> errorMessageArray = uPnPHelper.GetErrorMessageArray();
		foreach (string item2 in errorMessageArray.ToList())
		{
			uPnPLogger.Error(item2 ?? "");
		}
		errorMessageArray.Clear();
	}

	private void Authenticate()
	{
		EventManager.Trigger(new ServerAuthenticationRequested(PublicPort, ServerConfig.isPublic, DeploymentManager.DeploymentId, trustKey));
	}

	private void Unauthenticate()
	{
		EventManager.Trigger<ServerUnauthenticationRequested>();
	}

	private void ScheduleAuthenticationRetry()
	{
		BackoffDelays delays = ServerHostingTimings.Current.AuthenticationRetry;
		Logger.Info($"Retrying server registration in {authenticationRetry.GetNextDelaySeconds(delays)} s");
		authenticationRetry.Run(RetryAuthentication, delays);
	}

	private void RetryAuthentication()
	{
		if (NetworkManager.Singleton.IsServer && GlobalStateManager.ServerState.AuthenticationPhase == AuthenticationPhase.None)
		{
			Authenticate();
		}
	}

	private void OnServerValueChanged(Server oldServer, Server newServer)
	{
		GlobalStateManager.Server = newServer;
	}

	private void StartTcpServer(ushort port)
	{
		TcpServer = new TCPServer(port);
		TcpServer.OnMessageReceived += delegate(string ipPort, string message)
		{
			try
			{
				if (JsonSerializer.Deserialize<TCPServerMessage>(message).type == TCPServerMessageType.PreviewRequest)
				{
					JsonSerializer.Deserialize<TCPServerPreviewRequest>(message);
					string message2 = JsonSerializer.Serialize(new TCPServerPreviewResponse
					{
						name = ServerConfig.name,
						players = NetworkManager.Singleton.ConnectedClientsList.Count,
						maxPlayers = ServerConfig.maxPlayers,
						isPasswordProtected = !string.IsNullOrEmpty(ServerConfig.password),
						clientRequiredModIds = ServerConfig.ClientRequiredModIds
					});
					TcpServer.SendMessageAsync(ipPort, message2);
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error parsing message from " + ipPort + ": " + ex.Message);
			}
		};
		TcpServer.StartAsync();
	}

	private void StopTcpServer()
	{
		TcpServer.StopAsync();
		TcpServer = null;
	}

	private void Server_OnServerStarted()
	{
		EventManager.Trigger(new ServerStarted(ServerConfig));
	}

	private void Server_OnServerStopped(bool wasHost)
	{
		EventManager.Trigger(new ServerStopped(wasHost));
		Unauthenticate();
	}

	private void OnClientConnected(ulong clientId)
	{
		if (NetworkManager.Singleton.LocalClientId == clientId)
		{
			EventManager.Trigger<ClientConnected>();
		}
		if (NetworkManager.Singleton.IsServer)
		{
			EventManager.Trigger(new ClientConnectedToServer(clientId));
		}
	}

	private void OnClientDisconnected(ulong clientId)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			EventManager.Trigger(new ClientDisconnectedFromServer(clientId));
		}
		if (NetworkManager.Singleton.LocalClientId == clientId)
		{
			EventManager.Trigger<ClientDisconnected>();
		}
	}

	private void OnTransportFailure()
	{
		EventManager.Trigger<TransportFailure>();
	}

	public void Server_KickPlayer(Player player, DisconnectionCode disconnectionCode = DisconnectionCode.Kicked, string message = null, bool applyTimeout = true)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (player.IsBot)
		{
			BotManager.Server_DespawnBot(player);
			return;
		}
		string steamId = player.SteamId;
		if (player.OwnerClientId == 0L)
		{
			NetworkManager.Singleton.Shutdown(discardMessageQueue: true);
			return;
		}
		if (applyTimeout)
		{
			TimeoutManager.AddSteamIdTimeout(steamId, ServerHostingTimings.Current.KickTimeoutSeconds);
		}
		string reason = JsonSerializer.Serialize(new Disconnection
		{
			code = disconnectionCode,
			message = message
		});
		NetworkManager.Singleton.DisconnectClient(player.OwnerClientId, reason);
	}

	public void Server_BanPlayer(Player player)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			if (!player.IsBot)
			{
				Server_BanSteamId(player.SteamId);
			}
			Server_KickPlayer(player, DisconnectionCode.Banned, null, applyTimeout: false);
		}
	}

	public void Server_BanSteamId(string steamId)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			BanManager.AddBannedSteamId(steamId);
		}
	}

	public void Server_UnbanSteamId(string steamId)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			BanManager.RemoveBannedSteamId(steamId);
		}
	}

	public bool Server_IsSteamIdBanned(string steamId)
	{
		return BanManager.IsSteamIdBanned(steamId);
	}

	private void OnClientConnectedToServer(ClientConnectedToServer message)
	{
		Logger.Info($"Client connected ({message.ClientId}) {NetworkManager.Singleton.ConnectedClientsList.Count}/{ServerConfig.maxPlayers}");
	}

	private void OnClientDisconnectedFromServer(ClientDisconnectedFromServer message)
	{
		Logger.Info($"Client disconnected ({message.ClientId}) {NetworkManager.Singleton.ConnectedClientsList.Count}/{ServerConfig.maxPlayers}");
	}

	private void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		SetServerAuthenticationPhase(message.NewAuthenticationPhase);
		if (message.NewAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			authenticationRetry.Reset();
		}
		if (IsRegistrationFailed(message) && NetworkManager.Singleton.IsHost && !ServerReadinessManager.IsOpen)
		{
			AbandonHostStart();
		}
	}

	private static bool IsRegistrationFailed(ServerAuthenticationPhaseChanged message)
	{
		if (message.OldAuthenticationPhase == AuthenticationPhase.Authenticating)
		{
			return message.NewAuthenticationPhase != AuthenticationPhase.Authenticated;
		}
		return false;
	}

	private void OnServerAuthenticationRefused(ServerAuthenticationRefused message)
	{
		Logger.Error("Backend refused server registration: " + message.Reason);
		if (ApplicationManager.IsDedicatedGameServer)
		{
			EventManager.Trigger<ServerTerminationRequested>();
		}
		else if (ServerReadinessManager.IsOpen && GlobalStateManager.ServerState.AuthenticationPhase == AuthenticationPhase.None)
		{
			ScheduleAuthenticationRetry();
		}
	}

	private void AbandonHostStart()
	{
		HandleStartFailure();
		NetworkManager.Singleton.Shutdown();
	}

	private void OnServerDataChanged(ServerDataChanged message)
	{
		SetServerTrust(message.NewServerData?.isTrusted ?? false);
		string text = message.NewServerData?.ipAddress;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (text.Length > FixedString32Bytes.UTF8MaxLengthInBytes)
		{
			Logger.Warning("Server IP address " + text + " is too long to replicate");
			return;
		}
		IpAddress = text;
		if (NetworkManager.Singleton.IsServer)
		{
			Server value = Server.Value;
			value.IpAddress = text;
			Server.Value = value;
		}
	}

	private void SetServerAuthenticationPhase(AuthenticationPhase authenticationPhase)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Server value = Server.Value;
			value.AuthenticationPhase = authenticationPhase;
			Server.Value = value;
		}
	}

	private void SetServerTrust(bool isTrusted)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Server value = Server.Value;
			value.IsTrusted = isTrusted;
			Server.Value = value;
		}
	}

	private void OnServerStarted(ServerStarted message)
	{
		Server.Value = new Server
		{
			IpAddress = IpAddress,
			Port = PublicPort,
			Name = ServerConfig.name,
			MaxPlayers = ServerConfig.maxPlayers,
			FrameRate = ServerConfig.tickRate,
			UseVoip = ServerConfig.useVoip,
			GameMode = ServerConfig.gameMode,
			AuthenticationPhase = GlobalStateManager.ServerState.AuthenticationPhase,
			IsTrusted = (GlobalStateManager.ServerState.ServerData?.isTrusted ?? false)
		};
		StartTcpServer(BindPort);
	}

	private void OnServerStopped(ServerStopped message)
	{
		StopTcpServer();
		StopPortForwarding();
		authenticationRetry.Reset();
	}

	private void OnApplicationDiagnosticsSampled(ApplicationDiagnosticsSampled message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			Logger.Info(ApplicationDiagnostics.DescribeHeader() + "\n" + message.ApplicationDiagnostics.Describe());
		}
	}

	private void OnServerNetworkDiagnostics(ServerNetworkDiagnostics message)
	{
		Logger.Info(NetworkDiagnostics.DescribeHeader() + "\n" + message.NetworkDiagnostics.Describe());
	}

	private void OnServerObjectSynchronizationDiagnostics(ServerObjectSynchronizationDiagnostics message)
	{
		SynchronizedObjectServerDiagnosticsData diagnosticsData = message.DiagnosticsData;
		StringBuilder stringBuilder = new StringBuilder(diagnosticsData.DescribeHeader());
		SynchronizedObjectPlayerDiagnosticsData[] players = diagnosticsData.Players;
		foreach (SynchronizedObjectPlayerDiagnosticsData synchronizedObjectPlayerDiagnosticsData in players)
		{
			stringBuilder.Append('\n').Append(synchronizedObjectPlayerDiagnosticsData.Describe());
		}
		Logger.Info(stringBuilder.ToString());
	}

	private void OnServerHostRequested(ServerHostRequested message)
	{
		string password = message.Password;
		StartHost(message.Port, "MY PUCK SERVER", 12, password, isPublic: true, useVoip: true, forwardPorts: true, message.GameMode ?? "public");
	}

	private void OnSelfHostedServerRequested(SelfHostedServerRequested message)
	{
		StartHost((ushort)message.Port, message.Name, message.MaxPlayers, message.Password, isPublic: true, message.UseVoip, forwardPorts: true);
	}

	private void OnPracticeHostRequested(PracticeHostRequested message)
	{
		StartLocalHost("PRACTICE", "practice");
	}

	private void OnTutorialHostRequested(TutorialHostRequested message)
	{
		StartLocalHost("TUTORIAL", "tutorial");
	}

	private void StartLocalHost(string name, string gameMode)
	{
		StartHost(30609, name, 1, null, isPublic: false, useVoip: false, forwardPorts: false, gameMode);
	}

	private void OnBackendConnected(BackendConnected message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Authenticate();
		}
		else if (ApplicationManager.IsDedicatedGameServer)
		{
			StartServer(BindPort, forwardPorts: true);
		}
	}

	private void OnServerKickPlayerReceived(ServerKickPlayerReceived message)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(message.Message.steamId);
		if ((bool)playerBySteamId)
		{
			Server_KickPlayer(playerBySteamId, DisconnectionCode.Kicked, null, applyTimeout: false);
		}
	}

	private void OnServerMutePlayerReceived(ServerMutePlayerReceived message)
	{
		Server_SetIsPlayerMuted(message.Message.steamId, isMuted: true);
	}

	private void OnServerUnmutePlayerReceived(ServerUnmutePlayerReceived message)
	{
		Server_SetIsPlayerMuted(message.Message.steamId, isMuted: false);
	}

	private static void Server_SetIsPlayerMuted(string steamId, bool isMuted)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(steamId);
		if ((bool)playerBySteamId)
		{
			playerBySteamId.Server_SetIsMuted(isMuted);
		}
	}

	private void OnServerTerminateReceived(ServerTerminateReceived message)
	{
		Logger.Info("Backend requested termination");
		EventManager.Trigger<ServerTerminationRequested>();
	}

	private void OnServerTerminationRequested(ServerTerminationRequested message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			Logger.Info("Terminating dedicated server");
			EventManager.Trigger<GameExitRequested>();
		}
		else if (NetworkManager.Singleton.IsServer)
		{
			Logger.Info("Terminating client host");
			EventManager.Trigger<DisconnectRequested>();
		}
	}

	protected override void __initializeVariables()
	{
		if (Server == null)
		{
			throw new Exception("ServerManager.Server cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		Server.Initialize(this);
		__nameNetworkVariable(Server, "Server");
		NetworkVariableFields.Add(Server);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "ServerManager";
	}
}
