using System;
using System.Text.Json.Serialization;

// Token: 0x02000143 RID: 323
public abstract class BackendRequest
{
	// Token: 0x06000A08 RID: 2568 RVA: 0x00015488 File Offset: 0x00013688
	protected BackendRequest(string messageName, BackendIdentity identity, bool hasResponse = false)
	{
		this.MessageName = messageName;
		this.Identity = identity;
		this.HasResponse = hasResponse;
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06000A09 RID: 2569 RVA: 0x000154A5 File Offset: 0x000136A5
	[JsonIgnore]
	public string MessageName { get; }

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x06000A0A RID: 2570 RVA: 0x000154AD File Offset: 0x000136AD
	[JsonIgnore]
	public BackendIdentity Identity { get; }

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06000A0B RID: 2571 RVA: 0x000154B5 File Offset: 0x000136B5
	[JsonIgnore]
	public bool HasResponse { get; }

	// Token: 0x170001DC RID: 476
	// (get) Token: 0x06000A0C RID: 2572 RVA: 0x000154BD File Offset: 0x000136BD
	[JsonIgnore]
	public virtual bool IsQuery
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000A0D RID: 2573 RVA: 0x000154BD File Offset: 0x000136BD
	[JsonIgnore]
	public virtual bool CanTimeOut
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000A0E RID: 2574 RVA: 0x000154BD File Offset: 0x000136BD
	[JsonIgnore]
	public virtual bool ReusesRecentAnswer
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void RaiseResponse(InMessage response)
	{
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x00005A24 File Offset: 0x00003C24
	public virtual void RaiseUnanswered(string reason)
	{
	}
}
