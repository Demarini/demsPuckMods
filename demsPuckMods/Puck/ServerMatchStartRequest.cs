using System;

// Token: 0x02000166 RID: 358
public class ServerMatchStartRequest : BackendRequest<ServerMatchStartResponse>
{
	// Token: 0x06000A9B RID: 2715 RVA: 0x00015AE5 File Offset: 0x00013CE5
	public ServerMatchStartRequest() : base("serverMatchStart", BackendIdentity.Server)
	{
	}

	// Token: 0x1700020C RID: 524
	// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00015AF3 File Offset: 0x00013CF3
	// (set) Token: 0x06000A9D RID: 2717 RVA: 0x00015AFB File Offset: 0x00013CFB
	public string matchId { get; set; }

	// Token: 0x06000A9E RID: 2718 RVA: 0x00015B04 File Offset: 0x00013D04
	protected override void TriggerResponded(ServerMatchStartResponse response)
	{
		EventManager.Trigger<ServerMatchStartResponded>(new ServerMatchStartResponded(this, response));
	}
}
