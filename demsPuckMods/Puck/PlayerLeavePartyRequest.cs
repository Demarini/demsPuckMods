using System;

// Token: 0x02000149 RID: 329
public class PlayerLeavePartyRequest : BackendRequest<PlayerLeavePartyResponse>
{
	// Token: 0x06000A28 RID: 2600 RVA: 0x0001561A File Offset: 0x0001381A
	public PlayerLeavePartyRequest() : base("playerLeavePartyRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x00015628 File Offset: 0x00013828
	protected override void TriggerResponded(PlayerLeavePartyResponse response)
	{
		EventManager.Trigger<PlayerLeavePartyResponded>(new PlayerLeavePartyResponded(this, response));
	}
}
