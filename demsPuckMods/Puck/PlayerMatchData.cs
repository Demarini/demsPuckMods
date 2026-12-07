using System;
using System.Text.Json.Serialization;

public class PlayerMatchData
{
	public string id { get; set; }

	public double createdAt { get; set; }

	[JsonIgnore]
	public int? JoinTimeoutRemainingSeconds
	{
		get
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(BackendTimings.Current.MatchPlayerJoinTimeoutSeconds);
			int num = (int)TimeUtils.GetTimeUntil(createdAt + timeSpan.TotalMilliseconds).TotalSeconds;
			if (num <= 0)
			{
				return null;
			}
			return num;
		}
	}
}
