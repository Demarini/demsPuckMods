using System.Text.Json.Serialization;

public class DateRangeRecord
{
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public double? from { get; set; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public double? to { get; set; }

	public static DateRangeRecord Create(DateRange? range)
	{
		if (range.HasValue)
		{
			DateRange valueOrDefault = range.GetValueOrDefault();
			return new DateRangeRecord
			{
				from = valueOrDefault.From,
				to = valueOrDefault.To
			};
		}
		return null;
	}
}
