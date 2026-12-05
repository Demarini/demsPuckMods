using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000442 RID: 1090
public readonly struct AmbientVolumeChanged : IEquatable<AmbientVolumeChanged>
{
	// Token: 0x0600259E RID: 9630 RVA: 0x00067BF5 File Offset: 0x00065DF5
	public AmbientVolumeChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005D0 RID: 1488
	// (get) Token: 0x0600259F RID: 9631 RVA: 0x00067C05 File Offset: 0x00065E05
	// (set) Token: 0x060025A0 RID: 9632 RVA: 0x00067C0D File Offset: 0x00065E0D
	public float OldValue { get; set; }

	// Token: 0x170005D1 RID: 1489
	// (get) Token: 0x060025A1 RID: 9633 RVA: 0x00067C16 File Offset: 0x00065E16
	// (set) Token: 0x060025A2 RID: 9634 RVA: 0x00067C1E File Offset: 0x00065E1E
	public float NewValue { get; set; }

	// Token: 0x060025A3 RID: 9635 RVA: 0x00067C28 File Offset: 0x00065E28
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AmbientVolumeChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060025A4 RID: 9636 RVA: 0x00067C74 File Offset: 0x00065E74
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060025A5 RID: 9637 RVA: 0x00067CD0 File Offset: 0x00065ED0
	[CompilerGenerated]
	public static bool operator !=(AmbientVolumeChanged left, AmbientVolumeChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060025A6 RID: 9638 RVA: 0x00067CDC File Offset: 0x00065EDC
	[CompilerGenerated]
	public static bool operator ==(AmbientVolumeChanged left, AmbientVolumeChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060025A7 RID: 9639 RVA: 0x00067CE6 File Offset: 0x00065EE6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060025A8 RID: 9640 RVA: 0x00067D0F File Offset: 0x00065F0F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AmbientVolumeChanged && this.Equals((AmbientVolumeChanged)obj);
	}

	// Token: 0x060025A9 RID: 9641 RVA: 0x00067D27 File Offset: 0x00065F27
	[CompilerGenerated]
	public bool Equals(AmbientVolumeChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060025AA RID: 9642 RVA: 0x00067D59 File Offset: 0x00065F59
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
