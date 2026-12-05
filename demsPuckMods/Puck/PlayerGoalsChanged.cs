using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200032F RID: 815
public readonly struct PlayerGoalsChanged : IEveryoneEvent, IEquatable<PlayerGoalsChanged>
{
	// Token: 0x06001B28 RID: 6952 RVA: 0x00046C4B File Offset: 0x00044E4B
	public PlayerGoalsChanged(Player Player, int OldGoals, int NewGoals)
	{
		this.Player = Player;
		this.OldGoals = OldGoals;
		this.NewGoals = NewGoals;
	}

	// Token: 0x17000454 RID: 1108
	// (get) Token: 0x06001B29 RID: 6953 RVA: 0x00046C62 File Offset: 0x00044E62
	// (set) Token: 0x06001B2A RID: 6954 RVA: 0x00046C6A File Offset: 0x00044E6A
	public Player Player { get; set; }

	// Token: 0x17000455 RID: 1109
	// (get) Token: 0x06001B2B RID: 6955 RVA: 0x00046C73 File Offset: 0x00044E73
	// (set) Token: 0x06001B2C RID: 6956 RVA: 0x00046C7B File Offset: 0x00044E7B
	public int OldGoals { get; set; }

	// Token: 0x17000456 RID: 1110
	// (get) Token: 0x06001B2D RID: 6957 RVA: 0x00046C84 File Offset: 0x00044E84
	// (set) Token: 0x06001B2E RID: 6958 RVA: 0x00046C8C File Offset: 0x00044E8C
	public int NewGoals { get; set; }

	// Token: 0x06001B2F RID: 6959 RVA: 0x00046C98 File Offset: 0x00044E98
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGoalsChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x00046CE4 File Offset: 0x00044EE4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldGoals = ");
		builder.Append(this.OldGoals.ToString());
		builder.Append(", NewGoals = ");
		builder.Append(this.NewGoals.ToString());
		return true;
	}

	// Token: 0x06001B31 RID: 6961 RVA: 0x00046D59 File Offset: 0x00044F59
	[CompilerGenerated]
	public static bool operator !=(PlayerGoalsChanged left, PlayerGoalsChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B32 RID: 6962 RVA: 0x00046D65 File Offset: 0x00044F65
	[CompilerGenerated]
	public static bool operator ==(PlayerGoalsChanged left, PlayerGoalsChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B33 RID: 6963 RVA: 0x00046D6F File Offset: 0x00044F6F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldGoals>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewGoals>k__BackingField);
	}

	// Token: 0x06001B34 RID: 6964 RVA: 0x00046DAF File Offset: 0x00044FAF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGoalsChanged && this.Equals((PlayerGoalsChanged)obj);
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x00046DC8 File Offset: 0x00044FC8
	[CompilerGenerated]
	public bool Equals(PlayerGoalsChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldGoals>k__BackingField, other.<OldGoals>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewGoals>k__BackingField, other.<NewGoals>k__BackingField);
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x00046E1D File Offset: 0x0004501D
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldGoals, out int NewGoals)
	{
		Player = this.Player;
		OldGoals = this.OldGoals;
		NewGoals = this.NewGoals;
	}
}
