using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000483 RID: 1155
public readonly struct SettingsMinimapBackgroundOpacityChangeRequested : IEquatable<SettingsMinimapBackgroundOpacityChangeRequested>
{
	// Token: 0x060028C5 RID: 10437 RVA: 0x0006D17F File Offset: 0x0006B37F
	public SettingsMinimapBackgroundOpacityChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700063F RID: 1599
	// (get) Token: 0x060028C6 RID: 10438 RVA: 0x0006D188 File Offset: 0x0006B388
	// (set) Token: 0x060028C7 RID: 10439 RVA: 0x0006D17F File Offset: 0x0006B37F
	public float Value { get; set; }

	// Token: 0x060028C8 RID: 10440 RVA: 0x0006D190 File Offset: 0x0006B390
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsMinimapBackgroundOpacityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060028C9 RID: 10441 RVA: 0x0006D1DC File Offset: 0x0006B3DC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060028CA RID: 10442 RVA: 0x0006D211 File Offset: 0x0006B411
	[CompilerGenerated]
	public static bool operator !=(SettingsMinimapBackgroundOpacityChangeRequested left, SettingsMinimapBackgroundOpacityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060028CB RID: 10443 RVA: 0x0006D21D File Offset: 0x0006B41D
	[CompilerGenerated]
	public static bool operator ==(SettingsMinimapBackgroundOpacityChangeRequested left, SettingsMinimapBackgroundOpacityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028CC RID: 10444 RVA: 0x0006D227 File Offset: 0x0006B427
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028CD RID: 10445 RVA: 0x0006D239 File Offset: 0x0006B439
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsMinimapBackgroundOpacityChangeRequested && this.Equals((SettingsMinimapBackgroundOpacityChangeRequested)obj);
	}

	// Token: 0x060028CE RID: 10446 RVA: 0x0006D251 File Offset: 0x0006B451
	[CompilerGenerated]
	public bool Equals(SettingsMinimapBackgroundOpacityChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028CF RID: 10447 RVA: 0x0006D269 File Offset: 0x0006B469
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
