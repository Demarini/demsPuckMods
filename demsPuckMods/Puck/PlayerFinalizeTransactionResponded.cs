using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000FB RID: 251
public readonly struct PlayerFinalizeTransactionResponded : IEquatable<PlayerFinalizeTransactionResponded>
{
	// Token: 0x060008C0 RID: 2240 RVA: 0x00013B9C File Offset: 0x00011D9C
	public PlayerFinalizeTransactionResponded(PlayerFinalizeTransactionRequest Request, PlayerFinalizeTransactionResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00013BAC File Offset: 0x00011DAC
	// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00013BB4 File Offset: 0x00011DB4
	public PlayerFinalizeTransactionRequest Request { get; set; }

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00013BBD File Offset: 0x00011DBD
	// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00013BC5 File Offset: 0x00011DC5
	public PlayerFinalizeTransactionResponse Response { get; set; }

	// Token: 0x060008C5 RID: 2245 RVA: 0x00013BD0 File Offset: 0x00011DD0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerFinalizeTransactionResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x00013C1C File Offset: 0x00011E1C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x00013C51 File Offset: 0x00011E51
	[CompilerGenerated]
	public static bool operator !=(PlayerFinalizeTransactionResponded left, PlayerFinalizeTransactionResponded right)
	{
		return !(left == right);
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x00013C5D File Offset: 0x00011E5D
	[CompilerGenerated]
	public static bool operator ==(PlayerFinalizeTransactionResponded left, PlayerFinalizeTransactionResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x00013C67 File Offset: 0x00011E67
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerFinalizeTransactionRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerFinalizeTransactionResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x00013C90 File Offset: 0x00011E90
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerFinalizeTransactionResponded && this.Equals((PlayerFinalizeTransactionResponded)obj);
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x00013CA8 File Offset: 0x00011EA8
	[CompilerGenerated]
	public bool Equals(PlayerFinalizeTransactionResponded other)
	{
		return EqualityComparer<PlayerFinalizeTransactionRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerFinalizeTransactionResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00013CDA File Offset: 0x00011EDA
	[CompilerGenerated]
	public void Deconstruct(out PlayerFinalizeTransactionRequest Request, out PlayerFinalizeTransactionResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
