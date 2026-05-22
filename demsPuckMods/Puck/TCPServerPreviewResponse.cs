using System;

// Token: 0x0200020D RID: 525
public class TCPServerPreviewResponse : TCPServerMessage
{
	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06000F7D RID: 3965 RVA: 0x00047933 File Offset: 0x00045B33
	// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0004793B File Offset: 0x00045B3B
	public string name { get; set; }

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00047944 File Offset: 0x00045B44
	// (set) Token: 0x06000F80 RID: 3968 RVA: 0x0004794C File Offset: 0x00045B4C
	public int players { get; set; }

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x06000F81 RID: 3969 RVA: 0x00047955 File Offset: 0x00045B55
	// (set) Token: 0x06000F82 RID: 3970 RVA: 0x0004795D File Offset: 0x00045B5D
	public int maxPlayers { get; set; }

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x06000F83 RID: 3971 RVA: 0x00047966 File Offset: 0x00045B66
	// (set) Token: 0x06000F84 RID: 3972 RVA: 0x0004796E File Offset: 0x00045B6E
	public bool isPasswordProtected { get; set; }

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x06000F85 RID: 3973 RVA: 0x00047977 File Offset: 0x00045B77
	// (set) Token: 0x06000F86 RID: 3974 RVA: 0x0004797F File Offset: 0x00045B7F
	public string[] clientRequiredModIds { get; set; }

	// Token: 0x06000F87 RID: 3975 RVA: 0x00047988 File Offset: 0x00045B88
	public TCPServerPreviewResponse()
	{
		base.type = TCPServerMessageType.PreviewResponse;
	}
}
