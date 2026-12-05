using System;

// Token: 0x02000151 RID: 337
public class PlayerSetIdentityRequest : BackendRequest<PlayerSetIdentityResponse>
{
	// Token: 0x06000A44 RID: 2628 RVA: 0x00015760 File Offset: 0x00013960
	public PlayerSetIdentityRequest() : base("playerSetIdentityRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0001576E File Offset: 0x0001396E
	// (set) Token: 0x06000A46 RID: 2630 RVA: 0x00015776 File Offset: 0x00013976
	public string username { get; set; }

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000A47 RID: 2631 RVA: 0x0001577F File Offset: 0x0001397F
	// (set) Token: 0x06000A48 RID: 2632 RVA: 0x00015787 File Offset: 0x00013987
	public int number { get; set; }

	// Token: 0x06000A49 RID: 2633 RVA: 0x00015790 File Offset: 0x00013990
	protected override void TriggerResponded(PlayerSetIdentityResponse response)
	{
		EventManager.Trigger<PlayerSetIdentityResponded>(new PlayerSetIdentityResponded(this, response));
	}
}
