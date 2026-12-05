using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002B7 RID: 695
public readonly struct ItemSelectRequested : IEquatable<ItemSelectRequested>
{
	// Token: 0x06001690 RID: 5776 RVA: 0x00036F9F File Offset: 0x0003519F
	public ItemSelectRequested(Item Item, AppearanceCategory Category, AppearanceSubcategory Subcategory, PlayerTeam Team, PlayerRole Role)
	{
		this.Item = Item;
		this.Category = Category;
		this.Subcategory = Subcategory;
		this.Team = Team;
		this.Role = Role;
	}

	// Token: 0x1700039B RID: 923
	// (get) Token: 0x06001691 RID: 5777 RVA: 0x00036FC6 File Offset: 0x000351C6
	// (set) Token: 0x06001692 RID: 5778 RVA: 0x00036FCE File Offset: 0x000351CE
	public Item Item { get; set; }

	// Token: 0x1700039C RID: 924
	// (get) Token: 0x06001693 RID: 5779 RVA: 0x00036FD7 File Offset: 0x000351D7
	// (set) Token: 0x06001694 RID: 5780 RVA: 0x00036FDF File Offset: 0x000351DF
	public AppearanceCategory Category { get; set; }

	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06001695 RID: 5781 RVA: 0x00036FE8 File Offset: 0x000351E8
	// (set) Token: 0x06001696 RID: 5782 RVA: 0x00036FF0 File Offset: 0x000351F0
	public AppearanceSubcategory Subcategory { get; set; }

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x06001697 RID: 5783 RVA: 0x00036FF9 File Offset: 0x000351F9
	// (set) Token: 0x06001698 RID: 5784 RVA: 0x00037001 File Offset: 0x00035201
	public PlayerTeam Team { get; set; }

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x06001699 RID: 5785 RVA: 0x0003700A File Offset: 0x0003520A
	// (set) Token: 0x0600169A RID: 5786 RVA: 0x00037012 File Offset: 0x00035212
	public PlayerRole Role { get; set; }

	// Token: 0x0600169B RID: 5787 RVA: 0x0003701C File Offset: 0x0003521C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ItemSelectRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x00037068 File Offset: 0x00035268
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Item = ");
		builder.Append(this.Item);
		builder.Append(", Category = ");
		builder.Append(this.Category.ToString());
		builder.Append(", Subcategory = ");
		builder.Append(this.Subcategory.ToString());
		builder.Append(", Team = ");
		builder.Append(this.Team.ToString());
		builder.Append(", Role = ");
		builder.Append(this.Role.ToString());
		return true;
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x0003712B File Offset: 0x0003532B
	[CompilerGenerated]
	public static bool operator !=(ItemSelectRequested left, ItemSelectRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x00037137 File Offset: 0x00035337
	[CompilerGenerated]
	public static bool operator ==(ItemSelectRequested left, ItemSelectRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x00037144 File Offset: 0x00035344
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Item>.Default.GetHashCode(this.<Item>k__BackingField) * -1521134295 + EqualityComparer<AppearanceCategory>.Default.GetHashCode(this.<Category>k__BackingField)) * -1521134295 + EqualityComparer<AppearanceSubcategory>.Default.GetHashCode(this.<Subcategory>k__BackingField)) * -1521134295 + EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField)) * -1521134295 + EqualityComparer<PlayerRole>.Default.GetHashCode(this.<Role>k__BackingField);
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x000371BD File Offset: 0x000353BD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ItemSelectRequested && this.Equals((ItemSelectRequested)obj);
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x000371D8 File Offset: 0x000353D8
	[CompilerGenerated]
	public bool Equals(ItemSelectRequested other)
	{
		return EqualityComparer<Item>.Default.Equals(this.<Item>k__BackingField, other.<Item>k__BackingField) && EqualityComparer<AppearanceCategory>.Default.Equals(this.<Category>k__BackingField, other.<Category>k__BackingField) && EqualityComparer<AppearanceSubcategory>.Default.Equals(this.<Subcategory>k__BackingField, other.<Subcategory>k__BackingField) && EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<PlayerRole>.Default.Equals(this.<Role>k__BackingField, other.<Role>k__BackingField);
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x0003725D File Offset: 0x0003545D
	[CompilerGenerated]
	public void Deconstruct(out Item Item, out AppearanceCategory Category, out AppearanceSubcategory Subcategory, out PlayerTeam Team, out PlayerRole Role)
	{
		Item = this.Item;
		Category = this.Category;
		Subcategory = this.Subcategory;
		Team = this.Team;
		Role = this.Role;
	}
}
