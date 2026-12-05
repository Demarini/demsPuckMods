using System;

// Token: 0x0200014C RID: 332
public class PlayerJoinPartyRequest : BackendRequest<PlayerJoinPartyResponse>
{
	// Token: 0x06000A30 RID: 2608 RVA: 0x0001567F File Offset: 0x0001387F
	public PlayerJoinPartyRequest() : base("playerJoinPartyRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0001568D File Offset: 0x0001388D
	// (set) Token: 0x06000A32 RID: 2610 RVA: 0x00015695 File Offset: 0x00013895
	public string steamLobbyId { get; set; }

	// Token: 0x06000A33 RID: 2611 RVA: 0x0001569E File Offset: 0x0001389E
	protected override void TriggerResponded(PlayerJoinPartyResponse response)
	{
		EventManager.Trigger<PlayerJoinPartyResponded>(new PlayerJoinPartyResponded(this, response));
	}
}
