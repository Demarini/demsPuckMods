using System;

// Token: 0x02000160 RID: 352
public class ServerMatchIssueCooldownNotification : BackendRequest
{
	// Token: 0x06000A86 RID: 2694 RVA: 0x00015A07 File Offset: 0x00013C07
	public ServerMatchIssueCooldownNotification() : base("serverMatchIssueCooldown", BackendIdentity.Server, false)
	{
	}

	// Token: 0x17000205 RID: 517
	// (get) Token: 0x06000A87 RID: 2695 RVA: 0x00015A16 File Offset: 0x00013C16
	// (set) Token: 0x06000A88 RID: 2696 RVA: 0x00015A1E File Offset: 0x00013C1E
	public string matchId { get; set; }

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06000A89 RID: 2697 RVA: 0x00015A27 File Offset: 0x00013C27
	// (set) Token: 0x06000A8A RID: 2698 RVA: 0x00015A2F File Offset: 0x00013C2F
	public string steamId { get; set; }
}
