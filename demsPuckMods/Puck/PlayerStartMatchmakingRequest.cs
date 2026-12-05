using System;

// Token: 0x0200014D RID: 333
public class PlayerStartMatchmakingRequest : BackendRequest<PlayerStartMatchmakingResponse>
{
	// Token: 0x06000A34 RID: 2612 RVA: 0x000156AC File Offset: 0x000138AC
	public PlayerStartMatchmakingRequest() : base("playerStartMatchmakingRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x06000A35 RID: 2613 RVA: 0x000156BA File Offset: 0x000138BA
	// (set) Token: 0x06000A36 RID: 2614 RVA: 0x000156C2 File Offset: 0x000138C2
	public string[] poolIds { get; set; }

	// Token: 0x06000A37 RID: 2615 RVA: 0x000156CB File Offset: 0x000138CB
	protected override void TriggerResponded(PlayerStartMatchmakingResponse response)
	{
		EventManager.Trigger<PlayerStartMatchmakingResponded>(new PlayerStartMatchmakingResponded(this, response));
	}
}
