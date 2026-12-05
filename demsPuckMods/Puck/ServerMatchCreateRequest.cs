using System;

// Token: 0x02000165 RID: 357
public class ServerMatchCreateRequest : BackendRequest<ServerMatchCreateResponse>
{
	// Token: 0x06000A97 RID: 2711 RVA: 0x00015AB8 File Offset: 0x00013CB8
	public ServerMatchCreateRequest() : base("serverMatchCreate", BackendIdentity.Server)
	{
	}

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x06000A98 RID: 2712 RVA: 0x00015AC6 File Offset: 0x00013CC6
	// (set) Token: 0x06000A99 RID: 2713 RVA: 0x00015ACE File Offset: 0x00013CCE
	public string gameMode { get; set; }

	// Token: 0x06000A9A RID: 2714 RVA: 0x00015AD7 File Offset: 0x00013CD7
	protected override void TriggerResponded(ServerMatchCreateResponse response)
	{
		EventManager.Trigger<ServerMatchCreateResponded>(new ServerMatchCreateResponded(this, response));
	}
}
