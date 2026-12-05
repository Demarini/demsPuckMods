using System;

// Token: 0x02000211 RID: 529
public class TCPServerPreviewResponse : TCPServerMessage
{
	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x000232C0 File Offset: 0x000214C0
	// (set) Token: 0x06000FB1 RID: 4017 RVA: 0x000232C8 File Offset: 0x000214C8
	public string name { get; set; }

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x000232D1 File Offset: 0x000214D1
	// (set) Token: 0x06000FB3 RID: 4019 RVA: 0x000232D9 File Offset: 0x000214D9
	public int players { get; set; }

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x000232E2 File Offset: 0x000214E2
	// (set) Token: 0x06000FB5 RID: 4021 RVA: 0x000232EA File Offset: 0x000214EA
	public int maxPlayers { get; set; }

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x000232F3 File Offset: 0x000214F3
	// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x000232FB File Offset: 0x000214FB
	public bool isPasswordProtected { get; set; }

	// Token: 0x170002B8 RID: 696
	// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00023304 File Offset: 0x00021504
	// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x0002330C File Offset: 0x0002150C
	public string[] clientRequiredModIds { get; set; }

	// Token: 0x06000FBA RID: 4026 RVA: 0x00023315 File Offset: 0x00021515
	public TCPServerPreviewResponse()
	{
		base.type = TCPServerMessageType.PreviewResponse;
	}
}
