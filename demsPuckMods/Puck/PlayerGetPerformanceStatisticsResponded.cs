using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000FF RID: 255
public readonly struct PlayerGetPerformanceStatisticsResponded : IEquatable<PlayerGetPerformanceStatisticsResponded>
{
	// Token: 0x060008F4 RID: 2292 RVA: 0x000140DC File Offset: 0x000122DC
	public PlayerGetPerformanceStatisticsResponded(PlayerGetPerformanceStatisticsRequest Request, PlayerGetPerformanceStatisticsResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x060008F5 RID: 2293 RVA: 0x000140EC File Offset: 0x000122EC
	// (set) Token: 0x060008F6 RID: 2294 RVA: 0x000140F4 File Offset: 0x000122F4
	public PlayerGetPerformanceStatisticsRequest Request { get; set; }

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x060008F7 RID: 2295 RVA: 0x000140FD File Offset: 0x000122FD
	// (set) Token: 0x060008F8 RID: 2296 RVA: 0x00014105 File Offset: 0x00012305
	public PlayerGetPerformanceStatisticsResponse Response { get; set; }

	// Token: 0x060008F9 RID: 2297 RVA: 0x00014110 File Offset: 0x00012310
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGetPerformanceStatisticsResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x0001415C File Offset: 0x0001235C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x00014191 File Offset: 0x00012391
	[CompilerGenerated]
	public static bool operator !=(PlayerGetPerformanceStatisticsResponded left, PlayerGetPerformanceStatisticsResponded right)
	{
		return !(left == right);
	}

	// Token: 0x060008FC RID: 2300 RVA: 0x0001419D File Offset: 0x0001239D
	[CompilerGenerated]
	public static bool operator ==(PlayerGetPerformanceStatisticsResponded left, PlayerGetPerformanceStatisticsResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060008FD RID: 2301 RVA: 0x000141A7 File Offset: 0x000123A7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerGetPerformanceStatisticsRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerGetPerformanceStatisticsResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x060008FE RID: 2302 RVA: 0x000141D0 File Offset: 0x000123D0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGetPerformanceStatisticsResponded && this.Equals((PlayerGetPerformanceStatisticsResponded)obj);
	}

	// Token: 0x060008FF RID: 2303 RVA: 0x000141E8 File Offset: 0x000123E8
	[CompilerGenerated]
	public bool Equals(PlayerGetPerformanceStatisticsResponded other)
	{
		return EqualityComparer<PlayerGetPerformanceStatisticsRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerGetPerformanceStatisticsResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000900 RID: 2304 RVA: 0x0001421A File Offset: 0x0001241A
	[CompilerGenerated]
	public void Deconstruct(out PlayerGetPerformanceStatisticsRequest Request, out PlayerGetPerformanceStatisticsResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
