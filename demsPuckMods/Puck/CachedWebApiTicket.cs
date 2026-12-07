using System;
using System.Text.Json.Serialization;

public readonly record struct CachedWebApiTicket(string SteamId, string Ticket, double IssuedAtTimestamp)
{
	[JsonIgnore]
	public TimeSpan Age => TimeSpan.FromMilliseconds(TimeUtils.GetTimestamp() - IssuedAtTimestamp);
}
