using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000412 RID: 1042
[RequireComponent(typeof(ServerManager))]
[RequireComponent(typeof(TimeoutManager))]
[RequireComponent(typeof(BanManager))]
public class ConnectionApprovalManager : MonoBehaviourSingleton<ConnectionApprovalManager>
{
	// Token: 0x060023DE RID: 9182 RVA: 0x00063110 File Offset: 0x00061310
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<ClientConnectedToServer>(new Action<ClientConnectedToServer>(this.OnClientConnectedToServer));
		this.eventListener.Subscribe<ClientDisconnectedFromServer>(new Action<ClientDisconnectedFromServer>(this.OnClientDisconnectedFromServer));
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
		this.eventListener.Subscribe<ReadinessChanged>(new Action<ReadinessChanged>(this.OnReadinessChanged));
		this.eventListener.Subscribe<ServerAuthenticationPhaseChanged>(new Action<ServerAuthenticationPhaseChanged>(this.OnServerAuthenticationPhaseChanged));
		this.eventListener.Subscribe<PlayerJoinTicketResponded>(new Action<PlayerJoinTicketResponded>(this.OnPlayerJoinTicketResponded));
		this.eventListener.Subscribe<ServerConnectionApprovalResponded>(new Action<ServerConnectionApprovalResponded>(this.OnServerConnectionApprovalResponded));
		this.ServerManager = base.GetComponent<ServerManager>();
		this.TimeoutManager = base.GetComponent<TimeoutManager>();
		this.BanManager = base.GetComponent<BanManager>();
		this.WhitelistManager = base.GetComponent<WhitelistManager>();
	}

	// Token: 0x060023DF RID: 9183 RVA: 0x000631F4 File Offset: 0x000613F4
	private void Start()
	{
		NetworkManager.Singleton.ConnectionApprovalCallback = new Action<NetworkManager.ConnectionApprovalRequest, NetworkManager.ConnectionApprovalResponse>(this.ConnectionApprovalCallback);
	}

	// Token: 0x060023E0 RID: 9184 RVA: 0x0006320C File Offset: 0x0006140C
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x060023E1 RID: 9185 RVA: 0x0006321C File Offset: 0x0006141C
	private void ClearConnectionApprovals()
	{
		foreach (ulong clientId in this.clientIdApprovalTimeoutMap.Keys.ToList<ulong>())
		{
			this.CancelApprovalTimeout(clientId);
		}
		this.clientIdConnectionApprovalMap.Clear();
		this.hostJoinTicketRequest = null;
	}

	// Token: 0x060023E2 RID: 9186 RVA: 0x0006328C File Offset: 0x0006148C
	private void ConnectionApprovalCallback(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
	{
		if (request.ClientNetworkId == 0UL)
		{
			response.Approved = true;
			this.AddConnectionApproval(request, response);
			return;
		}
		if (!ServerReadinessManager.IsOpen)
		{
			ConnectionApprovalManager.Logger.Info(string.Format("Rejected connection for client {0}: server is starting up", request.ClientNetworkId));
			response.Reason = this.GetRejectionReason(ConnectionRejectionCode.ServerStarting, null);
			response.Approved = false;
			response.Pending = false;
			return;
		}
		this.StartApproval(this.AddConnectionApproval(request, response));
	}

	// Token: 0x060023E3 RID: 9187 RVA: 0x00063304 File Offset: 0x00061504
	private ConnectionApproval AddConnectionApproval(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
	{
		ulong clientNetworkId = request.ClientNetworkId;
		ConnectionData connectionData = null;
		try
		{
			connectionData = JsonSerializer.Deserialize<ConnectionData>(Encoding.UTF8.GetString(request.Payload), null);
		}
		catch (Exception ex)
		{
			ConnectionApprovalManager.Logger.Error(string.Format("Error deserializing connection data for client {0}: {1}", clientNetworkId, ex.Message));
		}
		ConnectionApproval connectionApproval = new ConnectionApproval
		{
			Request = request,
			Response = response,
			ConnectionData = connectionData,
			IpAddress = ((clientNetworkId == 0UL) ? "127.0.0.1" : this.ServerManager.UnityTransport.GetEndpoint(clientNetworkId).Address)
		};
		this.clientIdConnectionApprovalMap[clientNetworkId] = connectionApproval;
		return connectionApproval;
	}

	// Token: 0x060023E4 RID: 9188 RVA: 0x000633BC File Offset: 0x000615BC
	private void RemoveConnectionApproval(ulong clientId)
	{
		this.CancelApprovalTimeout(clientId);
		if (!this.clientIdConnectionApprovalMap.ContainsKey(clientId))
		{
			return;
		}
		this.clientIdConnectionApprovalMap.Remove(clientId);
	}

	// Token: 0x060023E5 RID: 9189 RVA: 0x000633E1 File Offset: 0x000615E1
	private ConnectionApproval GetConnectionApprovalByClientId(ulong clientId)
	{
		if (!this.clientIdConnectionApprovalMap.ContainsKey(clientId))
		{
			return null;
		}
		return this.clientIdConnectionApprovalMap[clientId];
	}

	// Token: 0x060023E6 RID: 9190 RVA: 0x00063400 File Offset: 0x00061600
	private ConnectionApproval GetConnectionApprovalByBackendRequest(ServerConnectionApprovalRequest request)
	{
		return this.clientIdConnectionApprovalMap.Values.FirstOrDefault((ConnectionApproval approval) => approval.BackendRequest == request);
	}

	// Token: 0x060023E7 RID: 9191 RVA: 0x00063438 File Offset: 0x00061638
	private void ApproveConnection(ulong clientId, PlayerData playerData)
	{
		if (!this.clientIdConnectionApprovalMap.ContainsKey(clientId))
		{
			return;
		}
		this.CancelApprovalTimeout(clientId);
		ConnectionApproval connectionApproval = this.clientIdConnectionApprovalMap[clientId];
		float elapsedSinceHalted = connectionApproval.GetElapsedSinceHalted();
		connectionApproval.Approve(playerData, this.ServerManager.AdminManager.IsServerAdmin(connectionApproval.ClientID, connectionApproval.ConnectionData.SteamId));
		ConnectionApprovalManager.Logger.Info(string.Format("Approved connection for client {0} after {1:F2} s", clientId, elapsedSinceHalted));
		EventManager.Trigger<ConnectionApproved>(new ConnectionApproved(clientId, connectionApproval));
		this.AnnounceIfApprovedAndConnected(connectionApproval);
	}

	// Token: 0x060023E8 RID: 9192 RVA: 0x000634CA File Offset: 0x000616CA
	private void AnnounceIfApprovedAndConnected(ConnectionApproval connectionApproval)
	{
		if (!ConnectionApprovalManager.IsApprovedAndConnected(connectionApproval))
		{
			return;
		}
		EventManager.Trigger<ApprovedClientConnected>(new ApprovedClientConnected(connectionApproval.ClientID, connectionApproval));
		ConnectionApprovalManager.ReportPlayerJoined(connectionApproval);
	}

	// Token: 0x060023E9 RID: 9193 RVA: 0x000634EC File Offset: 0x000616EC
	private static bool IsApprovedAndConnected(ConnectionApproval connectionApproval)
	{
		return connectionApproval.IsApproved && NetworkManager.Singleton.ConnectedClients.ContainsKey(connectionApproval.ClientID);
	}

	// Token: 0x060023EA RID: 9194 RVA: 0x0006350D File Offset: 0x0006170D
	private static void ReportPlayerJoined(ConnectionApproval connectionApproval)
	{
		BackendTransportManager.Send(new ServerPlayerJoinedNotification
		{
			steamId = connectionApproval.ConnectionData.SteamId
		});
	}

	// Token: 0x060023EB RID: 9195 RVA: 0x0006352C File Offset: 0x0006172C
	private void RequestHostJoinTicket()
	{
		this.StartApprovalTimeout(0UL);
		EndPoint hostLoopbackEndPoint = ConnectionUtils.GetHostLoopbackEndPoint();
		this.hostJoinTicketRequest = new PlayerJoinTicketRequest
		{
			ipAddress = hostLoopbackEndPoint.ipAddress,
			port = hostLoopbackEndPoint.port
		};
		BackendTransportManager.Send(this.hostJoinTicketRequest);
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x00063578 File Offset: 0x00061778
	private void StartApprovalTimeout(ulong clientId)
	{
		float approvalTimeout = this.ServerManager.ServerConfig.approvalTimeout;
		if (approvalTimeout <= 0f)
		{
			return;
		}
		this.CancelApprovalTimeout(clientId);
		this.clientIdApprovalTimeoutMap.Add(clientId, base.StartCoroutine(this.ApprovalTimeout(clientId, approvalTimeout)));
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x000635C0 File Offset: 0x000617C0
	private void CancelApprovalTimeout(ulong clientId)
	{
		if (!this.clientIdApprovalTimeoutMap.ContainsKey(clientId))
		{
			return;
		}
		if (this.clientIdApprovalTimeoutMap[clientId] != null)
		{
			base.StopCoroutine(this.clientIdApprovalTimeoutMap[clientId]);
		}
		this.clientIdApprovalTimeoutMap.Remove(clientId);
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x000635FE File Offset: 0x000617FE
	private IEnumerator ApprovalTimeout(ulong clientId, float timeout)
	{
		yield return new WaitForSecondsRealtime(timeout);
		this.clientIdApprovalTimeoutMap.Remove(clientId);
		ConnectionApproval connectionApprovalByClientId = this.GetConnectionApprovalByClientId(clientId);
		if (connectionApprovalByClientId == null || connectionApprovalByClientId.IsApproved)
		{
			yield break;
		}
		ConnectionApprovalManager.Logger.Warning(string.Format("Connection approval for client {0} timed out after {1} s, ", clientId, timeout) + "the backend did not answer the approval request");
		this.RejectConnection(clientId, ConnectionRejectionCode.ApprovalTimedOut, null);
		yield break;
	}

	// Token: 0x060023EF RID: 9199 RVA: 0x0006361C File Offset: 0x0006181C
	private string GetRejectionReason(ConnectionRejectionCode code, string message = null)
	{
		ConnectionRejection connectionRejection = new ConnectionRejection
		{
			code = code,
			message = message,
			data = null
		};
		if (code == ConnectionRejectionCode.MissingMods)
		{
			connectionRejection.data = new ConnectionRejectionData
			{
				clientRequiredModIds = this.ServerManager.ServerConfig.ClientRequiredModIds
			};
		}
		return JsonSerializer.Serialize<ConnectionRejection>(connectionRejection, new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	// Token: 0x060023F0 RID: 9200 RVA: 0x0006367C File Offset: 0x0006187C
	private void RejectConnection(ulong clientId, ConnectionRejectionCode code, string message = null)
	{
		if (!this.clientIdConnectionApprovalMap.ContainsKey(clientId))
		{
			return;
		}
		ConnectionApproval connectionApproval = this.clientIdConnectionApprovalMap[clientId];
		connectionApproval.Reject(this.GetRejectionReason(code, message));
		ConnectionApprovalManager.Logger.Info(string.Format("Rejected connection for client {0}: {1}", clientId, ConnectionUtils.GetConnectionRejectionMessage(code, message)));
		EventManager.Trigger<ServerConnectionRejected>(new ServerConnectionRejected(clientId, connectionApproval, code));
		this.RemoveConnectionApproval(clientId);
	}

	// Token: 0x060023F1 RID: 9201 RVA: 0x000636E8 File Offset: 0x000618E8
	private ConnectionRejectionCode? GetConnectionRejectionCode(ConnectionApproval connectionApproval)
	{
		int num = NetworkManager.Singleton.ConnectedClientsList.Count((NetworkClient c) => c.ClientId != connectionApproval.ClientID);
		bool flag = !string.IsNullOrEmpty(this.ServerManager.ServerConfig.password);
		bool useWhitelist = this.ServerManager.ServerConfig.useWhitelist;
		if (connectionApproval.ConnectionData == null || connectionApproval.ConnectionData.SteamId == null || connectionApproval.ConnectionData.JoinTicket == null || connectionApproval.ConnectionData.EnabledModIds == null)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.Unknown);
		}
		bool flag2 = this.ServerManager.AdminManager.IsServerAdmin(connectionApproval.ClientID, connectionApproval.ConnectionData.SteamId);
		bool flag3 = num >= this.ServerManager.ServerConfig.maxPlayers;
		bool flag4 = this.TimeoutManager.IsSteamIdTimedOut(connectionApproval.ConnectionData.SteamId);
		bool flag5 = this.BanManager.IsSteamIdBanned(connectionApproval.ConnectionData.SteamId);
		bool flag6 = this.BanManager.IsIpAddressBanned(connectionApproval.IpAddress);
		bool flag7 = this.WhitelistManager.IsSteamIdWhitelisted(connectionApproval.ConnectionData.SteamId);
		bool flag8 = string.IsNullOrEmpty(connectionApproval.ConnectionData.Password) && flag;
		bool flag9 = connectionApproval.ConnectionData.Password == this.ServerManager.ServerConfig.password || !flag;
		bool flag10 = this.ServerManager.ServerConfig.ClientRequiredModIds.Any((string modId) => !connectionApproval.ConnectionData.EnabledModIds.Contains(modId));
		if (flag3 && !flag2)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.ServerFull);
		}
		if (flag4)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.KickCooldown);
		}
		if (flag5 || flag6)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.Banned);
		}
		if (useWhitelist && !flag7)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.NotWhitelisted);
		}
		if (flag8)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.MissingPassword);
		}
		if (!flag9)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.InvalidPassword);
		}
		if (flag10)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.MissingMods);
		}
		return null;
	}

	// Token: 0x060023F2 RID: 9202 RVA: 0x00063918 File Offset: 0x00061B18
	private static ConnectionRejectionCode? GetPlayerDataRejectionCode(ConnectionApproval connectionApproval, PlayerData playerData)
	{
		if (playerData.steamId != connectionApproval.ConnectionData.SteamId)
		{
			ConnectionApprovalManager.Logger.Warning(string.Format("Client {0} claimed Steam ID {1} but its join ticket belongs to {2}", connectionApproval.ClientID, connectionApproval.ConnectionData.SteamId, playerData.steamId));
			return new ConnectionRejectionCode?(ConnectionRejectionCode.Unknown);
		}
		if (ModerationUtils.GetActivePlayerDataBan(playerData) != null)
		{
			return new ConnectionRejectionCode?(ConnectionRejectionCode.Banned);
		}
		return null;
	}

	// Token: 0x060023F3 RID: 9203 RVA: 0x00063990 File Offset: 0x00061B90
	private void StartApproval(ConnectionApproval connectionApproval)
	{
		ulong clientID = connectionApproval.ClientID;
		ConnectionApprovalManager.Logger.Info(string.Format("Started connection approval for client {0}", clientID));
		ConnectionRejectionCode? connectionRejectionCode = this.GetConnectionRejectionCode(connectionApproval);
		if (connectionRejectionCode == null)
		{
			connectionApproval.Halt();
			this.StartApprovalTimeout(clientID);
			connectionApproval.BackendRequest = new ServerConnectionApprovalRequest
			{
				ticket = connectionApproval.ConnectionData.JoinTicket
			};
			BackendTransportManager.Send(connectionApproval.BackendRequest);
			return;
		}
		this.RejectConnection(clientID, connectionRejectionCode.Value, null);
	}

	// Token: 0x060023F4 RID: 9204 RVA: 0x00063A18 File Offset: 0x00061C18
	private void OnClientConnectedToServer(ClientConnectedToServer message)
	{
		ulong clientId = message.ClientId;
		ConnectionApproval connectionApprovalByClientId = this.GetConnectionApprovalByClientId(clientId);
		if (connectionApprovalByClientId != null)
		{
			this.AnnounceIfApprovedAndConnected(connectionApprovalByClientId);
		}
	}

	// Token: 0x060023F5 RID: 9205 RVA: 0x00063A40 File Offset: 0x00061C40
	private void OnClientDisconnectedFromServer(ClientDisconnectedFromServer message)
	{
		ulong clientId = message.ClientId;
		ConnectionApproval connectionApprovalByClientId = this.GetConnectionApprovalByClientId(clientId);
		if (connectionApprovalByClientId == null)
		{
			return;
		}
		if (connectionApprovalByClientId.IsApproved)
		{
			EventManager.Trigger<ApprovedClientDisconnected>(new ApprovedClientDisconnected(clientId, connectionApprovalByClientId));
			BackendTransportManager.Send(new ServerPlayerLeftNotification
			{
				steamId = connectionApprovalByClientId.ConnectionData.SteamId
			});
		}
		this.RemoveConnectionApproval(clientId);
	}

	// Token: 0x060023F6 RID: 9206 RVA: 0x00063A97 File Offset: 0x00061C97
	private void OnServerStopped(ServerStopped message)
	{
		this.ClearConnectionApprovals();
	}

	// Token: 0x060023F7 RID: 9207 RVA: 0x00063A9F File Offset: 0x00061C9F
	private void OnReadinessChanged(ReadinessChanged message)
	{
		if (message.NewPhase == ServerReadinessPhase.Open && this.GetConnectionApprovalByClientId(0UL) != null)
		{
			this.RequestHostJoinTicket();
		}
	}

	// Token: 0x060023F8 RID: 9208 RVA: 0x00063ABC File Offset: 0x00061CBC
	private void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		if (message.NewAuthenticationPhase != AuthenticationPhase.Authenticated)
		{
			return;
		}
		foreach (ConnectionApproval connectionApproval in this.clientIdConnectionApprovalMap.Values)
		{
			if (ConnectionApprovalManager.IsApprovedAndConnected(connectionApproval))
			{
				ConnectionApprovalManager.ReportPlayerJoined(connectionApproval);
			}
		}
	}

	// Token: 0x060023F9 RID: 9209 RVA: 0x00063B28 File Offset: 0x00061D28
	private void OnPlayerJoinTicketResponded(PlayerJoinTicketResponded message)
	{
		if (message.Request != this.hostJoinTicketRequest)
		{
			return;
		}
		this.hostJoinTicketRequest = null;
		ConnectionApproval connectionApprovalByClientId = this.GetConnectionApprovalByClientId(0UL);
		if (connectionApprovalByClientId == null)
		{
			return;
		}
		if (!message.Response.success)
		{
			this.RejectConnection(0UL, ConnectionRejectionCode.Unknown, message.Response.errorData.message);
			return;
		}
		connectionApprovalByClientId.ConnectionData.JoinTicket = message.Response.data.ticket;
		this.StartApproval(connectionApprovalByClientId);
	}

	// Token: 0x060023FA RID: 9210 RVA: 0x00063BA8 File Offset: 0x00061DA8
	private void OnServerConnectionApprovalResponded(ServerConnectionApprovalResponded message)
	{
		ServerConnectionApprovalResponse response = message.Response;
		ConnectionApproval connectionApprovalByBackendRequest = this.GetConnectionApprovalByBackendRequest(message.Request);
		if (connectionApprovalByBackendRequest == null)
		{
			return;
		}
		ulong clientID = connectionApprovalByBackendRequest.ClientID;
		if (!response.success)
		{
			this.RejectConnection(clientID, ConnectionRejectionCode.Unknown, response.errorData.message);
			return;
		}
		PlayerData playerData = response.data.playerData;
		ConnectionRejectionCode? connectionRejectionCode = this.GetConnectionRejectionCode(connectionApprovalByBackendRequest);
		ConnectionRejectionCode? connectionRejectionCode2 = (connectionRejectionCode != null) ? connectionRejectionCode : ConnectionApprovalManager.GetPlayerDataRejectionCode(connectionApprovalByBackendRequest, playerData);
		if (connectionRejectionCode2 == null)
		{
			this.ApproveConnection(clientID, playerData);
			return;
		}
		this.RejectConnection(clientID, connectionRejectionCode2.Value, null);
	}

	// Token: 0x04000EED RID: 3821
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ConnectionApprovalManager");

	// Token: 0x04000EEE RID: 3822
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000EEF RID: 3823
	[HideInInspector]
	public ServerManager ServerManager;

	// Token: 0x04000EF0 RID: 3824
	[HideInInspector]
	public TimeoutManager TimeoutManager;

	// Token: 0x04000EF1 RID: 3825
	[HideInInspector]
	public BanManager BanManager;

	// Token: 0x04000EF2 RID: 3826
	[HideInInspector]
	public WhitelistManager WhitelistManager;

	// Token: 0x04000EF3 RID: 3827
	private Dictionary<ulong, ConnectionApproval> clientIdConnectionApprovalMap = new Dictionary<ulong, ConnectionApproval>();

	// Token: 0x04000EF4 RID: 3828
	private Dictionary<ulong, Coroutine> clientIdApprovalTimeoutMap = new Dictionary<ulong, Coroutine>();

	// Token: 0x04000EF5 RID: 3829
	private PlayerJoinTicketRequest hostJoinTicketRequest;
}
