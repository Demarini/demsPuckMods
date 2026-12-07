public class ServerAuthenticateRequest : BackendRequest<ServerAuthenticateResponse>
{
	public ushort port { get; set; }

	public bool isPublic { get; set; }

	public string deploymentId { get; set; }

	public string trustKey { get; set; }

	public ushort version { get; set; }

	public ServerAuthenticateRequest()
		: base("serverAuthenticateRequest", BackendIdentity.Anonymous)
	{
	}

	protected override void TriggerResponded(ServerAuthenticateResponse response)
	{
		EventManager.Trigger(new ServerAuthenticateResponded(this, response));
	}
}
