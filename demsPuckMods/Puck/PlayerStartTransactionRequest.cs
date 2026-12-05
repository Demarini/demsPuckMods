using System;

// Token: 0x02000152 RID: 338
public class PlayerStartTransactionRequest : BackendRequest<PlayerStartTransactionResponse>
{
	// Token: 0x06000A4A RID: 2634 RVA: 0x0001579E File Offset: 0x0001399E
	public PlayerStartTransactionRequest() : base("playerStartTransactionRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000157AC File Offset: 0x000139AC
	// (set) Token: 0x06000A4C RID: 2636 RVA: 0x000157B4 File Offset: 0x000139B4
	public int itemId { get; set; }

	// Token: 0x06000A4D RID: 2637 RVA: 0x000157BD File Offset: 0x000139BD
	protected override void TriggerResponded(PlayerStartTransactionResponse response)
	{
		EventManager.Trigger<PlayerStartTransactionResponded>(new PlayerStartTransactionResponded(this, response));
	}
}
