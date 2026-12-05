using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002B8 RID: 696
public readonly struct AppearancePreviewChanged : IEquatable<AppearancePreviewChanged>
{
	// Token: 0x060016A3 RID: 5795 RVA: 0x00037289 File Offset: 0x00035489
	public AppearancePreviewChanged(AppearancePreview OldAppearancePreview, AppearancePreview NewAppearancePreview)
	{
		this.OldAppearancePreview = OldAppearancePreview;
		this.NewAppearancePreview = NewAppearancePreview;
	}

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x060016A4 RID: 5796 RVA: 0x00037299 File Offset: 0x00035499
	// (set) Token: 0x060016A5 RID: 5797 RVA: 0x000372A1 File Offset: 0x000354A1
	public AppearancePreview OldAppearancePreview { get; set; }

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x060016A6 RID: 5798 RVA: 0x000372AA File Offset: 0x000354AA
	// (set) Token: 0x060016A7 RID: 5799 RVA: 0x000372B2 File Offset: 0x000354B2
	public AppearancePreview NewAppearancePreview { get; set; }

	// Token: 0x060016A8 RID: 5800 RVA: 0x000372BC File Offset: 0x000354BC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AppearancePreviewChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x00037308 File Offset: 0x00035508
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldAppearancePreview = ");
		builder.Append(this.OldAppearancePreview.ToString());
		builder.Append(", NewAppearancePreview = ");
		builder.Append(this.NewAppearancePreview.ToString());
		return true;
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x00037364 File Offset: 0x00035564
	[CompilerGenerated]
	public static bool operator !=(AppearancePreviewChanged left, AppearancePreviewChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x00037370 File Offset: 0x00035570
	[CompilerGenerated]
	public static bool operator ==(AppearancePreviewChanged left, AppearancePreviewChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x0003737A File Offset: 0x0003557A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<AppearancePreview>.Default.GetHashCode(this.<OldAppearancePreview>k__BackingField) * -1521134295 + EqualityComparer<AppearancePreview>.Default.GetHashCode(this.<NewAppearancePreview>k__BackingField);
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x000373A3 File Offset: 0x000355A3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AppearancePreviewChanged && this.Equals((AppearancePreviewChanged)obj);
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x000373BB File Offset: 0x000355BB
	[CompilerGenerated]
	public bool Equals(AppearancePreviewChanged other)
	{
		return EqualityComparer<AppearancePreview>.Default.Equals(this.<OldAppearancePreview>k__BackingField, other.<OldAppearancePreview>k__BackingField) && EqualityComparer<AppearancePreview>.Default.Equals(this.<NewAppearancePreview>k__BackingField, other.<NewAppearancePreview>k__BackingField);
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x000373ED File Offset: 0x000355ED
	[CompilerGenerated]
	public void Deconstruct(out AppearancePreview OldAppearancePreview, out AppearancePreview NewAppearancePreview)
	{
		OldAppearancePreview = this.OldAppearancePreview;
		NewAppearancePreview = this.NewAppearancePreview;
	}
}
