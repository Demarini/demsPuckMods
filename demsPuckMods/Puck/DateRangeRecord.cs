using System;
using System.Text.Json.Serialization;

// Token: 0x02000090 RID: 144
public class DateRangeRecord
{
	// Token: 0x17000106 RID: 262
	// (get) Token: 0x0600048F RID: 1167 RVA: 0x0000C593 File Offset: 0x0000A793
	// (set) Token: 0x06000490 RID: 1168 RVA: 0x0000C59B File Offset: 0x0000A79B
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public double? from { get; set; }

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x06000491 RID: 1169 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
	// (set) Token: 0x06000492 RID: 1170 RVA: 0x0000C5AC File Offset: 0x0000A7AC
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public double? to { get; set; }

	// Token: 0x06000493 RID: 1171 RVA: 0x0000C5B8 File Offset: 0x0000A7B8
	public static DateRangeRecord Create(DateRange? range)
	{
		if (range != null)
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
