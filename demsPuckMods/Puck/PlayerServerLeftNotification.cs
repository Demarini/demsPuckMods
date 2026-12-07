public class PlayerServerLeftNotification : BackendRequest
{
	public PlayerServerLeftNotification()
		: base("playerServerLeft", BackendIdentity.Player)
	{
	}
}
