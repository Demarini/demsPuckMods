using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000FC RID: 252
public readonly struct PlayerDeployServerResponded : IEquatable<PlayerDeployServerResponded>
{
	// Token: 0x060008CD RID: 2253 RVA: 0x00013CEC File Offset: 0x00011EEC
	public PlayerDeployServerResponded(PlayerDeployServerRequest Request, PlayerDeployServerResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x060008CE RID: 2254 RVA: 0x00013CFC File Offset: 0x00011EFC
	// (set) Token: 0x060008CF RID: 2255 RVA: 0x00013D04 File Offset: 0x00011F04
	public PlayerDeployServerRequest Request { get; set; }

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00013D0D File Offset: 0x00011F0D
	// (set) Token: 0x060008D1 RID: 2257 RVA: 0x00013D15 File Offset: 0x00011F15
	public PlayerDeployServerResponse Response { get; set; }

	// Token: 0x060008D2 RID: 2258 RVA: 0x00013D20 File Offset: 0x00011F20
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerDeployServerResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x00013D6C File Offset: 0x00011F6C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x00013DA1 File Offset: 0x00011FA1
	[CompilerGenerated]
	public static bool operator !=(PlayerDeployServerResponded left, PlayerDeployServerResponded right)
	{
		return !(left == right);
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x00013DAD File Offset: 0x00011FAD
	[CompilerGenerated]
	public static bool operator ==(PlayerDeployServerResponded left, PlayerDeployServerResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x00013DB7 File Offset: 0x00011FB7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerDeployServerRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerDeployServerResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x00013DE0 File Offset: 0x00011FE0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerDeployServerResponded && this.Equals((PlayerDeployServerResponded)obj);
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x00013DF8 File Offset: 0x00011FF8
	[CompilerGenerated]
	public bool Equals(PlayerDeployServerResponded other)
	{
		return EqualityComparer<PlayerDeployServerRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerDeployServerResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x00013E2A File Offset: 0x0001202A
	[CompilerGenerated]
	public void Deconstruct(out PlayerDeployServerRequest Request, out PlayerDeployServerResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
