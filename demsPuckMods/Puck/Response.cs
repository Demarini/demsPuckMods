using System;
using System.Text.Json.Serialization;

// Token: 0x0200010C RID: 268
public abstract class Response
{
	// Token: 0x170001BA RID: 442
	// (get) Token: 0x06000992 RID: 2450 RVA: 0x000151A6 File Offset: 0x000133A6
	// (set) Token: 0x06000993 RID: 2451 RVA: 0x000151AE File Offset: 0x000133AE
	public bool success { get; set; }

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06000994 RID: 2452 RVA: 0x000151B7 File Offset: 0x000133B7
	// (set) Token: 0x06000995 RID: 2453 RVA: 0x000151BF File Offset: 0x000133BF
	[JsonIgnore]
	public bool IsUnanswered { get; private set; }

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x06000996 RID: 2454 RVA: 0x000151C8 File Offset: 0x000133C8
	[JsonIgnore]
	public bool IsRefused
	{
		get
		{
			return !this.success && !this.IsUnanswered;
		}
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x000151DD File Offset: 0x000133DD
	public static TResponse CreateUnanswered<TResponse>(string reason) where TResponse : Response, new()
	{
		TResponse tresponse = Activator.CreateInstance<TResponse>();
		tresponse.IsUnanswered = true;
		tresponse.SetError(reason);
		return tresponse;
	}

	// Token: 0x06000998 RID: 2456
	protected abstract void SetError(string message);
}
