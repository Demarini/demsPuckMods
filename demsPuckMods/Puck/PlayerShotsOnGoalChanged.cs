using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200033B RID: 827
public readonly struct PlayerShotsOnGoalChanged : IEveryoneEvent, IEquatable<PlayerShotsOnGoalChanged>
{
	// Token: 0x06001BD4 RID: 7124 RVA: 0x000480FF File Offset: 0x000462FF
	public PlayerShotsOnGoalChanged(Player Player, int OldShotsOnGoal, int NewShotsOnGoal)
	{
		this.Player = Player;
		this.OldShotsOnGoal = OldShotsOnGoal;
		this.NewShotsOnGoal = NewShotsOnGoal;
	}

	// Token: 0x17000474 RID: 1140
	// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x00048116 File Offset: 0x00046316
	// (set) Token: 0x06001BD6 RID: 7126 RVA: 0x0004811E File Offset: 0x0004631E
	public Player Player { get; set; }

	// Token: 0x17000475 RID: 1141
	// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x00048127 File Offset: 0x00046327
	// (set) Token: 0x06001BD8 RID: 7128 RVA: 0x0004812F File Offset: 0x0004632F
	public int OldShotsOnGoal { get; set; }

	// Token: 0x17000476 RID: 1142
	// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x00048138 File Offset: 0x00046338
	// (set) Token: 0x06001BDA RID: 7130 RVA: 0x00048140 File Offset: 0x00046340
	public int NewShotsOnGoal { get; set; }

	// Token: 0x06001BDB RID: 7131 RVA: 0x0004814C File Offset: 0x0004634C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerShotsOnGoalChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001BDC RID: 7132 RVA: 0x00048198 File Offset: 0x00046398
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldShotsOnGoal = ");
		builder.Append(this.OldShotsOnGoal.ToString());
		builder.Append(", NewShotsOnGoal = ");
		builder.Append(this.NewShotsOnGoal.ToString());
		return true;
	}

	// Token: 0x06001BDD RID: 7133 RVA: 0x0004820D File Offset: 0x0004640D
	[CompilerGenerated]
	public static bool operator !=(PlayerShotsOnGoalChanged left, PlayerShotsOnGoalChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001BDE RID: 7134 RVA: 0x00048219 File Offset: 0x00046419
	[CompilerGenerated]
	public static bool operator ==(PlayerShotsOnGoalChanged left, PlayerShotsOnGoalChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001BDF RID: 7135 RVA: 0x00048223 File Offset: 0x00046423
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldShotsOnGoal>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewShotsOnGoal>k__BackingField);
	}

	// Token: 0x06001BE0 RID: 7136 RVA: 0x00048263 File Offset: 0x00046463
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerShotsOnGoalChanged && this.Equals((PlayerShotsOnGoalChanged)obj);
	}

	// Token: 0x06001BE1 RID: 7137 RVA: 0x0004827C File Offset: 0x0004647C
	[CompilerGenerated]
	public bool Equals(PlayerShotsOnGoalChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldShotsOnGoal>k__BackingField, other.<OldShotsOnGoal>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewShotsOnGoal>k__BackingField, other.<NewShotsOnGoal>k__BackingField);
	}

	// Token: 0x06001BE2 RID: 7138 RVA: 0x000482D1 File Offset: 0x000464D1
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldShotsOnGoal, out int NewShotsOnGoal)
	{
		Player = this.Player;
		OldShotsOnGoal = this.OldShotsOnGoal;
		NewShotsOnGoal = this.NewShotsOnGoal;
	}
}
