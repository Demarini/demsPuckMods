public class PlayerServerJoinedNotification : BackendRequest
{
	public string ipAddress { get; set; }

	public ushort port { get; set; }

	public PlayerServerJoinedNotification()
		: base("playerServerJoined", BackendIdentity.Player)
	{
	}
}
