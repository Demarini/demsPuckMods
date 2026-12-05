using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000025 RID: 37
public readonly struct UINavigation : IEquatable<UINavigation>
{
	// Token: 0x17000036 RID: 54
	// (get) Token: 0x0600013E RID: 318 RVA: 0x00004E01 File Offset: 0x00003001
	// (set) Token: 0x0600013F RID: 319 RVA: 0x00004E09 File Offset: 0x00003009
	public UIScreen Screen { get; set; }

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x06000140 RID: 320 RVA: 0x00004E12 File Offset: 0x00003012
	// (set) Token: 0x06000141 RID: 321 RVA: 0x00004E1A File Offset: 0x0000301A
	public bool IsFriendsOpen { get; set; }

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x06000142 RID: 322 RVA: 0x00004E23 File Offset: 0x00003023
	// (set) Token: 0x06000143 RID: 323 RVA: 0x00004E2B File Offset: 0x0000302B
	public bool IsScoreboardOpen { get; set; }

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000144 RID: 324 RVA: 0x00004E34 File Offset: 0x00003034
	// (set) Token: 0x06000145 RID: 325 RVA: 0x00004E3C File Offset: 0x0000303C
	public AppearanceCategory AppearanceCategory { get; set; }

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000146 RID: 326 RVA: 0x00004E45 File Offset: 0x00003045
	// (set) Token: 0x06000147 RID: 327 RVA: 0x00004E4D File Offset: 0x0000304D
	public AppearanceSubcategory AppearanceSubcategory { get; set; }

	// Token: 0x06000148 RID: 328 RVA: 0x00004E56 File Offset: 0x00003056
	public UINavigation()
	{
		this.Screen = UIScreen.None;
		this.IsFriendsOpen = false;
		this.IsScoreboardOpen = false;
		this.AppearanceCategory = AppearanceCategory.Head;
		this.AppearanceSubcategory = AppearanceSubcategory.Flags;
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00004E7C File Offset: 0x0000307C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UINavigation");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00004EC8 File Offset: 0x000030C8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Screen = ");
		builder.Append(this.Screen.ToString());
		builder.Append(", IsFriendsOpen = ");
		builder.Append(this.IsFriendsOpen.ToString());
		builder.Append(", IsScoreboardOpen = ");
		builder.Append(this.IsScoreboardOpen.ToString());
		builder.Append(", AppearanceCategory = ");
		builder.Append(this.AppearanceCategory.ToString());
		builder.Append(", AppearanceSubcategory = ");
		builder.Append(this.AppearanceSubcategory.ToString());
		return true;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00004F99 File Offset: 0x00003199
	[CompilerGenerated]
	public static bool operator !=(UINavigation left, UINavigation right)
	{
		return !(left == right);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00004FA5 File Offset: 0x000031A5
	[CompilerGenerated]
	public static bool operator ==(UINavigation left, UINavigation right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00004FB0 File Offset: 0x000031B0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<UIScreen>.Default.GetHashCode(this.<Screen>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsFriendsOpen>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsScoreboardOpen>k__BackingField)) * -1521134295 + EqualityComparer<AppearanceCategory>.Default.GetHashCode(this.<AppearanceCategory>k__BackingField)) * -1521134295 + EqualityComparer<AppearanceSubcategory>.Default.GetHashCode(this.<AppearanceSubcategory>k__BackingField);
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00005029 File Offset: 0x00003229
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UINavigation && this.Equals((UINavigation)obj);
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00005044 File Offset: 0x00003244
	[CompilerGenerated]
	public bool Equals(UINavigation other)
	{
		return EqualityComparer<UIScreen>.Default.Equals(this.<Screen>k__BackingField, other.<Screen>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsFriendsOpen>k__BackingField, other.<IsFriendsOpen>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsScoreboardOpen>k__BackingField, other.<IsScoreboardOpen>k__BackingField) && EqualityComparer<AppearanceCategory>.Default.Equals(this.<AppearanceCategory>k__BackingField, other.<AppearanceCategory>k__BackingField) && EqualityComparer<AppearanceSubcategory>.Default.Equals(this.<AppearanceSubcategory>k__BackingField, other.<AppearanceSubcategory>k__BackingField);
	}
}
