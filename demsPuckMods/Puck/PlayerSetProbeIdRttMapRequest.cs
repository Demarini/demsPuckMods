using System.Collections.Generic;
using System.Text.Json.Serialization;

public class PlayerSetProbeIdRttMapRequest : BackendRequest<PlayerSetProbeIdRttMapResponse>
{
	public IReadOnlyDictionary<string, int> probeIdRttMap { get; set; }

	[JsonIgnore]
	public string GroupId { get; set; }

	public PlayerSetProbeIdRttMapRequest()
		: base("playerSetProbeIdRttMapRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerSetProbeIdRttMapResponse response)
	{
		EventManager.Trigger(new PlayerSetProbeIdRttMapResponded(this, response));
	}
}
