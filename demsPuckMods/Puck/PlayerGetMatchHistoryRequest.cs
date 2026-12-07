using System.Text.Json.Serialization;

public class PlayerGetMatchHistoryRequest : MatchFilterRequest<PlayerGetMatchHistoryResponse>
{
	[JsonIgnore]
	public override bool ReusesRecentAnswer => true;

	public PlayerGetMatchHistoryRequest(MatchFilter filter)
		: base("playerGetMatchHistoryRequest", filter)
	{
	}

	protected override void TriggerResponded(PlayerGetMatchHistoryResponse response)
	{
		EventManager.Trigger(new PlayerGetMatchHistoryResponded(this, response));
	}
}
