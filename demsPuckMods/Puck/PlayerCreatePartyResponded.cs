using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000EF RID: 239
public readonly struct PlayerCreatePartyResponded : IEquatable<PlayerCreatePartyResponded>
{
	// Token: 0x06000824 RID: 2084 RVA: 0x00012BDC File Offset: 0x00010DDC
	public PlayerCreatePartyResponded(PlayerCreatePartyRequest Request, PlayerCreatePartyResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06000825 RID: 2085 RVA: 0x00012BEC File Offset: 0x00010DEC
	// (set) Token: 0x06000826 RID: 2086 RVA: 0x00012BF4 File Offset: 0x00010DF4
	public PlayerCreatePartyRequest Request { get; set; }

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06000827 RID: 2087 RVA: 0x00012BFD File Offset: 0x00010DFD
	// (set) Token: 0x06000828 RID: 2088 RVA: 0x00012C05 File Offset: 0x00010E05
	public PlayerCreatePartyResponse Response { get; set; }

	// Token: 0x06000829 RID: 2089 RVA: 0x00012C10 File Offset: 0x00010E10
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerCreatePartyResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x00012C5C File Offset: 0x00010E5C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x00012C91 File Offset: 0x00010E91
	[CompilerGenerated]
	public static bool operator !=(PlayerCreatePartyResponded left, PlayerCreatePartyResponded right)
	{
		return !(left == right);
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x00012C9D File Offset: 0x00010E9D
	[CompilerGenerated]
	public static bool operator ==(PlayerCreatePartyResponded left, PlayerCreatePartyResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x00012CA7 File Offset: 0x00010EA7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerCreatePartyRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerCreatePartyResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x00012CD0 File Offset: 0x00010ED0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerCreatePartyResponded && this.Equals((PlayerCreatePartyResponded)obj);
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x00012CE8 File Offset: 0x00010EE8
	[CompilerGenerated]
	public bool Equals(PlayerCreatePartyResponded other)
	{
		return EqualityComparer<PlayerCreatePartyRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerCreatePartyResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x00012D1A File Offset: 0x00010F1A
	[CompilerGenerated]
	public void Deconstruct(out PlayerCreatePartyRequest Request, out PlayerCreatePartyResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
