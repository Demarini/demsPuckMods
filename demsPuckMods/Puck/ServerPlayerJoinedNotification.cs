using System;

// Token: 0x02000161 RID: 353
public class ServerPlayerJoinedNotification : BackendRequest
{
	// Token: 0x06000A8B RID: 2699 RVA: 0x00015A38 File Offset: 0x00013C38
	public ServerPlayerJoinedNotification() : base("serverPlayerJoined", BackendIdentity.Server, false)
	{
	}

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00015A47 File Offset: 0x00013C47
	// (set) Token: 0x06000A8D RID: 2701 RVA: 0x00015A4F File Offset: 0x00013C4F
	public string steamId { get; set; }
}
