using System.Text.Json.Serialization;

public abstract class BackendQuery<TResponse> : BackendRequest<TResponse> where TResponse : Response, new()
{
	[JsonIgnore]
	public sealed override bool IsQuery => true;

	[JsonIgnore]
	public sealed override bool CanTimeOut => true;

	protected BackendQuery(string messageName, BackendIdentity identity)
		: base(messageName, identity)
	{
	}
}
