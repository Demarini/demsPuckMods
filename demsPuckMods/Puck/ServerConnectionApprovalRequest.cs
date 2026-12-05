using System;

// Token: 0x0200015D RID: 349
public class ServerConnectionApprovalRequest : BackendRequest<ServerConnectionApprovalResponse>
{
	// Token: 0x06000A74 RID: 2676 RVA: 0x0001594D File Offset: 0x00013B4D
	public ServerConnectionApprovalRequest() : base("serverConnectionApprovalRequest", BackendIdentity.Server)
	{
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0001595B File Offset: 0x00013B5B
	// (set) Token: 0x06000A76 RID: 2678 RVA: 0x00015963 File Offset: 0x00013B63
	public string ticket { get; set; }

	// Token: 0x06000A77 RID: 2679 RVA: 0x0001596C File Offset: 0x00013B6C
	protected override void TriggerResponded(ServerConnectionApprovalResponse response)
	{
		EventManager.Trigger<ServerConnectionApprovalResponded>(new ServerConnectionApprovalResponded(this, response));
	}
}
