using System;

// Token: 0x0200014B RID: 331
public class PlayerUpdatePartyRequest : BackendRequest<PlayerUpdatePartyResponse>
{
	// Token: 0x06000A2C RID: 2604 RVA: 0x00015652 File Offset: 0x00013852
	public PlayerUpdatePartyRequest() : base("playerUpdatePartyRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00015660 File Offset: 0x00013860
	// (set) Token: 0x06000A2E RID: 2606 RVA: 0x00015668 File Offset: 0x00013868
	public string steamLobbyId { get; set; }

	// Token: 0x06000A2F RID: 2607 RVA: 0x00015671 File Offset: 0x00013871
	protected override void TriggerResponded(PlayerUpdatePartyResponse response)
	{
		EventManager.Trigger<PlayerUpdatePartyResponded>(new PlayerUpdatePartyResponded(this, response));
	}
}
