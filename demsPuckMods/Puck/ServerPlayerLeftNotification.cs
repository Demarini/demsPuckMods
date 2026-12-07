public class ServerPlayerLeftNotification : BackendRequest
{
	public string steamId { get; set; }

	public ServerPlayerLeftNotification()
		: base("serverPlayerLeft", BackendIdentity.Server)
	{
	}
}
