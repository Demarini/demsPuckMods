using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004E1 RID: 1249
public readonly struct TransactionFinalizeFailed : IEquatable<TransactionFinalizeFailed>
{
	// Token: 0x06002D71 RID: 11633 RVA: 0x00075A5A File Offset: 0x00073C5A
	public TransactionFinalizeFailed(string Error)
	{
		this.Error = Error;
	}

	// Token: 0x170006EE RID: 1774
	// (get) Token: 0x06002D72 RID: 11634 RVA: 0x00075A63 File Offset: 0x00073C63
	// (set) Token: 0x06002D73 RID: 11635 RVA: 0x00075A5A File Offset: 0x00073C5A
	public string Error { get; set; }

	// Token: 0x06002D74 RID: 11636 RVA: 0x00075A6C File Offset: 0x00073C6C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TransactionFinalizeFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D75 RID: 11637 RVA: 0x00075AB8 File Offset: 0x00073CB8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x06002D76 RID: 11638 RVA: 0x00075AD4 File Offset: 0x00073CD4
	[CompilerGenerated]
	public static bool operator !=(TransactionFinalizeFailed left, TransactionFinalizeFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06002D77 RID: 11639 RVA: 0x00075AE0 File Offset: 0x00073CE0
	[CompilerGenerated]
	public static bool operator ==(TransactionFinalizeFailed left, TransactionFinalizeFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D78 RID: 11640 RVA: 0x00075AEA File Offset: 0x00073CEA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x06002D79 RID: 11641 RVA: 0x00075AFC File Offset: 0x00073CFC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TransactionFinalizeFailed && this.Equals((TransactionFinalizeFailed)obj);
	}

	// Token: 0x06002D7A RID: 11642 RVA: 0x00075B14 File Offset: 0x00073D14
	[CompilerGenerated]
	public bool Equals(TransactionFinalizeFailed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x06002D7B RID: 11643 RVA: 0x00075B2C File Offset: 0x00073D2C
	[CompilerGenerated]
	public void Deconstruct(out string Error)
	{
		Error = this.Error;
	}
}
