using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F3 RID: 243
public readonly struct PlayerJoinPartyResponded : IEquatable<PlayerJoinPartyResponded>
{
	// Token: 0x06000858 RID: 2136 RVA: 0x0001311C File Offset: 0x0001131C
	public PlayerJoinPartyResponded(PlayerJoinPartyRequest Request, PlayerJoinPartyResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06000859 RID: 2137 RVA: 0x0001312C File Offset: 0x0001132C
	// (set) Token: 0x0600085A RID: 2138 RVA: 0x00013134 File Offset: 0x00011334
	public PlayerJoinPartyRequest Request { get; set; }

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x0600085B RID: 2139 RVA: 0x0001313D File Offset: 0x0001133D
	// (set) Token: 0x0600085C RID: 2140 RVA: 0x00013145 File Offset: 0x00011345
	public PlayerJoinPartyResponse Response { get; set; }

	// Token: 0x0600085D RID: 2141 RVA: 0x00013150 File Offset: 0x00011350
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerJoinPartyResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x0001319C File Offset: 0x0001139C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x000131D1 File Offset: 0x000113D1
	[CompilerGenerated]
	public static bool operator !=(PlayerJoinPartyResponded left, PlayerJoinPartyResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x000131DD File Offset: 0x000113DD
	[CompilerGenerated]
	public static bool operator ==(PlayerJoinPartyResponded left, PlayerJoinPartyResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x000131E7 File Offset: 0x000113E7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerJoinPartyRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerJoinPartyResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x00013210 File Offset: 0x00011410
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerJoinPartyResponded && this.Equals((PlayerJoinPartyResponded)obj);
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00013228 File Offset: 0x00011428
	[CompilerGenerated]
	public bool Equals(PlayerJoinPartyResponded other)
	{
		return EqualityComparer<PlayerJoinPartyRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerJoinPartyResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x0001325A File Offset: 0x0001145A
	[CompilerGenerated]
	public void Deconstruct(out PlayerJoinPartyRequest Request, out PlayerJoinPartyResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
