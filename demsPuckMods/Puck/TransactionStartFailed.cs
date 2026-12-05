using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004E3 RID: 1251
public readonly struct TransactionStartFailed : IEquatable<TransactionStartFailed>
{
	// Token: 0x06002D87 RID: 11655 RVA: 0x00075C12 File Offset: 0x00073E12
	public TransactionStartFailed(string Error)
	{
		this.Error = Error;
	}

	// Token: 0x170006F0 RID: 1776
	// (get) Token: 0x06002D88 RID: 11656 RVA: 0x00075C1B File Offset: 0x00073E1B
	// (set) Token: 0x06002D89 RID: 11657 RVA: 0x00075C12 File Offset: 0x00073E12
	public string Error { get; set; }

	// Token: 0x06002D8A RID: 11658 RVA: 0x00075C24 File Offset: 0x00073E24
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TransactionStartFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D8B RID: 11659 RVA: 0x00075C70 File Offset: 0x00073E70
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x06002D8C RID: 11660 RVA: 0x00075C8C File Offset: 0x00073E8C
	[CompilerGenerated]
	public static bool operator !=(TransactionStartFailed left, TransactionStartFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06002D8D RID: 11661 RVA: 0x00075C98 File Offset: 0x00073E98
	[CompilerGenerated]
	public static bool operator ==(TransactionStartFailed left, TransactionStartFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D8E RID: 11662 RVA: 0x00075CA2 File Offset: 0x00073EA2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x06002D8F RID: 11663 RVA: 0x00075CB4 File Offset: 0x00073EB4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TransactionStartFailed && this.Equals((TransactionStartFailed)obj);
	}

	// Token: 0x06002D90 RID: 11664 RVA: 0x00075CCC File Offset: 0x00073ECC
	[CompilerGenerated]
	public bool Equals(TransactionStartFailed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x06002D91 RID: 11665 RVA: 0x00075CE4 File Offset: 0x00073EE4
	[CompilerGenerated]
	public void Deconstruct(out string Error)
	{
		Error = this.Error;
	}
}
