using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000CE RID: 206
public readonly struct ItemPurchaseRequested : IEquatable<ItemPurchaseRequested>
{
	// Token: 0x060006E2 RID: 1762 RVA: 0x0000FF0B File Offset: 0x0000E10B
	public ItemPurchaseRequested(Item Item)
	{
		this.Item = Item;
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0000FF14 File Offset: 0x0000E114
	// (set) Token: 0x060006E4 RID: 1764 RVA: 0x0000FF0B File Offset: 0x0000E10B
	public Item Item { get; set; }

	// Token: 0x060006E5 RID: 1765 RVA: 0x0000FF1C File Offset: 0x0000E11C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ItemPurchaseRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x0000FF68 File Offset: 0x0000E168
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Item = ");
		builder.Append(this.Item);
		return true;
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x0000FF84 File Offset: 0x0000E184
	[CompilerGenerated]
	public static bool operator !=(ItemPurchaseRequested left, ItemPurchaseRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0000FF90 File Offset: 0x0000E190
	[CompilerGenerated]
	public static bool operator ==(ItemPurchaseRequested left, ItemPurchaseRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x0000FF9A File Offset: 0x0000E19A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Item>.Default.GetHashCode(this.<Item>k__BackingField);
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x0000FFAC File Offset: 0x0000E1AC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ItemPurchaseRequested && this.Equals((ItemPurchaseRequested)obj);
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0000FFC4 File Offset: 0x0000E1C4
	[CompilerGenerated]
	public bool Equals(ItemPurchaseRequested other)
	{
		return EqualityComparer<Item>.Default.Equals(this.<Item>k__BackingField, other.<Item>k__BackingField);
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x0000FFDC File Offset: 0x0000E1DC
	[CompilerGenerated]
	public void Deconstruct(out Item Item)
	{
		Item = this.Item;
	}
}
