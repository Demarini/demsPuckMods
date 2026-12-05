using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200000A RID: 10
public readonly struct UINavigationChanged : IEquatable<UINavigationChanged>
{
	// Token: 0x06000038 RID: 56 RVA: 0x00002613 File Offset: 0x00000813
	public UINavigationChanged(UINavigation OldUINavigation, UINavigation NewUINavigation)
	{
		this.OldUINavigation = OldUINavigation;
		this.NewUINavigation = NewUINavigation;
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000039 RID: 57 RVA: 0x00002623 File Offset: 0x00000823
	// (set) Token: 0x0600003A RID: 58 RVA: 0x0000262B File Offset: 0x0000082B
	public UINavigation OldUINavigation { get; set; }

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600003B RID: 59 RVA: 0x00002634 File Offset: 0x00000834
	// (set) Token: 0x0600003C RID: 60 RVA: 0x0000263C File Offset: 0x0000083C
	public UINavigation NewUINavigation { get; set; }

	// Token: 0x0600003D RID: 61 RVA: 0x00002648 File Offset: 0x00000848
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UINavigationChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00002694 File Offset: 0x00000894
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldUINavigation = ");
		builder.Append(this.OldUINavigation.ToString());
		builder.Append(", NewUINavigation = ");
		builder.Append(this.NewUINavigation.ToString());
		return true;
	}

	// Token: 0x0600003F RID: 63 RVA: 0x000026F0 File Offset: 0x000008F0
	[CompilerGenerated]
	public static bool operator !=(UINavigationChanged left, UINavigationChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000040 RID: 64 RVA: 0x000026FC File Offset: 0x000008FC
	[CompilerGenerated]
	public static bool operator ==(UINavigationChanged left, UINavigationChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00002706 File Offset: 0x00000906
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<UINavigation>.Default.GetHashCode(this.<OldUINavigation>k__BackingField) * -1521134295 + EqualityComparer<UINavigation>.Default.GetHashCode(this.<NewUINavigation>k__BackingField);
	}

	// Token: 0x06000042 RID: 66 RVA: 0x0000272F File Offset: 0x0000092F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UINavigationChanged && this.Equals((UINavigationChanged)obj);
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00002747 File Offset: 0x00000947
	[CompilerGenerated]
	public bool Equals(UINavigationChanged other)
	{
		return EqualityComparer<UINavigation>.Default.Equals(this.<OldUINavigation>k__BackingField, other.<OldUINavigation>k__BackingField) && EqualityComparer<UINavigation>.Default.Equals(this.<NewUINavigation>k__BackingField, other.<NewUINavigation>k__BackingField);
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00002779 File Offset: 0x00000979
	[CompilerGenerated]
	public void Deconstruct(out UINavigation OldUINavigation, out UINavigation NewUINavigation)
	{
		OldUINavigation = this.OldUINavigation;
		NewUINavigation = this.NewUINavigation;
	}
}
