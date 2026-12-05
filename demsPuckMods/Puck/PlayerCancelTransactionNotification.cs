using System;

// Token: 0x02000154 RID: 340
public class PlayerCancelTransactionNotification : BackendRequest
{
	// Token: 0x06000A50 RID: 2640 RVA: 0x000157E7 File Offset: 0x000139E7
	public PlayerCancelTransactionNotification() : base("playerCancelTransaction", BackendIdentity.Player, false)
	{
	}
}
