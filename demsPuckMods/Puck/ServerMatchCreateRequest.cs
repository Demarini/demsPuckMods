public class ServerMatchCreateRequest : BackendRequest<ServerMatchCreateResponse>
{
	public string gameMode { get; set; }

	public ServerMatchCreateRequest()
		: base("serverMatchCreate", BackendIdentity.Server)
	{
	}

	protected override void TriggerResponded(ServerMatchCreateResponse response)
	{
		EventManager.Trigger(new ServerMatchCreateResponded(this, response));
	}
}
