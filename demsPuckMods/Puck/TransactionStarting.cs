using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004E4 RID: 1252
public readonly struct TransactionStarting : IEquatable<TransactionStarting>
{
	// Token: 0x06002D92 RID: 11666 RVA: 0x00075CEE File Offset: 0x00073EEE
	public TransactionStarting(int ItemId)
	{
		this.ItemId = ItemId;
	}

	// Token: 0x170006F1 RID: 1777
	// (get) Token: 0x06002D93 RID: 11667 RVA: 0x00075CF7 File Offset: 0x00073EF7
	// (set) Token: 0x06002D94 RID: 11668 RVA: 0x00075CEE File Offset: 0x00073EEE
	public int ItemId { get; set; }

	// Token: 0x06002D95 RID: 11669 RVA: 0x00075D00 File Offset: 0x00073F00
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TransactionStarting");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D96 RID: 11670 RVA: 0x00075D4C File Offset: 0x00073F4C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ItemId = ");
		builder.Append(this.ItemId.ToString());
		return true;
	}

	// Token: 0x06002D97 RID: 11671 RVA: 0x00075D81 File Offset: 0x00073F81
	[CompilerGenerated]
	public static bool operator !=(TransactionStarting left, TransactionStarting right)
	{
		return !(left == right);
	}

	// Token: 0x06002D98 RID: 11672 RVA: 0x00075D8D File Offset: 0x00073F8D
	[CompilerGenerated]
	public static bool operator ==(TransactionStarting left, TransactionStarting right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D99 RID: 11673 RVA: 0x00075D97 File Offset: 0x00073F97
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<ItemId>k__BackingField);
	}

	// Token: 0x06002D9A RID: 11674 RVA: 0x00075DA9 File Offset: 0x00073FA9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TransactionStarting && this.Equals((TransactionStarting)obj);
	}

	// Token: 0x06002D9B RID: 11675 RVA: 0x00075DC1 File Offset: 0x00073FC1
	[CompilerGenerated]
	public bool Equals(TransactionStarting other)
	{
		return EqualityComparer<int>.Default.Equals(this.<ItemId>k__BackingField, other.<ItemId>k__BackingField);
	}

	// Token: 0x06002D9C RID: 11676 RVA: 0x00075DD9 File Offset: 0x00073FD9
	[CompilerGenerated]
	public void Deconstruct(out int ItemId)
	{
		ItemId = this.ItemId;
	}
}
