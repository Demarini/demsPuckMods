using System;

// Token: 0x02000153 RID: 339
public class PlayerFinalizeTransactionRequest : BackendRequest<PlayerFinalizeTransactionResponse>
{
	// Token: 0x06000A4E RID: 2638 RVA: 0x000157CB File Offset: 0x000139CB
	public PlayerFinalizeTransactionRequest() : base("playerFinalizeTransactionRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x06000A4F RID: 2639 RVA: 0x000157D9 File Offset: 0x000139D9
	protected override void TriggerResponded(PlayerFinalizeTransactionResponse response)
	{
		EventManager.Trigger<PlayerFinalizeTransactionResponded>(new PlayerFinalizeTransactionResponded(this, response));
	}
}
