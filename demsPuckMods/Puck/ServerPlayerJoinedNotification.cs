public class ServerPlayerJoinedNotification : BackendRequest
{
	public string steamId { get; set; }

	public ServerPlayerJoinedNotification()
		: base("serverPlayerJoined", BackendIdentity.Server)
	{
	}
}
