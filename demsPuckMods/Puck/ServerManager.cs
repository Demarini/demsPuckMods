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

// Token: 0x02000438 RID: 1080
[RequireComponent(typeof(DeploymentManager))]
[RequireComponent(typeof(ConnectionApprovalManager))]
[RequireComponent(typeof(TimeoutManager))]
[RequireComponent(typeof(BanManager))]
[RequireComponent(typeof(AdminManager))]
public class ServerManager : NetworkBehaviourSingleton<ServerManager>
{
	// Token: 0x170005CC RID: 1484
	// (get) Token: 0x0600253C RID: 9532 RVA: 0x0006629D File Offset: 0x0006449D
	public ushort PublicPort
	{
		get
		{
			if (!this.DeploymentManager.IsDeployment)
			{
				return this.ServerConfig.port;
			}
			return this.DeploymentManager.DeploymentPort;
		}
	}

	// Token: 0x170005CD RID: 1485
	// (get) Token: 0x0600253D RID: 9533 RVA: 0x000662C3 File Offset: 0x000644C3
	public ushort BindPort
	{
		get
		{
			if (!this.DeploymentManager.BindsDeploymentPort)
			{
				return this.ServerConfig.port;
			}
			return this.DeploymentManager.DeploymentPort;
		}
	}

	// Token: 0x0600253E RID: 9534 RVA: 0x000662EC File Offset: 0x000644EC
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<ClientConnectedToServer>(new Action<ClientConnectedToServer>(this.OnClientConnectedToServer));
		this.eventListener.Subscribe<BackendConnected>(new Action<BackendConnected>(this.OnBackendConnected));
		this.eventListener.Subscribe<ServerKickPlayerReceived>(new Action<ServerKickPlayerReceived>(this.OnServerKickPlayerReceived));
		this.eventListener.Subscribe<ServerMutePlayerReceived>(new Action<ServerMutePlayerReceived>(this.OnServerMutePlayerReceived));
		this.eventListener.Subscribe<ServerUnmutePlayerReceived>(new Action<ServerUnmutePlayerReceived>(this.OnServerUnmutePlayerReceived));
		this.eventListener.Subscribe<ServerTerminateReceived>(new Action<ServerTerminateReceived>(this.OnServerTerminateReceived));
		this.eventListener.Subscribe<ServerTerminationRequested>(new Action<ServerTerminationRequested>(this.OnServerTerminationRequested));
		this.eventListener.Subscribe<ClientDisconnectedFromServer>(new Action<ClientDisconnectedFromServer>(this.OnClientDisconnectedFromServer));
		this.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(this.OnServerStarted));
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
		this.eventListener.Subscribe<ApplicationDiagnosticsSampled>(new Action<ApplicationDiagnosticsSampled>(this.OnApplicationDiagnosticsSampled));
		this.eventListener.Subscribe<ServerNetworkDiagnostics>(new Action<ServerNetworkDiagnostics>(this.OnServerNetworkDiagnostics));
		this.eventListener.Subscribe<ServerObjectSynchronizationDiagnostics>(new Action<ServerObjectSynchronizationDiagnostics>(this.OnServerObjectSynchronizationDiagnostics));
		this.eventListener.Subscribe<ServerAuthenticationPhaseChanged>(new Action<ServerAuthenticationPhaseChanged>(this.OnServerAuthenticationPhaseChanged));
		this.eventListener.Subscribe<ServerAuthenticationRefused>(new Action<ServerAuthenticationRefused>(this.OnServerAuthenticationRefused));
		this.eventListener.Subscribe<ServerDataChanged>(new Action<ServerDataChanged>(this.OnServerDataChanged));
		this.eventListener.Subscribe<ServerHostRequested>(new Action<ServerHostRequested>(this.OnServerHostRequested));
		this.eventListener.Subscribe<SelfHostedServerRequested>(new Action<SelfHostedServerRequested>(this.OnSelfHostedServerRequested));
		this.eventListener.Subscribe<PracticeHostRequested>(new Action<PracticeHostRequested>(this.OnPracticeHostRequested));
		this.eventListener.Subscribe<TutorialHostRequested>(new Action<TutorialHostRequested>(this.OnTutorialHostRequested));
		if (ApplicationManager.IsDedicatedGameServer)
		{
			this.LoadConfig("./server_config.json", "--serverConfigPath", "--serverConfig", "PUCK_SERVER_CONFIG");
		}
		this.trustKey = (Environment.GetEnvironmentVariable("PUCK_TRUST_KEY") ?? CommandLineUtils.GetCommandLineArgument("--trustKey", null));
		this.DeploymentManager = base.GetComponent<DeploymentManager>();
		this.ConnectionApprovalManager = base.GetComponent<ConnectionApprovalManager>();
		this.TimeoutManager = base.GetComponent<TimeoutManager>();
		this.BanManager = base.GetComponent<BanManager>();
		this.AdminManager = base.GetComponent<AdminManager>();
		this.WhitelistManager = base.GetComponent<WhitelistManager>();
		uPnPHelper.DebugMode = true;
		uPnPHelper.LogErrors = true;
		NetworkVariable<Server> server = this.Server;
		server.OnValueChanged = (NetworkVariable<Server>.OnValueChangedDelegate)Delegate.Combine(server.OnValueChanged, new NetworkVariable<Server>.OnValueChangedDelegate(this.OnServerValueChanged));
	}

	// Token: 0x0600253F RID: 9535 RVA: 0x00066588 File Offset: 0x00064788
	private void Start()
	{
		this.UnityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();
		NetworkManager.Singleton.OnServerStarted += this.Server_OnServerStarted;
		NetworkManager.Singleton.OnServerStopped += this.Server_OnServerStopped;
		NetworkManager.Singleton.OnClientConnectedCallback += this.OnClientConnected;
		NetworkManager.Singleton.OnClientDisconnectCallback += this.OnClientDisconnected;
		NetworkManager.Singleton.OnTransportFailure += this.OnTransportFailure;
	}

	// Token: 0x06002540 RID: 9536 RVA: 0x00066614 File Offset: 0x00064814
	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		this.Server.Reset(default(Server));
		base.OnNetworkPreSpawn(ref networkManager);
	}

	// Token: 0x06002541 RID: 9537 RVA: 0x0006663C File Offset: 0x0006483C
	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06002542 RID: 9538 RVA: 0x00066662 File Offset: 0x00064862
	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x06002543 RID: 9539 RVA: 0x0006667C File Offset: 0x0006487C
	public override void OnNetworkDespawn()
	{
		GlobalStateManager.ResetServer();
		base.OnNetworkDespawn();
	}

	// Token: 0x06002544 RID: 9540 RVA: 0x0006668C File Offset: 0x0006488C
	public override void OnDestroy()
	{
		if (NetworkManager.Singleton != null)
		{
			NetworkManager.Singleton.OnServerStarted -= this.Server_OnServerStarted;
			NetworkManager.Singleton.OnServerStopped -= this.Server_OnServerStopped;
			NetworkManager.Singleton.OnClientConnectedCallback -= this.OnClientConnected;
			NetworkManager.Singleton.OnClientDisconnectCallback -= this.OnClientDisconnected;
			NetworkManager.Singleton.OnTransportFailure -= this.OnTransportFailure;
		}
		uPnPHelper.CloseAll();
		ServerManager.PrintUPnPLogs();
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06002545 RID: 9541 RVA: 0x0006672F File Offset: 0x0006492F
	private void ProcessInitialNetworkVariableValues()
	{
		GlobalStateManager.Server = this.Server.Value;
	}

	// Token: 0x06002546 RID: 9542 RVA: 0x00066744 File Offset: 0x00064944
	private void LoadConfig(string defaultFilePath, string filePathCliArgument = null, string cliArgument = null, string envVariable = null)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(envVariable);
		string commandLineArgument = CommandLineUtils.GetCommandLineArgument(cliArgument, null);
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			ServerManager.Logger.Info("Deserializing server config from environment variable (" + envVariable + ")");
			this.ServerConfig = ConfigUtils.LoadConfigFromSerializedString<ServerConfig>(environmentVariable, "environment variable " + envVariable);
		}
		else if (!string.IsNullOrEmpty(commandLineArgument))
		{
			ServerManager.Logger.Info("Deserializing server config from CLI argument (" + cliArgument + ")");
			this.ServerConfig = ConfigUtils.LoadConfigFromSerializedString<ServerConfig>(commandLineArgument, "CLI argument " + cliArgument);
		}
		else
		{
			string text = CommandLineUtils.GetCommandLineArgument(filePathCliArgument, null) ?? defaultFilePath;
			ServerManager.Logger.Info("Deserializing server config from file (" + text + ")");
			this.ServerConfig = ConfigUtils.LoadConfigFromFile<ServerConfig>(text, true, true);
		}
		if (this.ServerConfig == null)
		{
			ServerManager.Logger.Error("Server config is invalid (see the error above), refusing to start");
			Application.Quit(1);
		}
	}

	// Token: 0x06002547 RID: 9543 RVA: 0x0006682C File Offset: 0x00064A2C
	private bool StartListener(ushort port, bool forwardPorts = false)
	{
		if (NetworkManager.Singleton.IsListening)
		{
			ServerManager.Logger.Error(string.Format("Failed to start server on port {0}, the network is already listening", port));
			EventManager.Trigger<ServerStartFailed>(new ServerStartFailed(port));
			return false;
		}
		ServerManager.Logger.Info("Puck " + ApplicationManager.VersionName);
		if (forwardPorts)
		{
			this.StartPortForwarding(port);
		}
		this.UnityTransport.SetConnectionData(true, "0.0.0.0", port, null);
		ServerManager.Logger.Info(string.Format("Started UDP listener on {0}:{1}", "0.0.0.0", port));
		return true;
	}

	// Token: 0x06002548 RID: 9544 RVA: 0x000668C4 File Offset: 0x00064AC4
	private void StartHost(ushort port, string name, int maxPlayers, string password, bool isPublic, bool useVoip, bool forwardPorts = false, string gameMode = "public")
	{
		if (!this.StartListener(port, forwardPorts))
		{
			return;
		}
		this.ServerConfig = new ServerConfig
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
			this.HandleStartFailure();
			return;
		}
		this.SetLocalPlayerConnectionData();
		if (!NetworkManager.Singleton.StartHost())
		{
			this.HandleStartFailure();
			return;
		}
		this.Authenticate();
	}

	// Token: 0x06002549 RID: 9545 RVA: 0x00066954 File Offset: 0x00064B54
	private void SetLocalPlayerConnectionData()
	{
		string s = JsonSerializer.Serialize<ConnectionData>(ConnectionData.CreateForLocalPlayer(this.ServerConfig.password, null), null);
		NetworkManager.Singleton.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(s);
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x00066993 File Offset: 0x00064B93
	private void StartServer(ushort port, bool forwardPorts = false)
	{
		if (!this.StartListener(port, forwardPorts))
		{
			return;
		}
		if (!NetworkManager.Singleton.StartServer())
		{
			this.HandleStartFailure();
			return;
		}
		this.Authenticate();
	}

	// Token: 0x0600254B RID: 9547 RVA: 0x000669BC File Offset: 0x00064BBC
	private void HandleStartFailure()
	{
		ServerManager.Logger.Error(string.Format("Failed to start server on port {0}", this.ServerConfig.port));
		this.StopPortForwarding();
		this.Unauthenticate();
		EventManager.Trigger<ServerStartFailed>(new ServerStartFailed(this.ServerConfig.port));
	}

	// Token: 0x0600254C RID: 9548 RVA: 0x00066A0E File Offset: 0x00064C0E
	private void StartPortForwarding(ushort port)
	{
		ServerManager.Logger.Info(string.Format("Starting uPnP port forwarding for TCP & UDP port {0}", port));
		uPnPHelper.Start(uPnPHelper.Protocol.UDP, (int)port, 0, "Puck");
		ServerManager.PrintUPnPLogs();
		uPnPHelper.Start(uPnPHelper.Protocol.TCP, (int)port, 0, "Puck");
		ServerManager.PrintUPnPLogs();
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x00066A4E File Offset: 0x00064C4E
	private void StopPortForwarding()
	{
		ServerManager.Logger.Info("Stopping uPnP port forwarding");
		uPnPHelper.CloseAll();
		ServerManager.PrintUPnPLogs();
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x00066A6C File Offset: 0x00064C6C
	private static void PrintUPnPLogs()
	{
		if (uPnPHelper.DebugMode)
		{
			List<string> debugMessageArray = uPnPHelper.GetDebugMessageArray();
			foreach (string text in debugMessageArray.ToList<string>())
			{
				ServerManager.uPnPLogger.Info(text ?? "");
			}
			debugMessageArray.Clear();
		}
		List<string> errorMessageArray = uPnPHelper.GetErrorMessageArray();
		foreach (string text2 in errorMessageArray.ToList<string>())
		{
			ServerManager.uPnPLogger.Error(text2 ?? "");
		}
		errorMessageArray.Clear();
	}

	// Token: 0x0600254F RID: 9551 RVA: 0x00066B3C File Offset: 0x00064D3C
	private void Authenticate()
	{
		EventManager.Trigger<ServerAuthenticationRequested>(new ServerAuthenticationRequested(this.PublicPort, this.ServerConfig.isPublic, this.DeploymentManager.DeploymentId, this.trustKey));
	}

	// Token: 0x06002550 RID: 9552 RVA: 0x00066B6A File Offset: 0x00064D6A
	private void Unauthenticate()
	{
		EventManager.Trigger<ServerUnauthenticationRequested>();
	}

	// Token: 0x06002551 RID: 9553 RVA: 0x00066B71 File Offset: 0x00064D71
	private void ScheduleAuthenticationRetry()
	{
		ServerManager.Logger.Info(string.Format("Retrying server registration in {0} s", this.authenticationRetry.NextDelaySeconds));
		this.authenticationRetry.Run(new Action(this.RetryAuthentication));
	}

	// Token: 0x06002552 RID: 9554 RVA: 0x00066BB0 File Offset: 0x00064DB0
	private void RetryAuthentication()
	{
		if (NetworkManager.Singleton.IsServer && GlobalStateManager.ServerState.AuthenticationPhase == AuthenticationPhase.None)
		{
			this.Authenticate();
		}
	}

	// Token: 0x06002553 RID: 9555 RVA: 0x00066BDE File Offset: 0x00064DDE
	private void OnServerValueChanged(Server oldServer, Server newServer)
	{
		GlobalStateManager.Server = newServer;
	}

	// Token: 0x06002554 RID: 9556 RVA: 0x00066BE6 File Offset: 0x00064DE6
	private void StartTcpServer(ushort port)
	{
		this.TcpServer = new TCPServer(port);
		this.TcpServer.OnMessageReceived += delegate(string ipPort, string message)
		{
			try
			{
				if (JsonSerializer.Deserialize<TCPServerMessage>(message, null).type == TCPServerMessageType.PreviewRequest)
				{
					JsonSerializer.Deserialize<TCPServerPreviewRequest>(message, null);
					string message2 = JsonSerializer.Serialize<TCPServerPreviewResponse>(new TCPServerPreviewResponse
					{
						name = this.ServerConfig.name,
						players = NetworkManager.Singleton.ConnectedClientsList.Count,
						maxPlayers = this.ServerConfig.maxPlayers,
						isPasswordProtected = !string.IsNullOrEmpty(this.ServerConfig.password),
						clientRequiredModIds = this.ServerConfig.ClientRequiredModIds
					}, null);
					this.TcpServer.SendMessageAsync(ipPort, message2);
				}
			}
			catch (Exception ex)
			{
				ServerManager.Logger.Error("Error parsing message from " + ipPort + ": " + ex.Message);
			}
		};
		this.TcpServer.StartAsync();
	}

	// Token: 0x06002555 RID: 9557 RVA: 0x00066C16 File Offset: 0x00064E16
	private void StopTcpServer()
	{
		this.TcpServer.StopAsync();
		this.TcpServer = null;
	}

	// Token: 0x06002556 RID: 9558 RVA: 0x00066C2A File Offset: 0x00064E2A
	private void Server_OnServerStarted()
	{
		EventManager.Trigger<ServerStarted>(new ServerStarted(this.ServerConfig));
	}

	// Token: 0x06002557 RID: 9559 RVA: 0x00066C3C File Offset: 0x00064E3C
	private void Server_OnServerStopped(bool wasHost)
	{
		EventManager.Trigger<ServerStopped>(new ServerStopped(wasHost));
		this.Unauthenticate();
	}

	// Token: 0x06002558 RID: 9560 RVA: 0x00066C4F File Offset: 0x00064E4F
	private void OnClientConnected(ulong clientId)
	{
		if (NetworkManager.Singleton.LocalClientId == clientId)
		{
			EventManager.Trigger<ClientConnected>();
		}
		if (NetworkManager.Singleton.IsServer)
		{
			EventManager.Trigger<ClientConnectedToServer>(new ClientConnectedToServer(clientId));
		}
	}

	// Token: 0x06002559 RID: 9561 RVA: 0x00066C7A File Offset: 0x00064E7A
	private void OnClientDisconnected(ulong clientId)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			EventManager.Trigger<ClientDisconnectedFromServer>(new ClientDisconnectedFromServer(clientId));
		}
		if (NetworkManager.Singleton.LocalClientId == clientId)
		{
			EventManager.Trigger<ClientDisconnected>();
		}
	}

	// Token: 0x0600255A RID: 9562 RVA: 0x00066CA5 File Offset: 0x00064EA5
	private void OnTransportFailure()
	{
		EventManager.Trigger<TransportFailure>();
	}

	// Token: 0x0600255B RID: 9563 RVA: 0x00066CAC File Offset: 0x00064EAC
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
		if (player.OwnerClientId == 0UL)
		{
			NetworkManager.Singleton.Shutdown(true);
			return;
		}
		if (applyTimeout)
		{
			this.TimeoutManager.AddSteamIdTimeout(steamId, 60f);
		}
		string reason = JsonSerializer.Serialize<Disconnection>(new Disconnection
		{
			code = disconnectionCode,
			message = message
		}, null);
		NetworkManager.Singleton.DisconnectClient(player.OwnerClientId, reason);
	}

	// Token: 0x0600255C RID: 9564 RVA: 0x00066D30 File Offset: 0x00064F30
	public void Server_BanPlayer(Player player)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!player.IsBot)
		{
			this.Server_BanSteamId(player.SteamId);
		}
		this.Server_KickPlayer(player, DisconnectionCode.Banned, null, false);
	}

	// Token: 0x0600255D RID: 9565 RVA: 0x00066D5D File Offset: 0x00064F5D
	public void Server_BanSteamId(string steamId)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.BanManager.AddBannedSteamId(steamId);
	}

	// Token: 0x0600255E RID: 9566 RVA: 0x00066D78 File Offset: 0x00064F78
	public void Server_UnbanSteamId(string steamId)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.BanManager.RemoveBannedSteamId(steamId);
	}

	// Token: 0x0600255F RID: 9567 RVA: 0x00066D93 File Offset: 0x00064F93
	public bool Server_IsSteamIdBanned(string steamId)
	{
		return this.BanManager.IsSteamIdBanned(steamId);
	}

	// Token: 0x06002560 RID: 9568 RVA: 0x00066DA4 File Offset: 0x00064FA4
	private void OnClientConnectedToServer(ClientConnectedToServer message)
	{
		ServerManager.Logger.Info(string.Format("Client connected ({0}) {1}/{2}", message.ClientId, NetworkManager.Singleton.ConnectedClientsList.Count, this.ServerConfig.maxPlayers));
	}

	// Token: 0x06002561 RID: 9569 RVA: 0x00066DF8 File Offset: 0x00064FF8
	private void OnClientDisconnectedFromServer(ClientDisconnectedFromServer message)
	{
		ServerManager.Logger.Info(string.Format("Client disconnected ({0}) {1}/{2}", message.ClientId, NetworkManager.Singleton.ConnectedClientsList.Count, this.ServerConfig.maxPlayers));
	}

	// Token: 0x06002562 RID: 9570 RVA: 0x00066E4C File Offset: 0x0006504C
	private void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		this.SetServerAuthenticationPhase(message.NewAuthenticationPhase);
		if (message.NewAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			this.authenticationRetry.Reset();
		}
		if (ServerManager.IsRegistrationFailed(message) && NetworkManager.Singleton.IsHost && !ServerReadinessManager.IsOpen)
		{
			this.AbandonHostStart();
		}
	}

	// Token: 0x06002563 RID: 9571 RVA: 0x00066E9C File Offset: 0x0006509C
	private static bool IsRegistrationFailed(ServerAuthenticationPhaseChanged message)
	{
		return message.OldAuthenticationPhase == AuthenticationPhase.Authenticating && message.NewAuthenticationPhase != AuthenticationPhase.Authenticated;
	}

	// Token: 0x06002564 RID: 9572 RVA: 0x00066EB8 File Offset: 0x000650B8
	private void OnServerAuthenticationRefused(ServerAuthenticationRefused message)
	{
		ServerManager.Logger.Error("Backend refused server registration: " + message.Reason);
		if (ApplicationManager.IsDedicatedGameServer)
		{
			EventManager.Trigger<ServerTerminationRequested>();
			return;
		}
		if (ServerReadinessManager.IsOpen && GlobalStateManager.ServerState.AuthenticationPhase == AuthenticationPhase.None)
		{
			this.ScheduleAuthenticationRetry();
		}
	}

	// Token: 0x06002565 RID: 9573 RVA: 0x00066F09 File Offset: 0x00065109
	private void AbandonHostStart()
	{
		this.HandleStartFailure();
		NetworkManager.Singleton.Shutdown(false);
	}

	// Token: 0x06002566 RID: 9574 RVA: 0x00066F1C File Offset: 0x0006511C
	private void OnServerDataChanged(ServerDataChanged message)
	{
		ServerData newServerData = message.NewServerData;
		this.SetServerTrust(newServerData != null && newServerData.isTrusted);
		ServerData newServerData2 = message.NewServerData;
		string text = (newServerData2 != null) ? newServerData2.ipAddress : null;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (text.Length > FixedString32Bytes.UTF8MaxLengthInBytes)
		{
			ServerManager.Logger.Warning("Server IP address " + text + " is too long to replicate");
			return;
		}
		this.IpAddress = text;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Server value = this.Server.Value;
		value.IpAddress = text;
		this.Server.Value = value;
	}

	// Token: 0x06002567 RID: 9575 RVA: 0x00066FC0 File Offset: 0x000651C0
	private void SetServerAuthenticationPhase(AuthenticationPhase authenticationPhase)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Server value = this.Server.Value;
		value.AuthenticationPhase = authenticationPhase;
		this.Server.Value = value;
	}

	// Token: 0x06002568 RID: 9576 RVA: 0x00066FFC File Offset: 0x000651FC
	private void SetServerTrust(bool isTrusted)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Server value = this.Server.Value;
		value.IsTrusted = isTrusted;
		this.Server.Value = value;
	}

	// Token: 0x06002569 RID: 9577 RVA: 0x00067038 File Offset: 0x00065238
	private void OnServerStarted(ServerStarted message)
	{
		NetworkVariable<Server> server = this.Server;
		Server value = default(Server);
		value.IpAddress = this.IpAddress;
		value.Port = this.PublicPort;
		value.Name = this.ServerConfig.name;
		value.MaxPlayers = this.ServerConfig.maxPlayers;
		value.FrameRate = this.ServerConfig.tickRate;
		value.UseVoip = this.ServerConfig.useVoip;
		value.GameMode = this.ServerConfig.gameMode;
		value.AuthenticationPhase = GlobalStateManager.ServerState.AuthenticationPhase;
		ServerData serverData = GlobalStateManager.ServerState.ServerData;
		value.IsTrusted = (serverData != null && serverData.isTrusted);
		server.Value = value;
		this.StartTcpServer(this.BindPort);
	}

	// Token: 0x0600256A RID: 9578 RVA: 0x0006711C File Offset: 0x0006531C
	private void OnServerStopped(ServerStopped message)
	{
		this.StopTcpServer();
		this.StopPortForwarding();
		this.authenticationRetry.Reset();
	}

	// Token: 0x0600256B RID: 9579 RVA: 0x00067138 File Offset: 0x00065338
	private void OnApplicationDiagnosticsSampled(ApplicationDiagnosticsSampled message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ServerManager.Logger.Info(ApplicationDiagnostics.DescribeHeader() + "\n" + message.ApplicationDiagnostics.Describe());
	}

	// Token: 0x0600256C RID: 9580 RVA: 0x00067178 File Offset: 0x00065378
	private void OnServerNetworkDiagnostics(ServerNetworkDiagnostics message)
	{
		ServerManager.Logger.Info(NetworkDiagnostics.DescribeHeader() + "\n" + message.NetworkDiagnostics.Describe());
	}

	// Token: 0x0600256D RID: 9581 RVA: 0x000671B0 File Offset: 0x000653B0
	private void OnServerObjectSynchronizationDiagnostics(ServerObjectSynchronizationDiagnostics message)
	{
		SynchronizedObjectServerDiagnosticsData diagnosticsData = message.DiagnosticsData;
		StringBuilder stringBuilder = new StringBuilder(diagnosticsData.DescribeHeader());
		foreach (SynchronizedObjectPlayerDiagnosticsData synchronizedObjectPlayerDiagnosticsData in diagnosticsData.Players)
		{
			stringBuilder.Append('\n').Append(synchronizedObjectPlayerDiagnosticsData.Describe());
		}
		ServerManager.Logger.Info(stringBuilder.ToString());
	}

	// Token: 0x0600256E RID: 9582 RVA: 0x00067218 File Offset: 0x00065418
	private void OnServerHostRequested(ServerHostRequested message)
	{
		string password = message.Password;
		this.StartHost(message.Port, "MY PUCK SERVER", 12, password, true, true, true, message.GameMode ?? "public");
	}

	// Token: 0x0600256F RID: 9583 RVA: 0x00067258 File Offset: 0x00065458
	private void OnSelfHostedServerRequested(SelfHostedServerRequested message)
	{
		this.StartHost((ushort)message.Port, message.Name, message.MaxPlayers, message.Password, true, message.UseVoip, true, "public");
	}

	// Token: 0x06002570 RID: 9584 RVA: 0x00067296 File Offset: 0x00065496
	private void OnPracticeHostRequested(PracticeHostRequested message)
	{
		this.StartLocalHost("PRACTICE", "practice");
	}

	// Token: 0x06002571 RID: 9585 RVA: 0x000672A8 File Offset: 0x000654A8
	private void OnTutorialHostRequested(TutorialHostRequested message)
	{
		this.StartLocalHost("TUTORIAL", "tutorial");
	}

	// Token: 0x06002572 RID: 9586 RVA: 0x000672BC File Offset: 0x000654BC
	private void StartLocalHost(string name, string gameMode)
	{
		this.StartHost(30609, name, 1, null, false, false, false, gameMode);
	}

	// Token: 0x06002573 RID: 9587 RVA: 0x000672DB File Offset: 0x000654DB
	private void OnBackendConnected(BackendConnected message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			this.Authenticate();
			return;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			this.StartServer(this.BindPort, true);
		}
	}

	// Token: 0x06002574 RID: 9588 RVA: 0x00067304 File Offset: 0x00065504
	private void OnServerKickPlayerReceived(ServerKickPlayerReceived message)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(message.Message.steamId);
		if (!playerBySteamId)
		{
			return;
		}
		this.Server_KickPlayer(playerBySteamId, DisconnectionCode.Kicked, null, false);
	}

	// Token: 0x06002575 RID: 9589 RVA: 0x00067336 File Offset: 0x00065536
	private void OnServerMutePlayerReceived(ServerMutePlayerReceived message)
	{
		ServerManager.Server_SetIsPlayerMuted(message.Message.steamId, true);
	}

	// Token: 0x06002576 RID: 9590 RVA: 0x0006734A File Offset: 0x0006554A
	private void OnServerUnmutePlayerReceived(ServerUnmutePlayerReceived message)
	{
		ServerManager.Server_SetIsPlayerMuted(message.Message.steamId, false);
	}

	// Token: 0x06002577 RID: 9591 RVA: 0x00067360 File Offset: 0x00065560
	private static void Server_SetIsPlayerMuted(string steamId, bool isMuted)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(steamId);
		if (playerBySteamId)
		{
			playerBySteamId.Server_SetIsMuted(isMuted);
		}
	}

	// Token: 0x06002578 RID: 9592 RVA: 0x00067383 File Offset: 0x00065583
	private void OnServerTerminateReceived(ServerTerminateReceived message)
	{
		ServerManager.Logger.Info("Backend requested termination");
		EventManager.Trigger<ServerTerminationRequested>();
	}

	// Token: 0x06002579 RID: 9593 RVA: 0x00067399 File Offset: 0x00065599
	private void OnServerTerminationRequested(ServerTerminationRequested message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			ServerManager.Logger.Info("Terminating dedicated server");
			EventManager.Trigger<GameExitRequested>();
			return;
		}
		if (NetworkManager.Singleton.IsServer)
		{
			ServerManager.Logger.Info("Terminating client host");
			EventManager.Trigger<DisconnectRequested>();
		}
	}

	// Token: 0x0600257D RID: 9597 RVA: 0x0006751C File Offset: 0x0006571C
	protected override void __initializeVariables()
	{
		bool flag = this.Server == null;
		if (flag)
		{
			throw new Exception("ServerManager.Server cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.Server.Initialize(this);
		base.__nameNetworkVariable(this.Server, "Server");
		this.NetworkVariableFields.Add(this.Server);
		base.__initializeVariables();
	}

	// Token: 0x0600257E RID: 9598 RVA: 0x0006757F File Offset: 0x0006577F
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x0600257F RID: 9599 RVA: 0x00067589 File Offset: 0x00065789
	protected internal override string __getTypeName()
	{
		return "ServerManager";
	}

	// Token: 0x04000F70 RID: 3952
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000F71 RID: 3953
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ServerManager");

	// Token: 0x04000F72 RID: 3954
	[NoAutoStaticsCleanup]
	private static readonly global::Logger uPnPLogger = new global::Logger("uPnPHelper");

	// Token: 0x04000F73 RID: 3955
	[HideInInspector]
	public UnityTransport UnityTransport;

	// Token: 0x04000F74 RID: 3956
	[HideInInspector]
	public DeploymentManager DeploymentManager;

	// Token: 0x04000F75 RID: 3957
	[HideInInspector]
	public ConnectionApprovalManager ConnectionApprovalManager;

	// Token: 0x04000F76 RID: 3958
	[HideInInspector]
	public TimeoutManager TimeoutManager;

	// Token: 0x04000F77 RID: 3959
	[HideInInspector]
	public BanManager BanManager;

	// Token: 0x04000F78 RID: 3960
	[HideInInspector]
	public AdminManager AdminManager;

	// Token: 0x04000F79 RID: 3961
	[HideInInspector]
	public WhitelistManager WhitelistManager;

	// Token: 0x04000F7A RID: 3962
	private readonly NetworkVariable<Server> Server = new NetworkVariable<Server>(default(Server), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000F7B RID: 3963
	[NonSerialized]
	public TCPServer TcpServer;

	// Token: 0x04000F7C RID: 3964
	[HideInInspector]
	public string IpAddress;

	// Token: 0x04000F7D RID: 3965
	[NonSerialized]
	public ServerConfig ServerConfig;

	// Token: 0x04000F7E RID: 3966
	private string trustKey;

	// Token: 0x04000F7F RID: 3967
	private readonly Backoff authenticationRetry = new Backoff(10f, 60f);
}
