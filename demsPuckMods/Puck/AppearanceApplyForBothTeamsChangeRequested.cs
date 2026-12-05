using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004B3 RID: 1203
public readonly struct AppearanceApplyForBothTeamsChangeRequested : IEquatable<AppearanceApplyForBothTeamsChangeRequested>
{
	// Token: 0x06002B09 RID: 11017 RVA: 0x00070C9B File Offset: 0x0006EE9B
	public AppearanceApplyForBothTeamsChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000689 RID: 1673
	// (get) Token: 0x06002B0A RID: 11018 RVA: 0x00070CA4 File Offset: 0x0006EEA4
	// (set) Token: 0x06002B0B RID: 11019 RVA: 0x00070C9B File Offset: 0x0006EE9B
	public bool Value { get; set; }

	// Token: 0x06002B0C RID: 11020 RVA: 0x00070CAC File Offset: 0x0006EEAC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AppearanceApplyForBothTeamsChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002B0D RID: 11021 RVA: 0x00070CF8 File Offset: 0x0006EEF8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002B0E RID: 11022 RVA: 0x00070D2D File Offset: 0x0006EF2D
	[CompilerGenerated]
	public static bool operator !=(AppearanceApplyForBothTeamsChangeRequested left, AppearanceApplyForBothTeamsChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002B0F RID: 11023 RVA: 0x00070D39 File Offset: 0x0006EF39
	[CompilerGenerated]
	public static bool operator ==(AppearanceApplyForBothTeamsChangeRequested left, AppearanceApplyForBothTeamsChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002B10 RID: 11024 RVA: 0x00070D43 File Offset: 0x0006EF43
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002B11 RID: 11025 RVA: 0x00070D55 File Offset: 0x0006EF55
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AppearanceApplyForBothTeamsChangeRequested && this.Equals((AppearanceApplyForBothTeamsChangeRequested)obj);
	}

	// Token: 0x06002B12 RID: 11026 RVA: 0x00070D6D File Offset: 0x0006EF6D
	[CompilerGenerated]
	public bool Equals(AppearanceApplyForBothTeamsChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002B13 RID: 11027 RVA: 0x00070D85 File Offset: 0x0006EF85
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
