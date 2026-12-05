using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200052A RID: 1322
public readonly struct TutorialOnboardingChanged : IEquatable<TutorialOnboardingChanged>
{
	// Token: 0x06002F6F RID: 12143 RVA: 0x0007B423 File Offset: 0x00079623
	public TutorialOnboardingChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000731 RID: 1841
	// (get) Token: 0x06002F70 RID: 12144 RVA: 0x0007B433 File Offset: 0x00079633
	// (set) Token: 0x06002F71 RID: 12145 RVA: 0x0007B43B File Offset: 0x0007963B
	public bool OldValue { get; set; }

	// Token: 0x17000732 RID: 1842
	// (get) Token: 0x06002F72 RID: 12146 RVA: 0x0007B444 File Offset: 0x00079644
	// (set) Token: 0x06002F73 RID: 12147 RVA: 0x0007B44C File Offset: 0x0007964C
	public bool NewValue { get; set; }

	// Token: 0x06002F74 RID: 12148 RVA: 0x0007B458 File Offset: 0x00079658
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TutorialOnboardingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F75 RID: 12149 RVA: 0x0007B4A4 File Offset: 0x000796A4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x0007B500 File Offset: 0x00079700
	[CompilerGenerated]
	public static bool operator !=(TutorialOnboardingChanged left, TutorialOnboardingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002F77 RID: 12151 RVA: 0x0007B50C File Offset: 0x0007970C
	[CompilerGenerated]
	public static bool operator ==(TutorialOnboardingChanged left, TutorialOnboardingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F78 RID: 12152 RVA: 0x0007B516 File Offset: 0x00079716
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002F79 RID: 12153 RVA: 0x0007B53F File Offset: 0x0007973F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TutorialOnboardingChanged && this.Equals((TutorialOnboardingChanged)obj);
	}

	// Token: 0x06002F7A RID: 12154 RVA: 0x0007B557 File Offset: 0x00079757
	[CompilerGenerated]
	public bool Equals(TutorialOnboardingChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002F7B RID: 12155 RVA: 0x0007B589 File Offset: 0x00079789
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
