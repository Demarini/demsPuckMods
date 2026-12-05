using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000FE RID: 254
public readonly struct PlayerGetProbesResponded : IEquatable<PlayerGetProbesResponded>
{
	// Token: 0x060008E7 RID: 2279 RVA: 0x00013F8C File Offset: 0x0001218C
	public PlayerGetProbesResponded(PlayerGetProbesRequest Request, PlayerGetProbesResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00013F9C File Offset: 0x0001219C
	// (set) Token: 0x060008E9 RID: 2281 RVA: 0x00013FA4 File Offset: 0x000121A4
	public PlayerGetProbesRequest Request { get; set; }

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x060008EA RID: 2282 RVA: 0x00013FAD File Offset: 0x000121AD
	// (set) Token: 0x060008EB RID: 2283 RVA: 0x00013FB5 File Offset: 0x000121B5
	public PlayerGetProbesResponse Response { get; set; }

	// Token: 0x060008EC RID: 2284 RVA: 0x00013FC0 File Offset: 0x000121C0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGetProbesResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x0001400C File Offset: 0x0001220C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x00014041 File Offset: 0x00012241
	[CompilerGenerated]
	public static bool operator !=(PlayerGetProbesResponded left, PlayerGetProbesResponded right)
	{
		return !(left == right);
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0001404D File Offset: 0x0001224D
	[CompilerGenerated]
	public static bool operator ==(PlayerGetProbesResponded left, PlayerGetProbesResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x00014057 File Offset: 0x00012257
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerGetProbesRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerGetProbesResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x00014080 File Offset: 0x00012280
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGetProbesResponded && this.Equals((PlayerGetProbesResponded)obj);
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x00014098 File Offset: 0x00012298
	[CompilerGenerated]
	public bool Equals(PlayerGetProbesResponded other)
	{
		return EqualityComparer<PlayerGetProbesRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerGetProbesResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x000140CA File Offset: 0x000122CA
	[CompilerGenerated]
	public void Deconstruct(out PlayerGetProbesRequest Request, out PlayerGetProbesResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
