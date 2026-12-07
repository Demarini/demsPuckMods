using System.Text.Json.Serialization;

public abstract class MatchFilterRequest<TResponse> : BackendQuery<TResponse> where TResponse : Response, new()
{
	[JsonIgnore]
	public MatchFilter Filter { get; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string type => Filter.Type;

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string gameMode => Filter.GameMode;

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public bool? isRanked => Filter.IsRanked;

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string status => Filter.Status;

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public DateRangeRecord startedAt => DateRangeRecord.Create(Filter.StartedAt);

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public DateRangeRecord endedAt => DateRangeRecord.Create(Filter.EndedAt);

	protected MatchFilterRequest(string messageName, MatchFilter filter)
		: base(messageName, BackendIdentity.Player)
	{
		Filter = filter;
	}
}
