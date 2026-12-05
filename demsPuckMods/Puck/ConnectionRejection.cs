using System;
using Unity.Netcode;

// Token: 0x020001EF RID: 495
public class ConnectionRejection
{
	// Token: 0x17000294 RID: 660
	// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00020180 File Offset: 0x0001E380
	// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x00020188 File Offset: 0x0001E388
	public ConnectionRejectionCode code { get; set; }

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x00020191 File Offset: 0x0001E391
	// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x00020199 File Offset: 0x0001E399
	public string message { get; set; }

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x000201A2 File Offset: 0x0001E3A2
	// (set) Token: 0x06000ED6 RID: 3798 RVA: 0x000201AA File Offset: 0x0001E3AA
	public ConnectionRejectionData data { get; set; }

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x000201B3 File Offset: 0x0001E3B3
	// (set) Token: 0x06000ED8 RID: 3800 RVA: 0x000201BB File Offset: 0x0001E3BB
	public NetworkTransport.DisconnectEvents? disconnectEvent { get; set; }

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x000201C4 File Offset: 0x0001E3C4
	// (set) Token: 0x06000EDA RID: 3802 RVA: 0x000201CC File Offset: 0x0001E3CC
	public string transportMessage { get; set; }
}
