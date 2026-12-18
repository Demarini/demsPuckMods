public class PlayerStartTransactionRequest : BackendRequest<PlayerStartTransactionResponse>
{
	public int offerId { get; set; }

	public PlayerStartTransactionRequest()
		: base("playerStartTransactionRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerStartTransactionResponse response)
	{
		EventManager.Trigger(new PlayerStartTransactionResponded(this, response));
	}
}
