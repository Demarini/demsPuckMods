using System;
using System.Text.Json.Serialization;

// Token: 0x0200022A RID: 554
public class PlayerMatchData : MatchData
{
	// Token: 0x17000155 RID: 341
	// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x00047C6C File Offset: 0x00045E6C
	[JsonIgnore]
	public int? JoinTimeoutRemainingSeconds
	{
		get
		{
			if (base.startedAt == null)
			{
				return null;
			}
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = DateTimeOffset.FromUnixTimeMilliseconds((long)base.startedAt.Value).DateTime;
			int num = (int)(60.0 - utcNow.Subtract(dateTime).TotalSeconds);
			if (num <= 0)
			{
				return null;
			}
			return new int?(num);
		}
	}
}
