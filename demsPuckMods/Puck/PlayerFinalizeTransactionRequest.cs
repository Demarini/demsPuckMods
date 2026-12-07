public class PlayerFinalizeTransactionRequest : BackendRequest<PlayerFinalizeTransactionResponse>
{
	public PlayerFinalizeTransactionRequest()
		: base("playerFinalizeTransactionRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerFinalizeTransactionResponse response)
	{
		EventManager.Trigger(new PlayerFinalizeTransactionResponded(this, response));
	}
}
