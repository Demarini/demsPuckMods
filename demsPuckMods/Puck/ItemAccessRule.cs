using System.Text.Json.Serialization;

public class ItemAccessRule
{
	public int id { get; set; }

	public string name { get; set; }

	public int[] itemIds { get; set; } = new int[0];

	public int supporterLevel { get; set; }

	public double? startsAt { get; set; }

	public double? endsAt { get; set; }

	[JsonIgnore]
	public bool IsActive
	{
		get
		{
			if (!startsAt.HasValue || startsAt <= SteamIntegrationManager.ServerTimestamp)
			{
				if (endsAt.HasValue)
				{
					return SteamIntegrationManager.ServerTimestamp < endsAt;
				}
				return true;
			}
			return false;
		}
	}
}
