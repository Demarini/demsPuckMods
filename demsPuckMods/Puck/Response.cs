using System;

// Token: 0x0200020E RID: 526
public class Response<TSuccessData, TErrorData>
{
	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06000F88 RID: 3976 RVA: 0x00047997 File Offset: 0x00045B97
	// (set) Token: 0x06000F89 RID: 3977 RVA: 0x0004799F File Offset: 0x00045B9F
	public bool success { get; set; }

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x06000F8A RID: 3978 RVA: 0x000479A8 File Offset: 0x00045BA8
	// (set) Token: 0x06000F8B RID: 3979 RVA: 0x000479B0 File Offset: 0x00045BB0
	public TSuccessData data { get; set; }

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x06000F8C RID: 3980 RVA: 0x000479B9 File Offset: 0x00045BB9
	// (set) Token: 0x06000F8D RID: 3981 RVA: 0x000479C1 File Offset: 0x00045BC1
	public TErrorData errorData { get; set; }
}
