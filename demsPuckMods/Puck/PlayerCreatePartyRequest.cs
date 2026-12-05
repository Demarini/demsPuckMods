using System;

// Token: 0x02000148 RID: 328
public class PlayerCreatePartyRequest : BackendRequest<PlayerCreatePartyResponse>
{
	// Token: 0x06000A26 RID: 2598 RVA: 0x000155FE File Offset: 0x000137FE
	public PlayerCreatePartyRequest() : base("playerCreatePartyRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x0001560C File Offset: 0x0001380C
	protected override void TriggerResponded(PlayerCreatePartyResponse response)
	{
		EventManager.Trigger<PlayerCreatePartyResponded>(new PlayerCreatePartyResponded(this, response));
	}
}
