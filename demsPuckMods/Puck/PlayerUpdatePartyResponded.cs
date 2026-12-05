using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000F2 RID: 242
public readonly struct PlayerUpdatePartyResponded : IEquatable<PlayerUpdatePartyResponded>
{
	// Token: 0x0600084B RID: 2123 RVA: 0x00012FCC File Offset: 0x000111CC
	public PlayerUpdatePartyResponded(PlayerUpdatePartyRequest Request, PlayerUpdatePartyResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x0600084C RID: 2124 RVA: 0x00012FDC File Offset: 0x000111DC
	// (set) Token: 0x0600084D RID: 2125 RVA: 0x00012FE4 File Offset: 0x000111E4
	public PlayerUpdatePartyRequest Request { get; set; }

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x0600084E RID: 2126 RVA: 0x00012FED File Offset: 0x000111ED
	// (set) Token: 0x0600084F RID: 2127 RVA: 0x00012FF5 File Offset: 0x000111F5
	public PlayerUpdatePartyResponse Response { get; set; }

	// Token: 0x06000850 RID: 2128 RVA: 0x00013000 File Offset: 0x00011200
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerUpdatePartyResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x0001304C File Offset: 0x0001124C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x00013081 File Offset: 0x00011281
	[CompilerGenerated]
	public static bool operator !=(PlayerUpdatePartyResponded left, PlayerUpdatePartyResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x0001308D File Offset: 0x0001128D
	[CompilerGenerated]
	public static bool operator ==(PlayerUpdatePartyResponded left, PlayerUpdatePartyResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x00013097 File Offset: 0x00011297
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerUpdatePartyRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerUpdatePartyResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x000130C0 File Offset: 0x000112C0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerUpdatePartyResponded && this.Equals((PlayerUpdatePartyResponded)obj);
	}

	// Token: 0x06000856 RID: 2134 RVA: 0x000130D8 File Offset: 0x000112D8
	[CompilerGenerated]
	public bool Equals(PlayerUpdatePartyResponded other)
	{
		return EqualityComparer<PlayerUpdatePartyRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerUpdatePartyResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x0001310A File Offset: 0x0001130A
	[CompilerGenerated]
	public void Deconstruct(out PlayerUpdatePartyRequest Request, out PlayerUpdatePartyResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
