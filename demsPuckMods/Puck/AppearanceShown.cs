using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002BA RID: 698
public readonly struct AppearanceShown : IEquatable<AppearanceShown>
{
	// Token: 0x060016B0 RID: 5808 RVA: 0x00037407 File Offset: 0x00035607
	public AppearanceShown(AppearanceCategory Category, AppearanceSubcategory Subcategory)
	{
		this.Category = Category;
		this.Subcategory = Subcategory;
	}

	// Token: 0x170003A2 RID: 930
	// (get) Token: 0x060016B1 RID: 5809 RVA: 0x00037417 File Offset: 0x00035617
	// (set) Token: 0x060016B2 RID: 5810 RVA: 0x0003741F File Offset: 0x0003561F
	public AppearanceCategory Category { get; set; }

	// Token: 0x170003A3 RID: 931
	// (get) Token: 0x060016B3 RID: 5811 RVA: 0x00037428 File Offset: 0x00035628
	// (set) Token: 0x060016B4 RID: 5812 RVA: 0x00037430 File Offset: 0x00035630
	public AppearanceSubcategory Subcategory { get; set; }

	// Token: 0x060016B5 RID: 5813 RVA: 0x0003743C File Offset: 0x0003563C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AppearanceShown");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x00037488 File Offset: 0x00035688
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Category = ");
		builder.Append(this.Category.ToString());
		builder.Append(", Subcategory = ");
		builder.Append(this.Subcategory.ToString());
		return true;
	}

	// Token: 0x060016B7 RID: 5815 RVA: 0x000374E4 File Offset: 0x000356E4
	[CompilerGenerated]
	public static bool operator !=(AppearanceShown left, AppearanceShown right)
	{
		return !(left == right);
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x000374F0 File Offset: 0x000356F0
	[CompilerGenerated]
	public static bool operator ==(AppearanceShown left, AppearanceShown right)
	{
		return left.Equals(right);
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x000374FA File Offset: 0x000356FA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<AppearanceCategory>.Default.GetHashCode(this.<Category>k__BackingField) * -1521134295 + EqualityComparer<AppearanceSubcategory>.Default.GetHashCode(this.<Subcategory>k__BackingField);
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x00037523 File Offset: 0x00035723
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AppearanceShown && this.Equals((AppearanceShown)obj);
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x0003753B File Offset: 0x0003573B
	[CompilerGenerated]
	public bool Equals(AppearanceShown other)
	{
		return EqualityComparer<AppearanceCategory>.Default.Equals(this.<Category>k__BackingField, other.<Category>k__BackingField) && EqualityComparer<AppearanceSubcategory>.Default.Equals(this.<Subcategory>k__BackingField, other.<Subcategory>k__BackingField);
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x0003756D File Offset: 0x0003576D
	[CompilerGenerated]
	public void Deconstruct(out AppearanceCategory Category, out AppearanceSubcategory Subcategory)
	{
		Category = this.Category;
		Subcategory = this.Subcategory;
	}
}
