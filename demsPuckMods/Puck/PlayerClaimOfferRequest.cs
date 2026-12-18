public class PlayerClaimOfferRequest : BackendRequest<PlayerClaimOfferResponse>
{
	public int offerId { get; set; }

	public PlayerClaimOfferRequest()
		: base("playerClaimOfferRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerClaimOfferResponse response)
	{
		EventManager.Trigger(new PlayerClaimOfferResponded(this, response));
	}
}
