using System.Text.Json.Serialization;

public abstract class BackendRequest
{
	[JsonIgnore]
	public string MessageName { get; }

	[JsonIgnore]
	public BackendIdentity Identity { get; }

	[JsonIgnore]
	public bool HasResponse { get; }

	[JsonIgnore]
	public virtual bool IsQuery => false;

	[JsonIgnore]
	public virtual bool CanTimeOut => false;

	[JsonIgnore]
	public virtual bool ReusesRecentAnswer => false;

	protected BackendRequest(string messageName, BackendIdentity identity, bool hasResponse = false)
	{
		MessageName = messageName;
		Identity = identity;
		HasResponse = hasResponse;
	}

	public virtual void RaiseResponse(InMessage response)
	{
	}

	public virtual void RaiseUnanswered(string reason)
	{
	}
}
public abstract class BackendRequest<TResponse> : BackendRequest where TResponse : Response, new()
{
	protected BackendRequest(string messageName, BackendIdentity identity)
		: base(messageName, identity, hasResponse: true)
	{
	}

	public sealed override void RaiseResponse(InMessage response)
	{
		TriggerResponded(response.GetData<TResponse>());
	}

	public sealed override void RaiseUnanswered(string reason)
	{
		TriggerResponded(Response.CreateUnanswered<TResponse>(reason));
	}

	protected abstract void TriggerResponded(TResponse response);
}
