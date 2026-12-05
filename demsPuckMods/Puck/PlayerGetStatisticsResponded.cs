using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000FD RID: 253
public readonly struct PlayerGetStatisticsResponded : IEquatable<PlayerGetStatisticsResponded>
{
	// Token: 0x060008DA RID: 2266 RVA: 0x00013E3C File Offset: 0x0001203C
	public PlayerGetStatisticsResponded(PlayerGetStatisticsRequest Request, PlayerGetStatisticsResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x060008DB RID: 2267 RVA: 0x00013E4C File Offset: 0x0001204C
	// (set) Token: 0x060008DC RID: 2268 RVA: 0x00013E54 File Offset: 0x00012054
	public PlayerGetStatisticsRequest Request { get; set; }

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x060008DD RID: 2269 RVA: 0x00013E5D File Offset: 0x0001205D
	// (set) Token: 0x060008DE RID: 2270 RVA: 0x00013E65 File Offset: 0x00012065
	public PlayerGetStatisticsResponse Response { get; set; }

	// Token: 0x060008DF RID: 2271 RVA: 0x00013E70 File Offset: 0x00012070
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGetStatisticsResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x00013EBC File Offset: 0x000120BC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x00013EF1 File Offset: 0x000120F1
	[CompilerGenerated]
	public static bool operator !=(PlayerGetStatisticsResponded left, PlayerGetStatisticsResponded right)
	{
		return !(left == right);
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x00013EFD File Offset: 0x000120FD
	[CompilerGenerated]
	public static bool operator ==(PlayerGetStatisticsResponded left, PlayerGetStatisticsResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x00013F07 File Offset: 0x00012107
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerGetStatisticsRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerGetStatisticsResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x00013F30 File Offset: 0x00012130
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGetStatisticsResponded && this.Equals((PlayerGetStatisticsResponded)obj);
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x00013F48 File Offset: 0x00012148
	[CompilerGenerated]
	public bool Equals(PlayerGetStatisticsResponded other)
	{
		return EqualityComparer<PlayerGetStatisticsRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerGetStatisticsResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x00013F7A File Offset: 0x0001217A
	[CompilerGenerated]
	public void Deconstruct(out PlayerGetStatisticsRequest Request, out PlayerGetStatisticsResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
