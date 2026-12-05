using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004E2 RID: 1250
public readonly struct TransactionFinalizeUnconfirmed : IEquatable<TransactionFinalizeUnconfirmed>
{
	// Token: 0x06002D7C RID: 11644 RVA: 0x00075B36 File Offset: 0x00073D36
	public TransactionFinalizeUnconfirmed(string Reason)
	{
		this.Reason = Reason;
	}

	// Token: 0x170006EF RID: 1775
	// (get) Token: 0x06002D7D RID: 11645 RVA: 0x00075B3F File Offset: 0x00073D3F
	// (set) Token: 0x06002D7E RID: 11646 RVA: 0x00075B36 File Offset: 0x00073D36
	public string Reason { get; set; }

	// Token: 0x06002D7F RID: 11647 RVA: 0x00075B48 File Offset: 0x00073D48
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TransactionFinalizeUnconfirmed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D80 RID: 11648 RVA: 0x00075B94 File Offset: 0x00073D94
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Reason = ");
		builder.Append(this.Reason);
		return true;
	}

	// Token: 0x06002D81 RID: 11649 RVA: 0x00075BB0 File Offset: 0x00073DB0
	[CompilerGenerated]
	public static bool operator !=(TransactionFinalizeUnconfirmed left, TransactionFinalizeUnconfirmed right)
	{
		return !(left == right);
	}

	// Token: 0x06002D82 RID: 11650 RVA: 0x00075BBC File Offset: 0x00073DBC
	[CompilerGenerated]
	public static bool operator ==(TransactionFinalizeUnconfirmed left, TransactionFinalizeUnconfirmed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D83 RID: 11651 RVA: 0x00075BC6 File Offset: 0x00073DC6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Reason>k__BackingField);
	}

	// Token: 0x06002D84 RID: 11652 RVA: 0x00075BD8 File Offset: 0x00073DD8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TransactionFinalizeUnconfirmed && this.Equals((TransactionFinalizeUnconfirmed)obj);
	}

	// Token: 0x06002D85 RID: 11653 RVA: 0x00075BF0 File Offset: 0x00073DF0
	[CompilerGenerated]
	public bool Equals(TransactionFinalizeUnconfirmed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Reason>k__BackingField, other.<Reason>k__BackingField);
	}

	// Token: 0x06002D86 RID: 11654 RVA: 0x00075C08 File Offset: 0x00073E08
	[CompilerGenerated]
	public void Deconstruct(out string Reason)
	{
		Reason = this.Reason;
	}
}
