using System;

// Token: 0x02000164 RID: 356
public class PlayerServerLeftNotification : BackendRequest
{
	// Token: 0x06000A96 RID: 2710 RVA: 0x00015AA9 File Offset: 0x00013CA9
	public PlayerServerLeftNotification() : base("playerServerLeft", BackendIdentity.Player, false)
	{
	}
}
