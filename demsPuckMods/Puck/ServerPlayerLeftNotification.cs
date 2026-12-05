using System;

// Token: 0x02000162 RID: 354
public class ServerPlayerLeftNotification : BackendRequest
{
	// Token: 0x06000A8E RID: 2702 RVA: 0x00015A58 File Offset: 0x00013C58
	public ServerPlayerLeftNotification() : base("serverPlayerLeft", BackendIdentity.Server, false)
	{
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00015A67 File Offset: 0x00013C67
	// (set) Token: 0x06000A90 RID: 2704 RVA: 0x00015A6F File Offset: 0x00013C6F
	public string steamId { get; set; }
}
