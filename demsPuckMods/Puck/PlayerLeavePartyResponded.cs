using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F0 RID: 240
public readonly struct PlayerLeavePartyResponded : IEquatable<PlayerLeavePartyResponded>
{
	// Token: 0x06000831 RID: 2097 RVA: 0x00012D2C File Offset: 0x00010F2C
	public PlayerLeavePartyResponded(PlayerLeavePartyRequest Request, PlayerLeavePartyResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06000832 RID: 2098 RVA: 0x00012D3C File Offset: 0x00010F3C
	// (set) Token: 0x06000833 RID: 2099 RVA: 0x00012D44 File Offset: 0x00010F44
	public PlayerLeavePartyRequest Request { get; set; }

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x06000834 RID: 2100 RVA: 0x00012D4D File Offset: 0x00010F4D
	// (set) Token: 0x06000835 RID: 2101 RVA: 0x00012D55 File Offset: 0x00010F55
	public PlayerLeavePartyResponse Response { get; set; }

	// Token: 0x06000836 RID: 2102 RVA: 0x00012D60 File Offset: 0x00010F60
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerLeavePartyResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000837 RID: 2103 RVA: 0x00012DAC File Offset: 0x00010FAC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x00012DE1 File Offset: 0x00010FE1
	[CompilerGenerated]
	public static bool operator !=(PlayerLeavePartyResponded left, PlayerLeavePartyResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00012DED File Offset: 0x00010FED
	[CompilerGenerated]
	public static bool operator ==(PlayerLeavePartyResponded left, PlayerLeavePartyResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00012DF7 File Offset: 0x00010FF7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerLeavePartyRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerLeavePartyResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x00012E20 File Offset: 0x00011020
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerLeavePartyResponded && this.Equals((PlayerLeavePartyResponded)obj);
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x00012E38 File Offset: 0x00011038
	[CompilerGenerated]
	public bool Equals(PlayerLeavePartyResponded other)
	{
		return EqualityComparer<PlayerLeavePartyRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerLeavePartyResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x00012E6A File Offset: 0x0001106A
	[CompilerGenerated]
	public void Deconstruct(out PlayerLeavePartyRequest Request, out PlayerLeavePartyResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
