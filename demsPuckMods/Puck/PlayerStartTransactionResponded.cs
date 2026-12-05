using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000FA RID: 250
public readonly struct PlayerStartTransactionResponded : IEquatable<PlayerStartTransactionResponded>
{
	// Token: 0x060008B3 RID: 2227 RVA: 0x00013A4C File Offset: 0x00011C4C
	public PlayerStartTransactionResponded(PlayerStartTransactionRequest Request, PlayerStartTransactionResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00013A5C File Offset: 0x00011C5C
	// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00013A64 File Offset: 0x00011C64
	public PlayerStartTransactionRequest Request { get; set; }

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00013A6D File Offset: 0x00011C6D
	// (set) Token: 0x060008B7 RID: 2231 RVA: 0x00013A75 File Offset: 0x00011C75
	public PlayerStartTransactionResponse Response { get; set; }

	// Token: 0x060008B8 RID: 2232 RVA: 0x00013A80 File Offset: 0x00011C80
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerStartTransactionResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x00013ACC File Offset: 0x00011CCC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x00013B01 File Offset: 0x00011D01
	[CompilerGenerated]
	public static bool operator !=(PlayerStartTransactionResponded left, PlayerStartTransactionResponded right)
	{
		return !(left == right);
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x00013B0D File Offset: 0x00011D0D
	[CompilerGenerated]
	public static bool operator ==(PlayerStartTransactionResponded left, PlayerStartTransactionResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x00013B17 File Offset: 0x00011D17
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerStartTransactionRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerStartTransactionResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x00013B40 File Offset: 0x00011D40
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerStartTransactionResponded && this.Equals((PlayerStartTransactionResponded)obj);
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x00013B58 File Offset: 0x00011D58
	[CompilerGenerated]
	public bool Equals(PlayerStartTransactionResponded other)
	{
		return EqualityComparer<PlayerStartTransactionRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerStartTransactionResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x00013B8A File Offset: 0x00011D8A
	[CompilerGenerated]
	public void Deconstruct(out PlayerStartTransactionRequest Request, out PlayerStartTransactionResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
