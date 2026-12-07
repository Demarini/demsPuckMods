using System.Collections.Generic;

public class ServerMatchCancelRequest : BackendRequest<ServerMatchCancelResponse>
{
	public string matchId { get; set; }

	public IReadOnlyCollection<PlayerResult> playerResults { get; set; }

	public ServerMatchCancelRequest()
		: base("serverMatchCancel", BackendIdentity.Server)
	{
	}

	protected override void TriggerResponded(ServerMatchCancelResponse response)
	{
		EventManager.Trigger(new ServerMatchCancelResponded(this, response));
	}
}
