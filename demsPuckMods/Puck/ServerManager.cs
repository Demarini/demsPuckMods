using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

// Token: 0x0200012B RID: 299
[RequireComponent(typeof(EdgegapManager))]
[RequireComponent(typeof(ConnectionApprovalManager))]
[RequireComponent(typeof(TimeoutManager))]
[RequireComponent(typeof(BanManager))]
[RequireComponent(typeof(AdminManager))]
public class ServerManager : NetworkBehaviourSingleton<ServerManager>
{
	// Token: 0x0600085C RID: 2140 RVA: 0x00027F60 File Offset: 0x00026160
	public override void Awake()
	{
		base.Awake();
		if (ApplicationManager.IsDedicatedGameServer)
		{
			this.LoadConfig("./server_config.json", "--serverConfigPath", "--serverConfig", "PUCK_SERVER_CONFIG");
		}
		this.EdgegapManager = base.GetComponent<EdgegapManager>();
		this.ConnectionApprovalManager = base.GetComponent<ConnectionApprovalManager>();
		this.TimeoutManager = base.GetComponent<TimeoutManager>();
		this.BanManager = base.GetComponent<BanManager>();
		this.AdminManager = base.GetComponent<AdminManager>();
		this.WhitelistManager = base.GetComponent<WhitelistManager>();
		uPnPHelper.DebugMode = true;
		uPnPHelper.LogErrors = true;
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x00027FE8 File Offset: 0x000261E8
	private void Start()
	{
		this.UnityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();
		NetworkManager.Singleton.OnServerStarted += this.Server_OnServerStarted;
		NetworkManager.Singleton.OnServerStopped += this.Server_OnServerStopped;
		NetworkManager.Singleton.OnClientConnectedCallback += this.OnClientConnected;
		NetworkManager.Singleton.OnClientDisconnectCallback += this.OnClientDisconnected;
		NetworkManager.Singleton.OnTransportFailure += this.OnTransportFailure;
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x00028074 File Offset: 0x00026274
	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		if (this.Server == null)
		{
			this.Server = new NetworkVariable<Server>(default(Server), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
		}
		if (networkManager.IsServer)
		{
			this.Server.Value = default(Server);
		}
		base.OnNetworkPreSpawn(ref networkManager);
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x000280C3 File Offset: 0x000262C3
	public override void OnNetworkSpawn()
	{
		NetworkVariable<Server> server = this.Server;
		server.OnValueChanged = (NetworkVariable<Server>.OnValueChangedDelegate)Delegate.Combine(server.OnValueChanged, new NetworkVariable<Server>.OnValueChangedDelegate(this.OnServerChanged));
		base.OnNetworkSpawn();
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x000280F2 File Offset: 0x000262F2
	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x00028118 File Offset: 0x00026318
	protected override void OnNetworkSessionSynchronized()
	{
		this.ProcessInitialNetworkVariableValues();
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x00028126 File Offset: 0x00026326
	public override void OnNetworkDespawn()
	{
		NetworkVariable<Server> server = this.Server;
		server.OnValueChanged = (NetworkVariable<Server>.OnValueChangedDelegate)Delegate.Remove(server.OnValueChanged, new NetworkVariable<Server>.OnValueChangedDelegate(this.OnServerChanged));
		base.OnNetworkDespawn();
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00028158 File Offset: 0x00026358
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
		Utils.PrintUPnPLogs();
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x000281EC File Offset: 0x000263EC
	private void ProcessInitialNetworkVariableValues()
	{
		this.OnServerChanged(default(Server), this.Server.Value);
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x00028214 File Offset: 0x00026414
	private void LoadConfig(string defaultFilePath, string filePathCliArgument = null, string cliArgument = null, string envVariable = null)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(envVariable);
		string commandLineArgument = Utils.GetCommandLineArgument(cliArgument, null);
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			ServerManager.Logger.Info("Deserializing server config from environment variable (" + envVariable + ")");
			this.ServerConfig = ConfigUtils.LoadConfigFromSerializedString<ServerConfig>(environmentVariable);
			return;
		}
		if (!string.IsNullOrEmpty(commandLineArgument))
		{
			ServerManager.Logger.Info("Deserializing server config from CLI argument (" + cliArgument + ")");
			this.ServerConfig = ConfigUtils.LoadConfigFromSerializedString<ServerConfig>(commandLineArgument);
			return;
		}
		string text = Utils.GetCommandLineArgument(filePathCliArgument, null) ?? defaultFilePath;
		ServerManager.Logger.Info("Deserializing server config from file (" + text + ")");
		this.ServerConfig = ConfigUtils.LoadConfigFromFile<ServerConfig>(text, true);
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x000282C4 File Offset: 0x000264C4
	private bool StartListener(ushort port, bool forwardPorts = false)
	{
		if (NetworkManager.Singleton.IsListening)
		{
			return false;
		}
		if (forwardPorts)
		{
			this.StartPortForwarding(port);
		}
		ServerManager.Logger.Info(string.Format("Starting Puck listener ({0})", ApplicationManager.Version));
		this.UnityTransport.SetConnectionData("0.0.0.0", port, null);
		return true;
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x0002831C File Offset: 0x0002651C
	public void StartHost(ushort port, string name, int maxPlayers, string password, bool isPublic, bool useVoip, bool forwardPorts = false)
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
			useVoip = useVoip
		};
		ConnectionData connectionData = new ConnectionData();
		connectionData.SteamId = BackendManager.PlayerState.PlayerData.steamId;
		connectionData.Key = BackendManager.PlayerState.Key;
		connectionData.Password = password;
		connectionData.EnabledModIds = (from mod in ModManager.EnabledMods
		select mod.Id).ToArray<string>();
		connectionData.Handedness = SettingsManager.Handedness;
		connectionData.FlagID = SettingsManager.FlagID;
		connectionData.HeadgearIDBlueAttacker = SettingsManager.HeadgearIDBlueAttacker;
		connectionData.HeadgearIDRedAttacker = SettingsManager.HeadgearIDRedAttacker;
		connectionData.HeadgearIDBlueGoalie = SettingsManager.HeadgearIDBlueGoalie;
		connectionData.HeadgearIDRedGoalie = SettingsManager.HeadgearIDRedGoalie;
		connectionData.MustacheID = SettingsManager.MustacheID;
		connectionData.BeardID = SettingsManager.BeardID;
		connectionData.JerseyIDBlueAttacker = SettingsManager.JerseyIDBlueAttacker;
		connectionData.JerseyIDRedAttacker = SettingsManager.JerseyIDRedAttacker;
		connectionData.JerseyIDBlueGoalie = SettingsManager.JerseyIDBlueGoalie;
		connectionData.JerseyIDRedGoalie = SettingsManager.JerseyIDRedGoalie;
		connectionData.StickSkinIDBlueAttacker = SettingsManager.StickSkinIDBlueAttacker;
		connectionData.StickSkinIDRedAttacker = SettingsManager.StickSkinIDRedAttacker;
		connectionData.StickSkinIDBlueGoalie = SettingsManager.StickSkinIDBlueGoalie;
		connectionData.StickSkinIDRedGoalie = SettingsManager.StickSkinIDRedGoalie;
		connectionData.StickShaftTapeIDBlueAttacker = SettingsManager.StickShaftTapeIDBlueAttacker;
		connectionData.StickShaftTapeIDRedAttacker = SettingsManager.StickShaftTapeIDRedAttacker;
		connectionData.StickShaftTapeIDBlueGoalie = SettingsManager.StickShaftTapeIDBlueGoalie;
		connectionData.StickShaftTapeIDRedGoalie = SettingsManager.StickShaftTapeIDRedGoalie;
		connectionData.StickBladeTapeIDBlueAttacker = SettingsManager.StickBladeTapeIDBlueAttacker;
		connectionData.StickBladeTapeIDRedAttacker = SettingsManager.StickBladeTapeIDRedAttacker;
		connectionData.StickBladeTapeIDBlueGoalie = SettingsManager.StickBladeTapeIDBlueGoalie;
		connectionData.StickBladeTapeIDRedGoalie = SettingsManager.StickBladeTapeIDRedGoalie;
		string s = JsonSerializer.Serialize<ConnectionData>(connectionData, null);
		NetworkManager.Singleton.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(s);
		this.IsHostStartInProgress = true;
		this.Authenticate();
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x00028509 File Offset: 0x00026709
	public void StartServer(ushort port, bool forwardPorts = false)
	{
		if (!this.StartListener(port, forwardPorts))
		{
			return;
		}
		this.IsServerStartInProgress = true;
		this.Authenticate();
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x00028523 File Offset: 0x00026723
	public void StartPortForwarding(ushort port)
	{
		ServerManager.Logger.Info(string.Format("Starting uPnP port forwarding for TCP & UDP port {0}", port));
		uPnPHelper.Start(uPnPHelper.Protocol.UDP, (int)port, 0, "Puck");
		Utils.PrintUPnPLogs();
		uPnPHelper.Start(uPnPHelper.Protocol.TCP, (int)port, 0, "Puck");
		Utils.PrintUPnPLogs();
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x00028563 File Offset: 0x00026763
	public void StopPortForwarding()
	{
		ServerManager.Logger.Info("Stopping uPnP port forwarding");
		uPnPHelper.CloseAll();
		Utils.PrintUPnPLogs();
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x00028580 File Offset: 0x00026780
	public void Authenticate()
	{
		string value = Environment.GetEnvironmentVariable("PUCK_MATCH_ID") ?? Utils.GetCommandLineArgument("--matchId", null);
		WebSocketManager.Emit("serverAuthenticateRequest", new Dictionary<string, object>
		{
			{
				"port",
				this.EdgegapManager.IsEdgegap ? this.EdgegapManager.ArbitriumPortPuckExternal : this.ServerConfig.port
			},
			{
				"isPublic",
				this.ServerConfig.isPublic
			},
			{
				"requestId",
				this.EdgegapManager.IsEdgegap ? this.EdgegapManager.RequestId : null
			},
			{
				"matchId",
				value
			}
		}, "serverAuthenticateResponse");
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x0002863D File Offset: 0x0002683D
	public void Unauthenticate()
	{
		WebSocketManager.Emit("serverUnauthenticateRequest", null, "serverUnauthenticateResponse");
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x0002864F File Offset: 0x0002684F
	private void OnServerChanged(Server oldServer, Server newServer)
	{
		EventManager.TriggerEvent("Event_Everyone_OnServerChanged", new Dictionary<string, object>
		{
			{
				"oldServer",
				oldServer
			},
			{
				"newServer",
				newServer
			}
		});
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x00028682 File Offset: 0x00026882
	public void StartTcpServer(ushort port)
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

	// Token: 0x0600086F RID: 2159 RVA: 0x000286B2 File Offset: 0x000268B2
	public void StopTcpServer()
	{
		this.TcpServer.StopAsync();
		this.TcpServer = null;
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x000286C6 File Offset: 0x000268C6
	private void Server_OnServerStarted()
	{
		EventManager.TriggerEvent("Event_Server_OnServerStarted", new Dictionary<string, object>
		{
			{
				"serverConfig",
				this.ServerConfig
			}
		});
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x000286E8 File Offset: 0x000268E8
	private void Server_OnServerStopped(bool wasHost)
	{
		EventManager.TriggerEvent("Event_Server_OnServerStopped", new Dictionary<string, object>
		{
			{
				"wasHost",
				wasHost
			}
		});
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x0002870A File Offset: 0x0002690A
	private void OnClientConnected(ulong clientId)
	{
		if (NetworkManager.Singleton.LocalClientId == clientId)
		{
			EventManager.TriggerEvent("Event_OnClientConnected", null);
		}
		EventManager.TriggerEvent("Event_Everyone_OnClientConnected", new Dictionary<string, object>
		{
			{
				"clientId",
				clientId
			}
		});
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x00028744 File Offset: 0x00026944
	private void OnClientDisconnected(ulong clientId)
	{
		EventManager.TriggerEvent("Event_Everyone_OnClientDisconnected", new Dictionary<string, object>
		{
			{
				"clientId",
				clientId
			}
		});
		if (NetworkManager.Singleton.LocalClientId == clientId)
		{
			EventManager.TriggerEvent("Event_OnClientDisconnected", null);
		}
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x0002877E File Offset: 0x0002697E
	private void OnTransportFailure()
	{
		EventManager.TriggerEvent("Event_OnTransportFailure", null);
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x0002878C File Offset: 0x0002698C
	public void Server_KickPlayer(Player player, DisconnectionCode disconnectionCode = DisconnectionCode.Kicked, string message = null, bool applyTimeout = true)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		string steamId = player.SteamId.Value.ToString();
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

	// Token: 0x06000876 RID: 2166 RVA: 0x00028814 File Offset: 0x00026A14
	public void Server_BanPlayer(Player player)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		string steamId = player.SteamId.Value.ToString();
		this.Server_BanSteamId(steamId);
		this.Server_KickPlayer(player, DisconnectionCode.Banned, null, false);
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x00028859 File Offset: 0x00026A59
	public void Server_BanSteamId(string steamId)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.BanManager.AddBannedSteamId(steamId);
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x00028874 File Offset: 0x00026A74
	public void Server_UnbanSteamId(string steamId)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.BanManager.RemoveBannedSteamId(steamId);
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x00028980 File Offset: 0x00026B80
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

	// Token: 0x0600087D RID: 2173 RVA: 0x000289E3 File Offset: 0x00026BE3
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x000289ED File Offset: 0x00026BED
	protected internal override string __getTypeName()
	{
		return "ServerManager";
	}

	// Token: 0x04000509 RID: 1289
	private static readonly global::Logger Logger = new global::Logger("ServerManager");

	// Token: 0x0400050A RID: 1290
	[HideInInspector]
	public UnityTransport UnityTransport;

	// Token: 0x0400050B RID: 1291
	[HideInInspector]
	public EdgegapManager EdgegapManager;

	// Token: 0x0400050C RID: 1292
	[HideInInspector]
	public ConnectionApprovalManager ConnectionApprovalManager;

	// Token: 0x0400050D RID: 1293
	[HideInInspector]
	public TimeoutManager TimeoutManager;

	// Token: 0x0400050E RID: 1294
	[HideInInspector]
	public BanManager BanManager;

	// Token: 0x0400050F RID: 1295
	[HideInInspector]
	public AdminManager AdminManager;

	// Token: 0x04000510 RID: 1296
	[HideInInspector]
	public WhitelistManager WhitelistManager;

	// Token: 0x04000511 RID: 1297
	[HideInInspector]
	public NetworkVariable<Server> Server;

	// Token: 0x04000512 RID: 1298
	[HideInInspector]
	public bool IsHostStartInProgress;

	// Token: 0x04000513 RID: 1299
	[HideInInspector]
	public bool IsServerStartInProgress;

	// Token: 0x04000514 RID: 1300
	[HideInInspector]
	public TCPServer TcpServer;

	// Token: 0x04000515 RID: 1301
	[HideInInspector]
	public string IpAddress;

	// Token: 0x04000516 RID: 1302
	[HideInInspector]
	public ServerConfig ServerConfig;
}
