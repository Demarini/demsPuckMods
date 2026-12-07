public class PlayerCancelTransactionNotification : BackendRequest
{
	public PlayerCancelTransactionNotification()
		: base("playerCancelTransaction", BackendIdentity.Player)
	{
	}
}
