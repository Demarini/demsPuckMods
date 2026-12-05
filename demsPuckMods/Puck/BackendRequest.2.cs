using System;

// Token: 0x02000144 RID: 324
public abstract class BackendRequest<TResponse> : BackendRequest where TResponse : Response, new()
{
	// Token: 0x06000A11 RID: 2577 RVA: 0x000154C0 File Offset: 0x000136C0
	protected BackendRequest(string messageName, BackendIdentity identity) : base(messageName, identity, true)
	{
	}

	// Token: 0x06000A12 RID: 2578 RVA: 0x000154CB File Offset: 0x000136CB
	public sealed override void RaiseResponse(InMessage response)
	{
		this.TriggerResponded(response.GetData<TResponse>());
	}

	// Token: 0x06000A13 RID: 2579 RVA: 0x000154D9 File Offset: 0x000136D9
	public sealed override void RaiseUnanswered(string reason)
	{
		this.TriggerResponded(Response.CreateUnanswered<TResponse>(reason));
	}

	// Token: 0x06000A14 RID: 2580
	protected abstract void TriggerResponded(TResponse response);
}
