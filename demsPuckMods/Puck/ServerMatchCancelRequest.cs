using System;
using System.Collections.Generic;

// Token: 0x02000168 RID: 360
public class ServerMatchCancelRequest : BackendRequest<ServerMatchCancelResponse>
{
	// Token: 0x06000AA5 RID: 2725 RVA: 0x00015B50 File Offset: 0x00013D50
	public ServerMatchCancelRequest() : base("serverMatchCancel", BackendIdentity.Server)
	{
	}

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00015B5E File Offset: 0x00013D5E
	// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x00015B66 File Offset: 0x00013D66
	public string matchId { get; set; }

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00015B6F File Offset: 0x00013D6F
	// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x00015B77 File Offset: 0x00013D77
	public IReadOnlyCollection<PlayerResult> playerResults { get; set; }

	// Token: 0x06000AAA RID: 2730 RVA: 0x00015B80 File Offset: 0x00013D80
	protected override void TriggerResponded(ServerMatchCancelResponse response)
	{
		EventManager.Trigger<ServerMatchCancelResponded>(new ServerMatchCancelResponded(this, response));
	}
}
