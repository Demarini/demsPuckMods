using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000454 RID: 1108
public readonly struct HeadgearIDChanged : IEquatable<HeadgearIDChanged>
{
	// Token: 0x06002688 RID: 9864 RVA: 0x00069663 File Offset: 0x00067863
	public HeadgearIDChanged(PlayerTeam Team, PlayerRole Role, int OldValue, int NewValue)
	{
		this.Team = Team;
		this.Role = Role;
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005F4 RID: 1524
	// (get) Token: 0x06002689 RID: 9865 RVA: 0x00069682 File Offset: 0x00067882
	// (set) Token: 0x0600268A RID: 9866 RVA: 0x0006968A File Offset: 0x0006788A
	public PlayerTeam Team { get; set; }

	// Token: 0x170005F5 RID: 1525
	// (get) Token: 0x0600268B RID: 9867 RVA: 0x00069693 File Offset: 0x00067893
	// (set) Token: 0x0600268C RID: 9868 RVA: 0x0006969B File Offset: 0x0006789B
	public PlayerRole Role { get; set; }

	// Token: 0x170005F6 RID: 1526
	// (get) Token: 0x0600268D RID: 9869 RVA: 0x000696A4 File Offset: 0x000678A4
	// (set) Token: 0x0600268E RID: 9870 RVA: 0x000696AC File Offset: 0x000678AC
	public int OldValue { get; set; }

	// Token: 0x170005F7 RID: 1527
	// (get) Token: 0x0600268F RID: 9871 RVA: 0x000696B5 File Offset: 0x000678B5
	// (set) Token: 0x06002690 RID: 9872 RVA: 0x000696BD File Offset: 0x000678BD
	public int NewValue { get; set; }

	// Token: 0x06002691 RID: 9873 RVA: 0x000696C8 File Offset: 0x000678C8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HeadgearIDChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002692 RID: 9874 RVA: 0x00069714 File Offset: 0x00067914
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

	// Token: 0x06002693 RID: 9875 RVA: 0x000697BE File Offset: 0x000679BE
	[CompilerGenerated]
	public static bool operator !=(HeadgearIDChanged left, HeadgearIDChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002694 RID: 9876 RVA: 0x000697CA File Offset: 0x000679CA
	[CompilerGenerated]
	public static bool operator ==(HeadgearIDChanged left, HeadgearIDChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002695 RID: 9877 RVA: 0x000697D4 File Offset: 0x000679D4
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField) * -1521134295 + EqualityComparer<PlayerRole>.Default.GetHashCode(this.<Role>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002696 RID: 9878 RVA: 0x00069836 File Offset: 0x00067A36
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is HeadgearIDChanged && this.Equals((HeadgearIDChanged)obj);
	}

	// Token: 0x06002697 RID: 9879 RVA: 0x00069850 File Offset: 0x00067A50
	[CompilerGenerated]
	public bool Equals(HeadgearIDChanged other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<PlayerRole>.Default.Equals(this.<Role>k__BackingField, other.<Role>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002698 RID: 9880 RVA: 0x000698BD File Offset: 0x00067ABD
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam Team, out PlayerRole Role, out int OldValue, out int NewValue)
	{
		Team = this.Team;
		Role = this.Role;
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
