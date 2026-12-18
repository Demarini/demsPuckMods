using System.Linq;
using System.Text.Json.Serialization;

public class PlayerGroupData
{
	private static readonly string[] QueueStatusesByHope = new string[6] { "NoServer", "NoBalance", "NoPlayers", "Pending", "NoRttMap", "NoCommonProbe" };

	public string id { get; set; }

	public PlayerGroupPoolData[] pools { get; set; }

	public string ownerSteamId { get; set; }

	public string[] memberSteamIds { get; set; }

	[JsonIgnore]
	public string MostHopefulQueueStatus => QueueStatusesByHope.FirstOrDefault((string status) => pools.Any((PlayerGroupPoolData pool) => pool.status == status));

	[JsonIgnore]
	public bool IsUnreachable
	{
		get
		{
			if (pools.Length != 0)
			{
				return pools.All((PlayerGroupPoolData pool) => pool.status == "NoCommonProbe");
			}
			return false;
		}
	}

	public bool HasBecomeUnreachable(PlayerGroupData oldGroupData)
	{
		bool flag = oldGroupData?.id == id && oldGroupData.IsUnreachable;
		if (IsUnreachable)
		{
			return !flag;
		}
		return false;
	}
}
