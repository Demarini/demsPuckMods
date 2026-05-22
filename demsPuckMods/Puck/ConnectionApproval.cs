using System;
using Unity.Netcode;

// Token: 0x0200011D RID: 285
public class ConnectionApproval
{
	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x060007EC RID: 2028 RVA: 0x000269C8 File Offset: 0x00024BC8
	public ulong ClientID
	{
		get
		{
			return this.Request.ClientNetworkId;
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x060007ED RID: 2029 RVA: 0x000269D5 File Offset: 0x00024BD5
	public bool IsHost
	{
		get
		{
			return this.ClientID == 0UL;
		}
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x000269E1 File Offset: 0x00024BE1
	public void Halt()
	{
		this.IsInProgress = true;
		this.Response.Pending = this.IsInProgress;
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x000269FB File Offset: 0x00024BFB
	public void Approve(PlayerData playerData)
	{
		this.PlayerData = playerData;
		this.IsApproved = true;
		this.IsInProgress = false;
		this.Response.Approved = this.IsApproved;
		this.Response.Pending = this.IsInProgress;
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00026A34 File Offset: 0x00024C34
	public void Reject(string reason)
	{
		this.IsApproved = false;
		this.IsInProgress = false;
		this.Response.Reason = reason;
		this.Response.Approved = this.IsApproved;
		this.Response.Pending = this.IsInProgress;
	}

	// Token: 0x040004C9 RID: 1225
	public NetworkManager.ConnectionApprovalRequest Request;

	// Token: 0x040004CA RID: 1226
	public NetworkManager.ConnectionApprovalResponse Response;

	// Token: 0x040004CB RID: 1227
	public ConnectionData ConnectionData;

	// Token: 0x040004CC RID: 1228
	public PlayerData PlayerData;

	// Token: 0x040004CD RID: 1229
	public string IpAddress;

	// Token: 0x040004CE RID: 1230
	public bool IsApproved;

	// Token: 0x040004CF RID: 1231
	public bool IsInProgress;
}
