using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C7 RID: 1223
public readonly struct MicroTxnAuthorizationResponse : IEquatable<MicroTxnAuthorizationResponse>
{
	// Token: 0x06002CA9 RID: 11433 RVA: 0x0007469B File Offset: 0x0007289B
	public MicroTxnAuthorizationResponse(ulong OrderId, bool Authorized)
	{
		this.OrderId = OrderId;
		this.Authorized = Authorized;
	}

	// Token: 0x170006D2 RID: 1746
	// (get) Token: 0x06002CAA RID: 11434 RVA: 0x000746AB File Offset: 0x000728AB
	// (set) Token: 0x06002CAB RID: 11435 RVA: 0x000746B3 File Offset: 0x000728B3
	public ulong OrderId { get; set; }

	// Token: 0x170006D3 RID: 1747
	// (get) Token: 0x06002CAC RID: 11436 RVA: 0x000746BC File Offset: 0x000728BC
	// (set) Token: 0x06002CAD RID: 11437 RVA: 0x000746C4 File Offset: 0x000728C4
	public bool Authorized { get; set; }

	// Token: 0x06002CAE RID: 11438 RVA: 0x000746D0 File Offset: 0x000728D0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MicroTxnAuthorizationResponse");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002CAF RID: 11439 RVA: 0x0007471C File Offset: 0x0007291C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OrderId = ");
		builder.Append(this.OrderId.ToString());
		builder.Append(", Authorized = ");
		builder.Append(this.Authorized.ToString());
		return true;
	}

	// Token: 0x06002CB0 RID: 11440 RVA: 0x00074778 File Offset: 0x00072978
	[CompilerGenerated]
	public static bool operator !=(MicroTxnAuthorizationResponse left, MicroTxnAuthorizationResponse right)
	{
		return !(left == right);
	}

	// Token: 0x06002CB1 RID: 11441 RVA: 0x00074784 File Offset: 0x00072984
	[CompilerGenerated]
	public static bool operator ==(MicroTxnAuthorizationResponse left, MicroTxnAuthorizationResponse right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002CB2 RID: 11442 RVA: 0x0007478E File Offset: 0x0007298E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<OrderId>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<Authorized>k__BackingField);
	}

	// Token: 0x06002CB3 RID: 11443 RVA: 0x000747B7 File Offset: 0x000729B7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MicroTxnAuthorizationResponse && this.Equals((MicroTxnAuthorizationResponse)obj);
	}

	// Token: 0x06002CB4 RID: 11444 RVA: 0x000747CF File Offset: 0x000729CF
	[CompilerGenerated]
	public bool Equals(MicroTxnAuthorizationResponse other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<OrderId>k__BackingField, other.<OrderId>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<Authorized>k__BackingField, other.<Authorized>k__BackingField);
	}

	// Token: 0x06002CB5 RID: 11445 RVA: 0x00074801 File Offset: 0x00072A01
	[CompilerGenerated]
	public void Deconstruct(out ulong OrderId, out bool Authorized)
	{
		OrderId = this.OrderId;
		Authorized = this.Authorized;
	}
}
