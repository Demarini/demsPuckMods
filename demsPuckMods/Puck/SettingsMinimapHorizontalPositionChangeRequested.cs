using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000484 RID: 1156
public readonly struct SettingsMinimapHorizontalPositionChangeRequested : IEquatable<SettingsMinimapHorizontalPositionChangeRequested>
{
	// Token: 0x060028D0 RID: 10448 RVA: 0x0006D273 File Offset: 0x0006B473
	public SettingsMinimapHorizontalPositionChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000640 RID: 1600
	// (get) Token: 0x060028D1 RID: 10449 RVA: 0x0006D27C File Offset: 0x0006B47C
	// (set) Token: 0x060028D2 RID: 10450 RVA: 0x0006D273 File Offset: 0x0006B473
	public float Value { get; set; }

	// Token: 0x060028D3 RID: 10451 RVA: 0x0006D284 File Offset: 0x0006B484
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsMinimapHorizontalPositionChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060028D4 RID: 10452 RVA: 0x0006D2D0 File Offset: 0x0006B4D0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060028D5 RID: 10453 RVA: 0x0006D305 File Offset: 0x0006B505
	[CompilerGenerated]
	public static bool operator !=(SettingsMinimapHorizontalPositionChangeRequested left, SettingsMinimapHorizontalPositionChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060028D6 RID: 10454 RVA: 0x0006D311 File Offset: 0x0006B511
	[CompilerGenerated]
	public static bool operator ==(SettingsMinimapHorizontalPositionChangeRequested left, SettingsMinimapHorizontalPositionChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028D7 RID: 10455 RVA: 0x0006D31B File Offset: 0x0006B51B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028D8 RID: 10456 RVA: 0x0006D32D File Offset: 0x0006B52D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsMinimapHorizontalPositionChangeRequested && this.Equals((SettingsMinimapHorizontalPositionChangeRequested)obj);
	}

	// Token: 0x060028D9 RID: 10457 RVA: 0x0006D345 File Offset: 0x0006B545
	[CompilerGenerated]
	public bool Equals(SettingsMinimapHorizontalPositionChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028DA RID: 10458 RVA: 0x0006D35D File Offset: 0x0006B55D
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
