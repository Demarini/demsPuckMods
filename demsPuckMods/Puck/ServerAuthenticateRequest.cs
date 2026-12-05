using System;

// Token: 0x0200015E RID: 350
public class ServerAuthenticateRequest : BackendRequest<ServerAuthenticateResponse>
{
	// Token: 0x06000A78 RID: 2680 RVA: 0x0001597A File Offset: 0x00013B7A
	public ServerAuthenticateRequest() : base("serverAuthenticateRequest", BackendIdentity.Anonymous)
	{
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00015988 File Offset: 0x00013B88
	// (set) Token: 0x06000A7A RID: 2682 RVA: 0x00015990 File Offset: 0x00013B90
	public ushort port { get; set; }

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00015999 File Offset: 0x00013B99
	// (set) Token: 0x06000A7C RID: 2684 RVA: 0x000159A1 File Offset: 0x00013BA1
	public bool isPublic { get; set; }

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000159AA File Offset: 0x00013BAA
	// (set) Token: 0x06000A7E RID: 2686 RVA: 0x000159B2 File Offset: 0x00013BB2
	public string deploymentId { get; set; }

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06000A7F RID: 2687 RVA: 0x000159BB File Offset: 0x00013BBB
	// (set) Token: 0x06000A80 RID: 2688 RVA: 0x000159C3 File Offset: 0x00013BC3
	public string trustKey { get; set; }

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x06000A81 RID: 2689 RVA: 0x000159CC File Offset: 0x00013BCC
	// (set) Token: 0x06000A82 RID: 2690 RVA: 0x000159D4 File Offset: 0x00013BD4
	public ushort version { get; set; }

	// Token: 0x06000A83 RID: 2691 RVA: 0x000159DD File Offset: 0x00013BDD
	protected override void TriggerResponded(ServerAuthenticateResponse response)
	{
		EventManager.Trigger<ServerAuthenticateResponded>(new ServerAuthenticateResponded(this, response));
	}
}
