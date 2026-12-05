using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F9 RID: 249
public readonly struct PlayerSetIdentityResponded : IEquatable<PlayerSetIdentityResponded>
{
	// Token: 0x060008A6 RID: 2214 RVA: 0x000138FC File Offset: 0x00011AFC
	public PlayerSetIdentityResponded(PlayerSetIdentityRequest Request, PlayerSetIdentityResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x060008A7 RID: 2215 RVA: 0x0001390C File Offset: 0x00011B0C
	// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00013914 File Offset: 0x00011B14
	public PlayerSetIdentityRequest Request { get; set; }

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x060008A9 RID: 2217 RVA: 0x0001391D File Offset: 0x00011B1D
	// (set) Token: 0x060008AA RID: 2218 RVA: 0x00013925 File Offset: 0x00011B25
	public PlayerSetIdentityResponse Response { get; set; }

	// Token: 0x060008AB RID: 2219 RVA: 0x00013930 File Offset: 0x00011B30
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSetIdentityResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x0001397C File Offset: 0x00011B7C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x000139B1 File Offset: 0x00011BB1
	[CompilerGenerated]
	public static bool operator !=(PlayerSetIdentityResponded left, PlayerSetIdentityResponded right)
	{
		return !(left == right);
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x000139BD File Offset: 0x00011BBD
	[CompilerGenerated]
	public static bool operator ==(PlayerSetIdentityResponded left, PlayerSetIdentityResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x000139C7 File Offset: 0x00011BC7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerSetIdentityRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerSetIdentityResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x000139F0 File Offset: 0x00011BF0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerSetIdentityResponded && this.Equals((PlayerSetIdentityResponded)obj);
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x00013A08 File Offset: 0x00011C08
	[CompilerGenerated]
	public bool Equals(PlayerSetIdentityResponded other)
	{
		return EqualityComparer<PlayerSetIdentityRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerSetIdentityResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x00013A3A File Offset: 0x00011C3A
	[CompilerGenerated]
	public void Deconstruct(out PlayerSetIdentityRequest Request, out PlayerSetIdentityResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
