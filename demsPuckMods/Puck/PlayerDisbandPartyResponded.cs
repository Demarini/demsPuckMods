using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F1 RID: 241
public readonly struct PlayerDisbandPartyResponded : IEquatable<PlayerDisbandPartyResponded>
{
	// Token: 0x0600083E RID: 2110 RVA: 0x00012E7C File Offset: 0x0001107C
	public PlayerDisbandPartyResponded(PlayerDisbandPartyRequest Request, PlayerDisbandPartyResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x0600083F RID: 2111 RVA: 0x00012E8C File Offset: 0x0001108C
	// (set) Token: 0x06000840 RID: 2112 RVA: 0x00012E94 File Offset: 0x00011094
	public PlayerDisbandPartyRequest Request { get; set; }

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06000841 RID: 2113 RVA: 0x00012E9D File Offset: 0x0001109D
	// (set) Token: 0x06000842 RID: 2114 RVA: 0x00012EA5 File Offset: 0x000110A5
	public PlayerDisbandPartyResponse Response { get; set; }

	// Token: 0x06000843 RID: 2115 RVA: 0x00012EB0 File Offset: 0x000110B0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerDisbandPartyResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x00012EFC File Offset: 0x000110FC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x00012F31 File Offset: 0x00011131
	[CompilerGenerated]
	public static bool operator !=(PlayerDisbandPartyResponded left, PlayerDisbandPartyResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x00012F3D File Offset: 0x0001113D
	[CompilerGenerated]
	public static bool operator ==(PlayerDisbandPartyResponded left, PlayerDisbandPartyResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x00012F47 File Offset: 0x00011147
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerDisbandPartyRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerDisbandPartyResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x00012F70 File Offset: 0x00011170
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerDisbandPartyResponded && this.Equals((PlayerDisbandPartyResponded)obj);
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x00012F88 File Offset: 0x00011188
	[CompilerGenerated]
	public bool Equals(PlayerDisbandPartyResponded other)
	{
		return EqualityComparer<PlayerDisbandPartyRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerDisbandPartyResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x00012FBA File Offset: 0x000111BA
	[CompilerGenerated]
	public void Deconstruct(out PlayerDisbandPartyRequest Request, out PlayerDisbandPartyResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
