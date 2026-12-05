using System;

// Token: 0x0200010D RID: 269
public class Response<TSuccessData, TErrorData> : Response where TErrorData : BaseErrorResponseData, new()
{
	// Token: 0x170001BD RID: 445
	// (get) Token: 0x0600099A RID: 2458 RVA: 0x000151FC File Offset: 0x000133FC
	// (set) Token: 0x0600099B RID: 2459 RVA: 0x00015204 File Offset: 0x00013404
	public TSuccessData data { get; set; }

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x0600099C RID: 2460 RVA: 0x0001520D File Offset: 0x0001340D
	// (set) Token: 0x0600099D RID: 2461 RVA: 0x00015215 File Offset: 0x00013415
	public TErrorData errorData { get; set; }

	// Token: 0x0600099E RID: 2462 RVA: 0x0001521E File Offset: 0x0001341E
	protected override void SetError(string message)
	{
		TErrorData terrorData = Activator.CreateInstance<TErrorData>();
		terrorData.message = message;
		this.errorData = terrorData;
	}
}
