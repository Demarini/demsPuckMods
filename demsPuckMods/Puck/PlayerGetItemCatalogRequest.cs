using System.Text.Json.Serialization;

public class PlayerGetItemCatalogRequest : BackendQuery<PlayerGetItemCatalogResponse>
{
	public string itemsVersion { get; set; }

	[JsonIgnore]
	public int Sequence { get; set; }

	public PlayerGetItemCatalogRequest()
		: base("playerGetItemCatalogRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerGetItemCatalogResponse response)
	{
		EventManager.Trigger(new PlayerGetItemCatalogResponded(this, response));
	}
}
