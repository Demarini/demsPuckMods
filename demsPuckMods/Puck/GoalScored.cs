using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000242 RID: 578
public readonly struct GoalScored : IEveryoneEvent, IEquatable<GoalScored>
{
	// Token: 0x0600121A RID: 4634 RVA: 0x0002AC1F File Offset: 0x00028E1F
	public GoalScored(PlayerTeam ByTeam, Player GoalPlayer, Player AssistPlayer, Player SecondAssistPlayer, Puck Puck)
	{
		this.ByTeam = ByTeam;
		this.GoalPlayer = GoalPlayer;
		this.AssistPlayer = AssistPlayer;
		this.SecondAssistPlayer = SecondAssistPlayer;
		this.Puck = Puck;
	}

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x0600121B RID: 4635 RVA: 0x0002AC46 File Offset: 0x00028E46
	// (set) Token: 0x0600121C RID: 4636 RVA: 0x0002AC4E File Offset: 0x00028E4E
	public PlayerTeam ByTeam { get; set; }

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x0600121D RID: 4637 RVA: 0x0002AC57 File Offset: 0x00028E57
	// (set) Token: 0x0600121E RID: 4638 RVA: 0x0002AC5F File Offset: 0x00028E5F
	public Player GoalPlayer { get; set; }

	// Token: 0x17000303 RID: 771
	// (get) Token: 0x0600121F RID: 4639 RVA: 0x0002AC68 File Offset: 0x00028E68
	// (set) Token: 0x06001220 RID: 4640 RVA: 0x0002AC70 File Offset: 0x00028E70
	public Player AssistPlayer { get; set; }

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x06001221 RID: 4641 RVA: 0x0002AC79 File Offset: 0x00028E79
	// (set) Token: 0x06001222 RID: 4642 RVA: 0x0002AC81 File Offset: 0x00028E81
	public Player SecondAssistPlayer { get; set; }

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x06001223 RID: 4643 RVA: 0x0002AC8A File Offset: 0x00028E8A
	// (set) Token: 0x06001224 RID: 4644 RVA: 0x0002AC92 File Offset: 0x00028E92
	public Puck Puck { get; set; }

	// Token: 0x06001225 RID: 4645 RVA: 0x0002AC9C File Offset: 0x00028E9C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GoalScored");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x0002ACE8 File Offset: 0x00028EE8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ByTeam = ");
		builder.Append(this.ByTeam.ToString());
		builder.Append(", GoalPlayer = ");
		builder.Append(this.GoalPlayer);
		builder.Append(", AssistPlayer = ");
		builder.Append(this.AssistPlayer);
		builder.Append(", SecondAssistPlayer = ");
		builder.Append(this.SecondAssistPlayer);
		builder.Append(", Puck = ");
		builder.Append(this.Puck);
		return true;
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x0002AD81 File Offset: 0x00028F81
	[CompilerGenerated]
	public static bool operator !=(GoalScored left, GoalScored right)
	{
		return !(left == right);
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x0002AD8D File Offset: 0x00028F8D
	[CompilerGenerated]
	public static bool operator ==(GoalScored left, GoalScored right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x0002AD98 File Offset: 0x00028F98
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<ByTeam>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<GoalPlayer>k__BackingField)) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<AssistPlayer>k__BackingField)) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<SecondAssistPlayer>k__BackingField)) * -1521134295 + EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField);
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x0002AE11 File Offset: 0x00029011
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GoalScored && this.Equals((GoalScored)obj);
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x0002AE2C File Offset: 0x0002902C
	[CompilerGenerated]
	public bool Equals(GoalScored other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<ByTeam>k__BackingField, other.<ByTeam>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<GoalPlayer>k__BackingField, other.<GoalPlayer>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<AssistPlayer>k__BackingField, other.<AssistPlayer>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<SecondAssistPlayer>k__BackingField, other.<SecondAssistPlayer>k__BackingField) && EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField);
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x0002AEB1 File Offset: 0x000290B1
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam ByTeam, out Player GoalPlayer, out Player AssistPlayer, out Player SecondAssistPlayer, out Puck Puck)
	{
		ByTeam = this.ByTeam;
		GoalPlayer = this.GoalPlayer;
		AssistPlayer = this.AssistPlayer;
		SecondAssistPlayer = this.SecondAssistPlayer;
		Puck = this.Puck;
	}
}
