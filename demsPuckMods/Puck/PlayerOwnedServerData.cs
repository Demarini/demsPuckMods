using System;

// Token: 0x02000089 RID: 137
public class PlayerOwnedServerData
{
	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000C43C File Offset: 0x0000A63C
	// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000C444 File Offset: 0x0000A644
	public string id { get; set; }

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000C44D File Offset: 0x0000A64D
	// (set) Token: 0x06000466 RID: 1126 RVA: 0x0000C455 File Offset: 0x0000A655
	public ServerPhase phase { get; set; }

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x06000467 RID: 1127 RVA: 0x0000C45E File Offset: 0x0000A65E
	// (set) Token: 0x06000468 RID: 1128 RVA: 0x0000C466 File Offset: 0x0000A666
	public EndPoint endPoint { get; set; }
}
