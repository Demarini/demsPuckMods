using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200047C RID: 1148
public readonly struct SettingsHideMyIdentityChangeRequested : IEquatable<SettingsHideMyIdentityChangeRequested>
{
	// Token: 0x06002878 RID: 10360 RVA: 0x0006CAD3 File Offset: 0x0006ACD3
	public SettingsHideMyIdentityChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000638 RID: 1592
	// (get) Token: 0x06002879 RID: 10361 RVA: 0x0006CADC File Offset: 0x0006ACDC
	// (set) Token: 0x0600287A RID: 10362 RVA: 0x0006CAD3 File Offset: 0x0006ACD3
	public bool Value { get; set; }

	// Token: 0x0600287B RID: 10363 RVA: 0x0006CAE4 File Offset: 0x0006ACE4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsHideMyIdentityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600287C RID: 10364 RVA: 0x0006CB30 File Offset: 0x0006AD30
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600287D RID: 10365 RVA: 0x0006CB65 File Offset: 0x0006AD65
	[CompilerGenerated]
	public static bool operator !=(SettingsHideMyIdentityChangeRequested left, SettingsHideMyIdentityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600287E RID: 10366 RVA: 0x0006CB71 File Offset: 0x0006AD71
	[CompilerGenerated]
	public static bool operator ==(SettingsHideMyIdentityChangeRequested left, SettingsHideMyIdentityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600287F RID: 10367 RVA: 0x0006CB7B File Offset: 0x0006AD7B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002880 RID: 10368 RVA: 0x0006CB8D File Offset: 0x0006AD8D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsHideMyIdentityChangeRequested && this.Equals((SettingsHideMyIdentityChangeRequested)obj);
	}

	// Token: 0x06002881 RID: 10369 RVA: 0x0006CBA5 File Offset: 0x0006ADA5
	[CompilerGenerated]
	public bool Equals(SettingsHideMyIdentityChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002882 RID: 10370 RVA: 0x0006CBBD File Offset: 0x0006ADBD
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
