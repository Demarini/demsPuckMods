using System;

// Token: 0x02000147 RID: 327
public class PlayerAuthenticateRequest : BackendRequest<PlayerAuthenticateResponse>
{
	// Token: 0x06000A20 RID: 2592 RVA: 0x000155C0 File Offset: 0x000137C0
	public PlayerAuthenticateRequest() : base("playerAuthenticateRequest", BackendIdentity.Anonymous)
	{
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06000A21 RID: 2593 RVA: 0x000155CE File Offset: 0x000137CE
	// (set) Token: 0x06000A22 RID: 2594 RVA: 0x000155D6 File Offset: 0x000137D6
	public string ticket { get; set; }

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06000A23 RID: 2595 RVA: 0x000155DF File Offset: 0x000137DF
	// (set) Token: 0x06000A24 RID: 2596 RVA: 0x000155E7 File Offset: 0x000137E7
	public ushort version { get; set; }

	// Token: 0x06000A25 RID: 2597 RVA: 0x000155F0 File Offset: 0x000137F0
	protected override void TriggerResponded(PlayerAuthenticateResponse response)
	{
		EventManager.Trigger<PlayerAuthenticateResponded>(new PlayerAuthenticateResponded(this, response));
	}
}
