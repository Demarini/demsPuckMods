using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200045B RID: 1115
public readonly struct JerseyIDChanged : IEquatable<JerseyIDChanged>
{
	// Token: 0x060026E7 RID: 9959 RVA: 0x0006A1AF File Offset: 0x000683AF
	public JerseyIDChanged(PlayerTeam Team, PlayerRole Role, int OldValue, int NewValue)
	{
		this.Team = Team;
		this.Role = Role;
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000604 RID: 1540
	// (get) Token: 0x060026E8 RID: 9960 RVA: 0x0006A1CE File Offset: 0x000683CE
	// (set) Token: 0x060026E9 RID: 9961 RVA: 0x0006A1D6 File Offset: 0x000683D6
	public PlayerTeam Team { get; set; }

	// Token: 0x17000605 RID: 1541
	// (get) Token: 0x060026EA RID: 9962 RVA: 0x0006A1DF File Offset: 0x000683DF
	// (set) Token: 0x060026EB RID: 9963 RVA: 0x0006A1E7 File Offset: 0x000683E7
	public PlayerRole Role { get; set; }

	// Token: 0x17000606 RID: 1542
	// (get) Token: 0x060026EC RID: 9964 RVA: 0x0006A1F0 File Offset: 0x000683F0
	// (set) Token: 0x060026ED RID: 9965 RVA: 0x0006A1F8 File Offset: 0x000683F8
	public int OldValue { get; set; }

	// Token: 0x17000607 RID: 1543
	// (get) Token: 0x060026EE RID: 9966 RVA: 0x0006A201 File Offset: 0x00068401
	// (set) Token: 0x060026EF RID: 9967 RVA: 0x0006A209 File Offset: 0x00068409
	public int NewValue { get; set; }

	// Token: 0x060026F0 RID: 9968 RVA: 0x0006A214 File Offset: 0x00068414
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("JerseyIDChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060026F1 RID: 9969 RVA: 0x0006A260 File Offset: 0x00068460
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

	// Token: 0x060026F2 RID: 9970 RVA: 0x0006A30A File Offset: 0x0006850A
	[CompilerGenerated]
	public static bool operator !=(JerseyIDChanged left, JerseyIDChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060026F3 RID: 9971 RVA: 0x0006A316 File Offset: 0x00068516
	[CompilerGenerated]
	public static bool operator ==(JerseyIDChanged left, JerseyIDChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060026F4 RID: 9972 RVA: 0x0006A320 File Offset: 0x00068520
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField) * -1521134295 + EqualityComparer<PlayerRole>.Default.GetHashCode(this.<Role>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060026F5 RID: 9973 RVA: 0x0006A382 File Offset: 0x00068582
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is JerseyIDChanged && this.Equals((JerseyIDChanged)obj);
	}

	// Token: 0x060026F6 RID: 9974 RVA: 0x0006A39C File Offset: 0x0006859C
	[CompilerGenerated]
	public bool Equals(JerseyIDChanged other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<PlayerRole>.Default.Equals(this.<Role>k__BackingField, other.<Role>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060026F7 RID: 9975 RVA: 0x0006A409 File Offset: 0x00068609
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam Team, out PlayerRole Role, out int OldValue, out int NewValue)
	{
		Team = this.Team;
		Role = this.Role;
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
