using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002B6 RID: 694
public readonly struct AppearanceCategoryChanged : IEquatable<AppearanceCategoryChanged>
{
	// Token: 0x06001683 RID: 5763 RVA: 0x00036E29 File Offset: 0x00035029
	public AppearanceCategoryChanged(AppearanceCategory Category, AppearanceSubcategory Subcategory)
	{
		this.Category = Category;
		this.Subcategory = Subcategory;
	}

	// Token: 0x17000399 RID: 921
	// (get) Token: 0x06001684 RID: 5764 RVA: 0x00036E39 File Offset: 0x00035039
	// (set) Token: 0x06001685 RID: 5765 RVA: 0x00036E41 File Offset: 0x00035041
	public AppearanceCategory Category { get; set; }

	// Token: 0x1700039A RID: 922
	// (get) Token: 0x06001686 RID: 5766 RVA: 0x00036E4A File Offset: 0x0003504A
	// (set) Token: 0x06001687 RID: 5767 RVA: 0x00036E52 File Offset: 0x00035052
	public AppearanceSubcategory Subcategory { get; set; }

	// Token: 0x06001688 RID: 5768 RVA: 0x00036E5C File Offset: 0x0003505C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AppearanceCategoryChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x00036EA8 File Offset: 0x000350A8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Category = ");
		builder.Append(this.Category.ToString());
		builder.Append(", Subcategory = ");
		builder.Append(this.Subcategory.ToString());
		return true;
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x00036F04 File Offset: 0x00035104
	[CompilerGenerated]
	public static bool operator !=(AppearanceCategoryChanged left, AppearanceCategoryChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x00036F10 File Offset: 0x00035110
	[CompilerGenerated]
	public static bool operator ==(AppearanceCategoryChanged left, AppearanceCategoryChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x00036F1A File Offset: 0x0003511A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<AppearanceCategory>.Default.GetHashCode(this.<Category>k__BackingField) * -1521134295 + EqualityComparer<AppearanceSubcategory>.Default.GetHashCode(this.<Subcategory>k__BackingField);
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x00036F43 File Offset: 0x00035143
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AppearanceCategoryChanged && this.Equals((AppearanceCategoryChanged)obj);
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x00036F5B File Offset: 0x0003515B
	[CompilerGenerated]
	public bool Equals(AppearanceCategoryChanged other)
	{
		return EqualityComparer<AppearanceCategory>.Default.Equals(this.<Category>k__BackingField, other.<Category>k__BackingField) && EqualityComparer<AppearanceSubcategory>.Default.Equals(this.<Subcategory>k__BackingField, other.<Subcategory>k__BackingField);
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x00036F8D File Offset: 0x0003518D
	[CompilerGenerated]
	public void Deconstruct(out AppearanceCategory Category, out AppearanceSubcategory Subcategory)
	{
		Category = this.Category;
		Subcategory = this.Subcategory;
	}
}
