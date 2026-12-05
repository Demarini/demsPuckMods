using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000100 RID: 256
public readonly struct PlayerGetMatchHistoryResponded : IEquatable<PlayerGetMatchHistoryResponded>
{
	// Token: 0x06000901 RID: 2305 RVA: 0x0001422C File Offset: 0x0001242C
	public PlayerGetMatchHistoryResponded(PlayerGetMatchHistoryRequest Request, PlayerGetMatchHistoryResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x06000902 RID: 2306 RVA: 0x0001423C File Offset: 0x0001243C
	// (set) Token: 0x06000903 RID: 2307 RVA: 0x00014244 File Offset: 0x00012444
	public PlayerGetMatchHistoryRequest Request { get; set; }

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x06000904 RID: 2308 RVA: 0x0001424D File Offset: 0x0001244D
	// (set) Token: 0x06000905 RID: 2309 RVA: 0x00014255 File Offset: 0x00012455
	public PlayerGetMatchHistoryResponse Response { get; set; }

	// Token: 0x06000906 RID: 2310 RVA: 0x00014260 File Offset: 0x00012460
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGetMatchHistoryResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x000142AC File Offset: 0x000124AC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x000142E1 File Offset: 0x000124E1
	[CompilerGenerated]
	public static bool operator !=(PlayerGetMatchHistoryResponded left, PlayerGetMatchHistoryResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x000142ED File Offset: 0x000124ED
	[CompilerGenerated]
	public static bool operator ==(PlayerGetMatchHistoryResponded left, PlayerGetMatchHistoryResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x000142F7 File Offset: 0x000124F7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerGetMatchHistoryRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerGetMatchHistoryResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x00014320 File Offset: 0x00012520
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGetMatchHistoryResponded && this.Equals((PlayerGetMatchHistoryResponded)obj);
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x00014338 File Offset: 0x00012538
	[CompilerGenerated]
	public bool Equals(PlayerGetMatchHistoryResponded other)
	{
		return EqualityComparer<PlayerGetMatchHistoryRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerGetMatchHistoryResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x0001436A File Offset: 0x0001256A
	[CompilerGenerated]
	public void Deconstruct(out PlayerGetMatchHistoryRequest Request, out PlayerGetMatchHistoryResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
