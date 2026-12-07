using Unity.Netcode;
using UnityEngine;

public class ConnectionApproval
{
	public NetworkManager.ConnectionApprovalRequest Request;

	public NetworkManager.ConnectionApprovalResponse Response;

	public ConnectionData ConnectionData;

	public ServerConnectionApprovalRequest BackendRequest;

	public PlayerData PlayerData;

	public bool IsServerAdmin;

	public string IpAddress;

	public bool IsApproved;

	public bool IsInProgress;

	public float HaltedAt;

	public ulong ClientID => Request.ClientNetworkId;

	public bool IsHost => ClientID == 0;

	public void Halt()
	{
		IsInProgress = true;
		HaltedAt = Time.realtimeSinceStartup;
		Response.Pending = IsInProgress;
	}

	public float GetElapsedSinceHalted()
	{
		return Time.realtimeSinceStartup - HaltedAt;
	}

	public void Approve(PlayerData playerData, bool isServerAdmin)
	{
		PlayerData = playerData;
		IsServerAdmin = isServerAdmin;
		IsApproved = true;
		IsInProgress = false;
		Response.Approved = IsApproved;
		Response.Pending = IsInProgress;
	}

	public void Reject(string reason)
	{
		IsApproved = false;
		IsInProgress = false;
		Response.Reason = reason;
		Response.Approved = IsApproved;
		Response.Pending = IsInProgress;
	}
}
