using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[RequireComponent(typeof(ServerManager))]
[RequireComponent(typeof(TimeoutManager))]
[RequireComponent(typeof(BanManager))]
public class ConnectionApprovalManager : MonoBehaviourSingleton<ConnectionApprovalManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ConnectionApprovalManager");

	private readonly EventListener eventListener = new EventListener();

	[HideInInspector]
	public ServerManager ServerManager;

	[HideInInspector]
	public TimeoutManager TimeoutManager;

	[HideInInspector]
	public BanManager BanManager;

	[HideInInspector]
	public WhitelistManager WhitelistManager;

	private Dictionary<ulong, ConnectionApproval> clientIdConnectionApprovalMap = new Dictionary<ulong, ConnectionApproval>();

	private Dictionary<ulong, Coroutine> clientIdApprovalTimeoutMap = new Dictionary<ulong, Coroutine>();

	private PlayerJoinTicketRequest hostJoinTicketRequest;

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<ClientConnectedToServer>(OnClientConnectedToServer);
		eventListener.Subscribe<ClientDisconnectedFromServer>(OnClientDisconnectedFromServer);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		eventListener.Subscribe<ReadinessChanged>(OnReadinessChanged);
		eventListener.Subscribe<ServerAuthenticationPhaseChanged>(OnServerAuthenticationPhaseChanged);
		eventListener.Subscribe<PlayerJoinTicketResponded>(OnPlayerJoinTicketResponded);
		eventListener.Subscribe<ServerConnectionApprovalResponded>(OnServerConnectionApprovalResponded);
		ServerManager = GetComponent<ServerManager>();
		TimeoutManager = GetComponent<TimeoutManager>();
		BanManager = GetComponent<BanManager>();
		WhitelistManager = GetComponent<WhitelistManager>();
	}

	private void Start()
	{
		NetworkManager.Singleton.ConnectionApprovalCallback = ConnectionApprovalCallback;
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void ClearConnectionApprovals()
	{
		foreach (ulong item in clientIdApprovalTimeoutMap.Keys.ToList())
		{
			CancelApprovalTimeout(item);
		}
		clientIdConnectionApprovalMap.Clear();
		hostJoinTicketRequest = null;
	}

	private void ConnectionApprovalCallback(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
	{
		if (request.ClientNetworkId == 0L)
		{
			response.Approved = true;
			AddConnectionApproval(request, response);
		}
		else if (!ServerReadinessManager.IsOpen)
		{
			Logger.Info($"Rejected connection for client {request.ClientNetworkId}: server is starting up");
			response.Reason = GetRejectionReason(ConnectionRejectionCode.ServerStarting);
			response.Approved = false;
			response.Pending = false;
		}
		else
		{
			StartApproval(AddConnectionApproval(request, response));
		}
	}

	private ConnectionApproval AddConnectionApproval(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
	{
		ulong clientNetworkId = request.ClientNetworkId;
		ConnectionData connectionData = null;
		try
		{
			connectionData = JsonSerializer.Deserialize<ConnectionData>(Encoding.UTF8.GetString(request.Payload));
		}
		catch (Exception ex)
		{
			Logger.Error($"Error deserializing connection data for client {clientNetworkId}: {ex.Message}");
		}
		ConnectionApproval connectionApproval = new ConnectionApproval
		{
			Request = request,
			Response = response,
			ConnectionData = connectionData,
			IpAddress = ((clientNetworkId == 0L) ? "127.0.0.1" : ServerManager.UnityTransport.GetEndpoint(clientNetworkId).Address)
		};
		clientIdConnectionApprovalMap[clientNetworkId] = connectionApproval;
		return connectionApproval;
	}

	private void RemoveConnectionApproval(ulong clientId)
	{
		CancelApprovalTimeout(clientId);
		if (clientIdConnectionApprovalMap.ContainsKey(clientId))
		{
			clientIdConnectionApprovalMap.Remove(clientId);
		}
	}

	private ConnectionApproval GetConnectionApprovalByClientId(ulong clientId)
	{
		if (!clientIdConnectionApprovalMap.ContainsKey(clientId))
		{
			return null;
		}
		return clientIdConnectionApprovalMap[clientId];
	}

	private ConnectionApproval GetConnectionApprovalByBackendRequest(ServerConnectionApprovalRequest request)
	{
		return clientIdConnectionApprovalMap.Values.FirstOrDefault((ConnectionApproval approval) => approval.BackendRequest == request);
	}

	private void ApproveConnection(ulong clientId, PlayerData playerData)
	{
		if (clientIdConnectionApprovalMap.ContainsKey(clientId))
		{
			CancelApprovalTimeout(clientId);
			ConnectionApproval connectionApproval = clientIdConnectionApprovalMap[clientId];
			float elapsedSinceHalted = connectionApproval.GetElapsedSinceHalted();
			connectionApproval.Approve(playerData, ServerManager.AdminManager.IsServerAdmin(connectionApproval.ClientID, connectionApproval.ConnectionData.SteamId));
			Logger.Info($"Approved connection for client {clientId} after {elapsedSinceHalted:F2} s");
			EventManager.Trigger(new ConnectionApproved(clientId, connectionApproval));
			AnnounceIfApprovedAndConnected(connectionApproval);
		}
	}

	private void AnnounceIfApprovedAndConnected(ConnectionApproval connectionApproval)
	{
		if (IsApprovedAndConnected(connectionApproval))
		{
			EventManager.Trigger(new ApprovedClientConnected(connectionApproval.ClientID, connectionApproval));
			ReportPlayerJoined(connectionApproval);
		}
	}

	private static bool IsApprovedAndConnected(ConnectionApproval connectionApproval)
	{
		if (connectionApproval.IsApproved)
		{
			return NetworkManager.Singleton.ConnectedClients.ContainsKey(connectionApproval.ClientID);
		}
		return false;
	}

	private static void ReportPlayerJoined(ConnectionApproval connectionApproval)
	{
		BackendTransportManager.Send(new ServerPlayerJoinedNotification
		{
			steamId = connectionApproval.ConnectionData.SteamId
		});
	}

	private void RequestHostJoinTicket()
	{
		StartApprovalTimeout(0uL);
		EndPoint hostLoopbackEndPoint = ConnectionUtils.GetHostLoopbackEndPoint();
		hostJoinTicketRequest = new PlayerJoinTicketRequest
		{
			ipAddress = hostLoopbackEndPoint.ipAddress,
			port = hostLoopbackEndPoint.port
		};
		BackendTransportManager.Send(hostJoinTicketRequest);
	}

	private void StartApprovalTimeout(ulong clientId)
	{
		float approvalTimeout = ServerManager.ServerConfig.approvalTimeout;
		if (!(approvalTimeout <= 0f))
		{
			CancelApprovalTimeout(clientId);
			clientIdApprovalTimeoutMap.Add(clientId, StartCoroutine(ApprovalTimeout(clientId, approvalTimeout)));
		}
	}

	private void CancelApprovalTimeout(ulong clientId)
	{
		if (clientIdApprovalTimeoutMap.ContainsKey(clientId))
		{
			if (clientIdApprovalTimeoutMap[clientId] != null)
			{
				StopCoroutine(clientIdApprovalTimeoutMap[clientId]);
			}
			clientIdApprovalTimeoutMap.Remove(clientId);
		}
	}

	private IEnumerator ApprovalTimeout(ulong clientId, float timeout)
	{
		yield return new WaitForSecondsRealtime(timeout);
		clientIdApprovalTimeoutMap.Remove(clientId);
		ConnectionApproval connectionApprovalByClientId = GetConnectionApprovalByClientId(clientId);
		if (connectionApprovalByClientId != null && !connectionApprovalByClientId.IsApproved)
		{
			Logger.Warning($"Connection approval for client {clientId} timed out after {timeout} s, " + "the backend did not answer the approval request");
			RejectConnection(clientId, ConnectionRejectionCode.ApprovalTimedOut);
		}
	}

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
				clientRequiredModIds = ServerManager.ServerConfig.ClientRequiredModIds
			};
		}
		return JsonSerializer.Serialize(connectionRejection, new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	private void RejectConnection(ulong clientId, ConnectionRejectionCode code, string message = null)
	{
		if (clientIdConnectionApprovalMap.ContainsKey(clientId))
		{
			ConnectionApproval connectionApproval = clientIdConnectionApprovalMap[clientId];
			connectionApproval.Reject(GetRejectionReason(code, message));
			Logger.Info($"Rejected connection for client {clientId}: {ConnectionUtils.GetConnectionRejectionMessage(code, message)}");
			EventManager.Trigger(new ServerConnectionRejected(clientId, connectionApproval, code));
			RemoveConnectionApproval(clientId);
		}
	}

	private ConnectionRejectionCode? GetConnectionRejectionCode(ConnectionApproval connectionApproval)
	{
		int num = NetworkManager.Singleton.ConnectedClientsList.Count((NetworkClient c) => c.ClientId != connectionApproval.ClientID);
		bool flag = !string.IsNullOrEmpty(ServerManager.ServerConfig.password);
		bool useWhitelist = ServerManager.ServerConfig.useWhitelist;
		if (connectionApproval.ConnectionData == null || connectionApproval.ConnectionData.SteamId == null || connectionApproval.ConnectionData.JoinTicket == null || connectionApproval.ConnectionData.EnabledModIds == null)
		{
			return ConnectionRejectionCode.Unknown;
		}
		bool flag2 = ServerManager.AdminManager.IsServerAdmin(connectionApproval.ClientID, connectionApproval.ConnectionData.SteamId);
		bool num2 = num >= ServerManager.ServerConfig.maxPlayers;
		bool flag3 = TimeoutManager.IsSteamIdTimedOut(connectionApproval.ConnectionData.SteamId);
		bool flag4 = BanManager.IsSteamIdBanned(connectionApproval.ConnectionData.SteamId);
		bool flag5 = BanManager.IsIpAddressBanned(connectionApproval.IpAddress);
		bool flag6 = WhitelistManager.IsSteamIdWhitelisted(connectionApproval.ConnectionData.SteamId);
		bool flag7 = string.IsNullOrEmpty(connectionApproval.ConnectionData.Password) && flag;
		bool flag8 = connectionApproval.ConnectionData.Password == ServerManager.ServerConfig.password || !flag;
		bool flag9 = ServerManager.ServerConfig.ClientRequiredModIds.Any((string modId) => !Enumerable.Contains(connectionApproval.ConnectionData.EnabledModIds, modId));
		if (num2 && !flag2)
		{
			return ConnectionRejectionCode.ServerFull;
		}
		if (flag3)
		{
			return ConnectionRejectionCode.KickCooldown;
		}
		if (flag4 || flag5)
		{
			return ConnectionRejectionCode.Banned;
		}
		if (useWhitelist && !flag6)
		{
			return ConnectionRejectionCode.NotWhitelisted;
		}
		if (flag7)
		{
			return ConnectionRejectionCode.MissingPassword;
		}
		if (!flag8)
		{
			return ConnectionRejectionCode.InvalidPassword;
		}
		if (flag9)
		{
			return ConnectionRejectionCode.MissingMods;
		}
		return null;
	}

	private static ConnectionRejectionCode? GetPlayerDataRejectionCode(ConnectionApproval connectionApproval, PlayerData playerData)
	{
		if (playerData.steamId != connectionApproval.ConnectionData.SteamId)
		{
			Logger.Warning($"Client {connectionApproval.ClientID} claimed Steam ID {connectionApproval.ConnectionData.SteamId} but its join ticket belongs to {playerData.steamId}");
			return ConnectionRejectionCode.Unknown;
		}
		if (ModerationUtils.GetActivePlayerDataBan(playerData) != null)
		{
			return ConnectionRejectionCode.Banned;
		}
		return null;
	}

	private void StartApproval(ConnectionApproval connectionApproval)
	{
		ulong clientID = connectionApproval.ClientID;
		Logger.Info($"Started connection approval for client {clientID}");
		ConnectionRejectionCode? connectionRejectionCode = GetConnectionRejectionCode(connectionApproval);
		if (!connectionRejectionCode.HasValue)
		{
			connectionApproval.Halt();
			StartApprovalTimeout(clientID);
			connectionApproval.BackendRequest = new ServerConnectionApprovalRequest
			{
				ticket = connectionApproval.ConnectionData.JoinTicket
			};
			BackendTransportManager.Send(connectionApproval.BackendRequest);
		}
		else
		{
			RejectConnection(clientID, connectionRejectionCode.Value);
		}
	}

	private void OnClientConnectedToServer(ClientConnectedToServer message)
	{
		ulong clientId = message.ClientId;
		ConnectionApproval connectionApprovalByClientId = GetConnectionApprovalByClientId(clientId);
		if (connectionApprovalByClientId != null)
		{
			AnnounceIfApprovedAndConnected(connectionApprovalByClientId);
		}
	}

	private void OnClientDisconnectedFromServer(ClientDisconnectedFromServer message)
	{
		ulong clientId = message.ClientId;
		ConnectionApproval connectionApprovalByClientId = GetConnectionApprovalByClientId(clientId);
		if (connectionApprovalByClientId != null)
		{
			if (connectionApprovalByClientId.IsApproved)
			{
				EventManager.Trigger(new ApprovedClientDisconnected(clientId, connectionApprovalByClientId));
				BackendTransportManager.Send(new ServerPlayerLeftNotification
				{
					steamId = connectionApprovalByClientId.ConnectionData.SteamId
				});
			}
			RemoveConnectionApproval(clientId);
		}
	}

	private void OnServerStopped(ServerStopped message)
	{
		ClearConnectionApprovals();
	}

	private void OnReadinessChanged(ReadinessChanged message)
	{
		if (message.NewPhase == ServerReadinessPhase.Open && GetConnectionApprovalByClientId(0uL) != null)
		{
			RequestHostJoinTicket();
		}
	}

	private void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		if (message.NewAuthenticationPhase != AuthenticationPhase.Authenticated)
		{
			return;
		}
		foreach (ConnectionApproval value in clientIdConnectionApprovalMap.Values)
		{
			if (IsApprovedAndConnected(value))
			{
				ReportPlayerJoined(value);
			}
		}
	}

	private void OnPlayerJoinTicketResponded(PlayerJoinTicketResponded message)
	{
		if (message.Request != hostJoinTicketRequest)
		{
			return;
		}
		hostJoinTicketRequest = null;
		ConnectionApproval connectionApprovalByClientId = GetConnectionApprovalByClientId(0uL);
		if (connectionApprovalByClientId != null)
		{
			if (!message.Response.success)
			{
				RejectConnection(0uL, ConnectionRejectionCode.Unknown, message.Response.errorData.message);
				return;
			}
			connectionApprovalByClientId.ConnectionData.JoinTicket = message.Response.data.ticket;
			StartApproval(connectionApprovalByClientId);
		}
	}

	private void OnServerConnectionApprovalResponded(ServerConnectionApprovalResponded message)
	{
		ServerConnectionApprovalResponse response = message.Response;
		ConnectionApproval connectionApprovalByBackendRequest = GetConnectionApprovalByBackendRequest(message.Request);
		if (connectionApprovalByBackendRequest == null)
		{
			return;
		}
		ulong clientID = connectionApprovalByBackendRequest.ClientID;
		if (response.success)
		{
			PlayerData playerData = response.data.playerData;
			ConnectionRejectionCode? connectionRejectionCode = GetConnectionRejectionCode(connectionApprovalByBackendRequest) ?? GetPlayerDataRejectionCode(connectionApprovalByBackendRequest, playerData);
			if (!connectionRejectionCode.HasValue)
			{
				ApproveConnection(clientID, playerData);
			}
			else
			{
				RejectConnection(clientID, connectionRejectionCode.Value);
			}
		}
		else
		{
			RejectConnection(clientID, ConnectionRejectionCode.Unknown, response.errorData.message);
		}
	}
}
