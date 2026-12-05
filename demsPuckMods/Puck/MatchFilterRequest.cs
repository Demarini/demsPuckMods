using System;
using System.Text.Json.Serialization;

// Token: 0x02000146 RID: 326
public abstract class MatchFilterRequest<TResponse> : BackendQuery<!0> where TResponse : Response, new()
{
	// Token: 0x06000A18 RID: 2584 RVA: 0x000154F4 File Offset: 0x000136F4
	protected MatchFilterRequest(string messageName, MatchFilter filter) : base(messageName, BackendIdentity.Player)
	{
		this.Filter = filter;
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00015505 File Offset: 0x00013705
	[JsonIgnore]
	public MatchFilter Filter { get; }

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06000A1A RID: 2586 RVA: 0x00015510 File Offset: 0x00013710
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string type
	{
		get
		{
			return this.Filter.Type;
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0001552C File Offset: 0x0001372C
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string gameMode
	{
		get
		{
			return this.Filter.GameMode;
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00015548 File Offset: 0x00013748
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public bool? isRanked
	{
		get
		{
			return this.Filter.IsRanked;
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00015564 File Offset: 0x00013764
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string status
	{
		get
		{
			return this.Filter.Status;
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06000A1E RID: 2590 RVA: 0x00015580 File Offset: 0x00013780
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public DateRangeRecord startedAt
	{
		get
		{
			return DateRangeRecord.Create(this.Filter.StartedAt);
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06000A1F RID: 2591 RVA: 0x000155A0 File Offset: 0x000137A0
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public DateRangeRecord endedAt
	{
		get
		{
			return DateRangeRecord.Create(this.Filter.EndedAt);
		}
	}
}
