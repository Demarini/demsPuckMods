public class ServerMatchIssueCooldownNotification : BackendRequest
{
	public string matchId { get; set; }

	public string steamId { get; set; }

	public ServerMatchIssueCooldownNotification()
		: base("serverMatchIssueCooldown", BackendIdentity.Server)
	{
	}
}
