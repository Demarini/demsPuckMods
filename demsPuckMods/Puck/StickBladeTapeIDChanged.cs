using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A9 RID: 1193
public readonly struct StickBladeTapeIDChanged : IEquatable<StickBladeTapeIDChanged>
{
	// Token: 0x06002A7B RID: 10875 RVA: 0x0006FADF File Offset: 0x0006DCDF
	public StickBladeTapeIDChanged(PlayerTeam Team, PlayerRole Role, int OldValue, int NewValue)
	{
		this.Team = Team;
		this.Role = Role;
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700066F RID: 1647
	// (get) Token: 0x06002A7C RID: 10876 RVA: 0x0006FAFE File Offset: 0x0006DCFE
	// (set) Token: 0x06002A7D RID: 10877 RVA: 0x0006FB06 File Offset: 0x0006DD06
	public PlayerTeam Team { get; set; }

	// Token: 0x17000670 RID: 1648
	// (get) Token: 0x06002A7E RID: 10878 RVA: 0x0006FB0F File Offset: 0x0006DD0F
	// (set) Token: 0x06002A7F RID: 10879 RVA: 0x0006FB17 File Offset: 0x0006DD17
	public PlayerRole Role { get; set; }

	// Token: 0x17000671 RID: 1649
	// (get) Token: 0x06002A80 RID: 10880 RVA: 0x0006FB20 File Offset: 0x0006DD20
	// (set) Token: 0x06002A81 RID: 10881 RVA: 0x0006FB28 File Offset: 0x0006DD28
	public int OldValue { get; set; }

	// Token: 0x17000672 RID: 1650
	// (get) Token: 0x06002A82 RID: 10882 RVA: 0x0006FB31 File Offset: 0x0006DD31
	// (set) Token: 0x06002A83 RID: 10883 RVA: 0x0006FB39 File Offset: 0x0006DD39
	public int NewValue { get; set; }

	// Token: 0x06002A84 RID: 10884 RVA: 0x0006FB44 File Offset: 0x0006DD44
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StickBladeTapeIDChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A85 RID: 10885 RVA: 0x0006FB90 File Offset: 0x0006DD90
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

	// Token: 0x06002A86 RID: 10886 RVA: 0x0006FC3A File Offset: 0x0006DE3A
	[CompilerGenerated]
	public static bool operator !=(StickBladeTapeIDChanged left, StickBladeTapeIDChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A87 RID: 10887 RVA: 0x0006FC46 File Offset: 0x0006DE46
	[CompilerGenerated]
	public static bool operator ==(StickBladeTapeIDChanged left, StickBladeTapeIDChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A88 RID: 10888 RVA: 0x0006FC50 File Offset: 0x0006DE50
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField) * -1521134295 + EqualityComparer<PlayerRole>.Default.GetHashCode(this.<Role>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A89 RID: 10889 RVA: 0x0006FCB2 File Offset: 0x0006DEB2
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is StickBladeTapeIDChanged && this.Equals((StickBladeTapeIDChanged)obj);
	}

	// Token: 0x06002A8A RID: 10890 RVA: 0x0006FCCC File Offset: 0x0006DECC
	[CompilerGenerated]
	public bool Equals(StickBladeTapeIDChanged other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<PlayerRole>.Default.Equals(this.<Role>k__BackingField, other.<Role>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A8B RID: 10891 RVA: 0x0006FD39 File Offset: 0x0006DF39
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam Team, out PlayerRole Role, out int OldValue, out int NewValue)
	{
		Team = this.Team;
		Role = this.Role;
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
