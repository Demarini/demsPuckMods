public class ServerConnectionApprovalRequest : BackendRequest<ServerConnectionApprovalResponse>
{
	public string ticket { get; set; }

	public ServerConnectionApprovalRequest()
		: base("serverConnectionApprovalRequest", BackendIdentity.Server)
	{
	}

	protected override void TriggerResponded(ServerConnectionApprovalResponse response)
	{
		EventManager.Trigger(new ServerConnectionApprovalResponded(this, response));
	}
}
