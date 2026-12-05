using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000249 RID: 585
public readonly struct PuckEnterGoal : IServerEvent, IEquatable<PuckEnterGoal>
{
	// Token: 0x06001270 RID: 4720 RVA: 0x0002B69F File Offset: 0x0002989F
	public PuckEnterGoal(Puck Puck, PlayerTeam Team)
	{
		this.Puck = Puck;
		this.Team = Team;
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06001271 RID: 4721 RVA: 0x0002B6AF File Offset: 0x000298AF
	// (set) Token: 0x06001272 RID: 4722 RVA: 0x0002B6B7 File Offset: 0x000298B7
	public Puck Puck { get; set; }

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06001273 RID: 4723 RVA: 0x0002B6C0 File Offset: 0x000298C0
	// (set) Token: 0x06001274 RID: 4724 RVA: 0x0002B6C8 File Offset: 0x000298C8
	public PlayerTeam Team { get; set; }

	// Token: 0x06001275 RID: 4725 RVA: 0x0002B6D4 File Offset: 0x000298D4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckEnterGoal");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x0002B720 File Offset: 0x00029920
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Puck = ");
		builder.Append(this.Puck);
		builder.Append(", Team = ");
		builder.Append(this.Team.ToString());
		return true;
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x0002B76E File Offset: 0x0002996E
	[CompilerGenerated]
	public static bool operator !=(PuckEnterGoal left, PuckEnterGoal right)
	{
		return !(left == right);
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x0002B77A File Offset: 0x0002997A
	[CompilerGenerated]
	public static bool operator ==(PuckEnterGoal left, PuckEnterGoal right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x0002B784 File Offset: 0x00029984
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField) * -1521134295 + EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField);
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x0002B7AD File Offset: 0x000299AD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckEnterGoal && this.Equals((PuckEnterGoal)obj);
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x0002B7C5 File Offset: 0x000299C5
	[CompilerGenerated]
	public bool Equals(PuckEnterGoal other)
	{
		return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField) && EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField);
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x0002B7F7 File Offset: 0x000299F7
	[CompilerGenerated]
	public void Deconstruct(out Puck Puck, out PlayerTeam Team)
	{
		Puck = this.Puck;
		Team = this.Team;
	}
}
