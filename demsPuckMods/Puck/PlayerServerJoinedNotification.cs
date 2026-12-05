using System;

// Token: 0x02000163 RID: 355
public class PlayerServerJoinedNotification : BackendRequest
{
	// Token: 0x06000A91 RID: 2705 RVA: 0x00015A78 File Offset: 0x00013C78
	public PlayerServerJoinedNotification() : base("playerServerJoined", BackendIdentity.Player, false)
	{
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00015A87 File Offset: 0x00013C87
	// (set) Token: 0x06000A93 RID: 2707 RVA: 0x00015A8F File Offset: 0x00013C8F
	public string ipAddress { get; set; }

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00015A98 File Offset: 0x00013C98
	// (set) Token: 0x06000A95 RID: 2709 RVA: 0x00015AA0 File Offset: 0x00013CA0
	public ushort port { get; set; }
}
