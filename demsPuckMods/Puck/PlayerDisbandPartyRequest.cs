using System;

// Token: 0x0200014A RID: 330
public class PlayerDisbandPartyRequest : BackendRequest<PlayerDisbandPartyResponse>
{
	// Token: 0x06000A2A RID: 2602 RVA: 0x00015636 File Offset: 0x00013836
	public PlayerDisbandPartyRequest() : base("playerDisbandPartyRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x06000A2B RID: 2603 RVA: 0x00015644 File Offset: 0x00013844
	protected override void TriggerResponded(PlayerDisbandPartyResponse response)
	{
		EventManager.Trigger<PlayerDisbandPartyResponded>(new PlayerDisbandPartyResponded(this, response));
	}
}
