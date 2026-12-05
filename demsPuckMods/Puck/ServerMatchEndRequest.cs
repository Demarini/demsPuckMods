using System;

// Token: 0x02000167 RID: 359
public class ServerMatchEndRequest : BackendRequest<ServerMatchEndResponse>
{
	// Token: 0x06000A9F RID: 2719 RVA: 0x00015B12 File Offset: 0x00013D12
	public ServerMatchEndRequest() : base("serverMatchEnd", BackendIdentity.Server)
	{
	}

	// Token: 0x1700020D RID: 525
	// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x00015B20 File Offset: 0x00013D20
	// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x00015B28 File Offset: 0x00013D28
	public string matchId { get; set; }

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00015B31 File Offset: 0x00013D31
	// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x00015B39 File Offset: 0x00013D39
	public GameResult gameResult { get; set; }

	// Token: 0x06000AA4 RID: 2724 RVA: 0x00015B42 File Offset: 0x00013D42
	protected override void TriggerResponded(ServerMatchEndResponse response)
	{
		EventManager.Trigger<ServerMatchEndResponded>(new ServerMatchEndResponded(this, response));
	}
}
