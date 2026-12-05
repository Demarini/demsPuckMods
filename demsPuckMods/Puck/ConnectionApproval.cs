using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000411 RID: 1041
public class ConnectionApproval
{
	// Token: 0x17000593 RID: 1427
	// (get) Token: 0x060023D7 RID: 9175 RVA: 0x00063046 File Offset: 0x00061246
	public ulong ClientID
	{
		get
		{
			return this.Request.ClientNetworkId;
		}
	}

	// Token: 0x17000594 RID: 1428
	// (get) Token: 0x060023D8 RID: 9176 RVA: 0x00063053 File Offset: 0x00061253
	public bool IsHost
	{
		get
		{
			return this.ClientID == 0UL;
		}
	}

	// Token: 0x060023D9 RID: 9177 RVA: 0x0006305F File Offset: 0x0006125F
	public void Halt()
	{
		this.IsInProgress = true;
		this.HaltedAt = Time.realtimeSinceStartup;
		this.Response.Pending = this.IsInProgress;
	}

	// Token: 0x060023DA RID: 9178 RVA: 0x00063084 File Offset: 0x00061284
	public float GetElapsedSinceHalted()
	{
		return Time.realtimeSinceStartup - this.HaltedAt;
	}

	// Token: 0x060023DB RID: 9179 RVA: 0x00063092 File Offset: 0x00061292
	public void Approve(PlayerData playerData, bool isServerAdmin)
	{
		this.PlayerData = playerData;
		this.IsServerAdmin = isServerAdmin;
		this.IsApproved = true;
		this.IsInProgress = false;
		this.Response.Approved = this.IsApproved;
		this.Response.Pending = this.IsInProgress;
	}

	// Token: 0x060023DC RID: 9180 RVA: 0x000630D2 File Offset: 0x000612D2
	public void Reject(string reason)
	{
		this.IsApproved = false;
		this.IsInProgress = false;
		this.Response.Reason = reason;
		this.Response.Approved = this.IsApproved;
		this.Response.Pending = this.IsInProgress;
	}

	// Token: 0x04000EE3 RID: 3811
	public NetworkManager.ConnectionApprovalRequest Request;

	// Token: 0x04000EE4 RID: 3812
	public NetworkManager.ConnectionApprovalResponse Response;

	// Token: 0x04000EE5 RID: 3813
	public ConnectionData ConnectionData;

	// Token: 0x04000EE6 RID: 3814
	public ServerConnectionApprovalRequest BackendRequest;

	// Token: 0x04000EE7 RID: 3815
	public PlayerData PlayerData;

	// Token: 0x04000EE8 RID: 3816
	public bool IsServerAdmin;

	// Token: 0x04000EE9 RID: 3817
	public string IpAddress;

	// Token: 0x04000EEA RID: 3818
	public bool IsApproved;

	// Token: 0x04000EEB RID: 3819
	public bool IsInProgress;

	// Token: 0x04000EEC RID: 3820
	public float HaltedAt;
}
