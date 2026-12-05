using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000AD RID: 173
public readonly struct PlayerStatisticsWatchChangeRequested : IEquatable<PlayerStatisticsWatchChangeRequested>
{
	// Token: 0x060005AF RID: 1455 RVA: 0x0000E059 File Offset: 0x0000C259
	public PlayerStatisticsWatchChangeRequested(string Source, bool IsWatching)
	{
		this.Source = Source;
		this.IsWatching = IsWatching;
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0000E069 File Offset: 0x0000C269
	// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0000E071 File Offset: 0x0000C271
	public string Source { get; set; }

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0000E07A File Offset: 0x0000C27A
	// (set) Token: 0x060005B3 RID: 1459 RVA: 0x0000E082 File Offset: 0x0000C282
	public bool IsWatching { get; set; }

	// Token: 0x060005B4 RID: 1460 RVA: 0x0000E08C File Offset: 0x0000C28C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerStatisticsWatchChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x0000E0D8 File Offset: 0x0000C2D8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Source = ");
		builder.Append(this.Source);
		builder.Append(", IsWatching = ");
		builder.Append(this.IsWatching.ToString());
		return true;
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x0000E126 File Offset: 0x0000C326
	[CompilerGenerated]
	public static bool operator !=(PlayerStatisticsWatchChangeRequested left, PlayerStatisticsWatchChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x0000E132 File Offset: 0x0000C332
	[CompilerGenerated]
	public static bool operator ==(PlayerStatisticsWatchChangeRequested left, PlayerStatisticsWatchChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x0000E13C File Offset: 0x0000C33C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Source>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsWatching>k__BackingField);
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x0000E165 File Offset: 0x0000C365
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerStatisticsWatchChangeRequested && this.Equals((PlayerStatisticsWatchChangeRequested)obj);
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x0000E17D File Offset: 0x0000C37D
	[CompilerGenerated]
	public bool Equals(PlayerStatisticsWatchChangeRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Source>k__BackingField, other.<Source>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsWatching>k__BackingField, other.<IsWatching>k__BackingField);
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x0000E1AF File Offset: 0x0000C3AF
	[CompilerGenerated]
	public void Deconstruct(out string Source, out bool IsWatching)
	{
		Source = this.Source;
		IsWatching = this.IsWatching;
	}
}
