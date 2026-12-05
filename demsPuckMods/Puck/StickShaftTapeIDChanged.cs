using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004AA RID: 1194
public readonly struct StickShaftTapeIDChanged : IEquatable<StickShaftTapeIDChanged>
{
	// Token: 0x06002A8C RID: 10892 RVA: 0x0006FD5C File Offset: 0x0006DF5C
	public StickShaftTapeIDChanged(PlayerTeam Team, PlayerRole Role, int OldValue, int NewValue)
	{
		this.Team = Team;
		this.Role = Role;
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000673 RID: 1651
	// (get) Token: 0x06002A8D RID: 10893 RVA: 0x0006FD7B File Offset: 0x0006DF7B
	// (set) Token: 0x06002A8E RID: 10894 RVA: 0x0006FD83 File Offset: 0x0006DF83
	public PlayerTeam Team { get; set; }

	// Token: 0x17000674 RID: 1652
	// (get) Token: 0x06002A8F RID: 10895 RVA: 0x0006FD8C File Offset: 0x0006DF8C
	// (set) Token: 0x06002A90 RID: 10896 RVA: 0x0006FD94 File Offset: 0x0006DF94
	public PlayerRole Role { get; set; }

	// Token: 0x17000675 RID: 1653
	// (get) Token: 0x06002A91 RID: 10897 RVA: 0x0006FD9D File Offset: 0x0006DF9D
	// (set) Token: 0x06002A92 RID: 10898 RVA: 0x0006FDA5 File Offset: 0x0006DFA5
	public int OldValue { get; set; }

	// Token: 0x17000676 RID: 1654
	// (get) Token: 0x06002A93 RID: 10899 RVA: 0x0006FDAE File Offset: 0x0006DFAE
	// (set) Token: 0x06002A94 RID: 10900 RVA: 0x0006FDB6 File Offset: 0x0006DFB6
	public int NewValue { get; set; }

	// Token: 0x06002A95 RID: 10901 RVA: 0x0006FDC0 File Offset: 0x0006DFC0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StickShaftTapeIDChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A96 RID: 10902 RVA: 0x0006FE0C File Offset: 0x0006E00C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Team = ");
		builder.Append(this.Team.ToString());
		builder.Append(", Role = ");
		builder.Append(this.Role.ToString());
		builder.Append(", OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A97 RID: 10903 RVA: 0x0006FEB6 File Offset: 0x0006E0B6
	[CompilerGenerated]
	public static bool operator !=(StickShaftTapeIDChanged left, StickShaftTapeIDChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A98 RID: 10904 RVA: 0x0006FEC2 File Offset: 0x0006E0C2
	[CompilerGenerated]
	public static bool operator ==(StickShaftTapeIDChanged left, StickShaftTapeIDChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A99 RID: 10905 RVA: 0x0006FECC File Offset: 0x0006E0CC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField) * -1521134295 + EqualityComparer<PlayerRole>.Default.GetHashCode(this.<Role>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A9A RID: 10906 RVA: 0x0006FF2E File Offset: 0x0006E12E
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is StickShaftTapeIDChanged && this.Equals((StickShaftTapeIDChanged)obj);
	}

	// Token: 0x06002A9B RID: 10907 RVA: 0x0006FF48 File Offset: 0x0006E148
	[CompilerGenerated]
	public bool Equals(StickShaftTapeIDChanged other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<PlayerRole>.Default.Equals(this.<Role>k__BackingField, other.<Role>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A9C RID: 10908 RVA: 0x0006FFB5 File Offset: 0x0006E1B5
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam Team, out PlayerRole Role, out int OldValue, out int NewValue)
	{
		Team = this.Team;
		Role = this.Role;
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
