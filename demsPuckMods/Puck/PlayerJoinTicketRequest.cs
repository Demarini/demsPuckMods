using System.Text.Json.Serialization;

public class PlayerJoinTicketRequest : BackendRequest<PlayerJoinTicketResponse>
{
	[JsonIgnore]
	public override bool CanTimeOut => true;

	public string ipAddress { get; set; }

	public ushort port { get; set; }

	public PlayerJoinTicketRequest()
		: base("playerJoinTicketRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerJoinTicketResponse response)
	{
		EventManager.Trigger(new PlayerJoinTicketResponded(this, response));
	}
}
