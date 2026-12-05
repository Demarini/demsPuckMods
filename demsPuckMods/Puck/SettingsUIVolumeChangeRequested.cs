using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000499 RID: 1177
public readonly struct SettingsUIVolumeChangeRequested : IEquatable<SettingsUIVolumeChangeRequested>
{
	// Token: 0x060029B7 RID: 10679 RVA: 0x0006E677 File Offset: 0x0006C877
	public SettingsUIVolumeChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000655 RID: 1621
	// (get) Token: 0x060029B8 RID: 10680 RVA: 0x0006E680 File Offset: 0x0006C880
	// (set) Token: 0x060029B9 RID: 10681 RVA: 0x0006E677 File Offset: 0x0006C877
	public float Value { get; set; }

	// Token: 0x060029BA RID: 10682 RVA: 0x0006E688 File Offset: 0x0006C888
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsUIVolumeChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029BB RID: 10683 RVA: 0x0006E6D4 File Offset: 0x0006C8D4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060029BC RID: 10684 RVA: 0x0006E709 File Offset: 0x0006C909
	[CompilerGenerated]
	public static bool operator !=(SettingsUIVolumeChangeRequested left, SettingsUIVolumeChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060029BD RID: 10685 RVA: 0x0006E715 File Offset: 0x0006C915
	[CompilerGenerated]
	public static bool operator ==(SettingsUIVolumeChangeRequested left, SettingsUIVolumeChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060029BE RID: 10686 RVA: 0x0006E71F File Offset: 0x0006C91F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060029BF RID: 10687 RVA: 0x0006E731 File Offset: 0x0006C931
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsUIVolumeChangeRequested && this.Equals((SettingsUIVolumeChangeRequested)obj);
	}

	// Token: 0x060029C0 RID: 10688 RVA: 0x0006E749 File Offset: 0x0006C949
	[CompilerGenerated]
	public bool Equals(SettingsUIVolumeChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060029C1 RID: 10689 RVA: 0x0006E761 File Offset: 0x0006C961
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
