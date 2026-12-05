using System;
using System.Text.Json.Serialization;

// Token: 0x020001F4 RID: 500
public class Disconnection
{
	// Token: 0x1700029D RID: 669
	// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x000204E5 File Offset: 0x0001E6E5
	// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x000204ED File Offset: 0x0001E6ED
	[JsonPropertyName("disconnectionCode")]
	public DisconnectionCode code { get; set; }

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x000204F6 File Offset: 0x0001E6F6
	// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x000204FE File Offset: 0x0001E6FE
	public string message { get; set; }

	// Token: 0x0400052C RID: 1324
	public const string CodePropertyName = "disconnectionCode";
}
