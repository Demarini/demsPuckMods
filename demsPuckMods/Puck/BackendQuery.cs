using System;
using System.Text.Json.Serialization;

// Token: 0x02000145 RID: 325
public abstract class BackendQuery<TResponse> : BackendRequest<!0> where TResponse : Response, new()
{
	// Token: 0x06000A15 RID: 2581 RVA: 0x000154E7 File Offset: 0x000136E7
	protected BackendQuery(string messageName, BackendIdentity identity) : base(messageName, identity)
	{
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000A16 RID: 2582 RVA: 0x000154F1 File Offset: 0x000136F1
	[JsonIgnore]
	public sealed override bool IsQuery
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000A17 RID: 2583 RVA: 0x000154F1 File Offset: 0x000136F1
	[JsonIgnore]
	public sealed override bool CanTimeOut
	{
		get
		{
			return true;
		}
	}
}
