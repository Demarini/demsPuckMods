using System;

// Token: 0x0200014E RID: 334
public class PlayerStopMatchmakingRequest : BackendRequest<PlayerStopMatchmakingResponse>
{
	// Token: 0x06000A38 RID: 2616 RVA: 0x000156D9 File Offset: 0x000138D9
	public PlayerStopMatchmakingRequest() : base("playerStopMatchmakingRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x000156E7 File Offset: 0x000138E7
	protected override void TriggerResponded(PlayerStopMatchmakingResponse response)
	{
		EventManager.Trigger<PlayerStopMatchmakingResponded>(new PlayerStopMatchmakingResponded(this, response));
	}
}
