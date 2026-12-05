using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000332 RID: 818
public readonly struct PlayerMmrChanged : IEveryoneEvent, IEquatable<PlayerMmrChanged>
{
	// Token: 0x06001B55 RID: 6997 RVA: 0x0004720F File Offset: 0x0004540F
	public PlayerMmrChanged(Player Player, int OldMmr, int NewMmr)
	{
		this.Player = Player;
		this.OldMmr = OldMmr;
		this.NewMmr = NewMmr;
	}

	// Token: 0x1700045D RID: 1117
	// (get) Token: 0x06001B56 RID: 6998 RVA: 0x00047226 File Offset: 0x00045426
	// (set) Token: 0x06001B57 RID: 6999 RVA: 0x0004722E File Offset: 0x0004542E
	public Player Player { get; set; }

	// Token: 0x1700045E RID: 1118
	// (get) Token: 0x06001B58 RID: 7000 RVA: 0x00047237 File Offset: 0x00045437
	// (set) Token: 0x06001B59 RID: 7001 RVA: 0x0004723F File Offset: 0x0004543F
	public int OldMmr { get; set; }

	// Token: 0x1700045F RID: 1119
	// (get) Token: 0x06001B5A RID: 7002 RVA: 0x00047248 File Offset: 0x00045448
	// (set) Token: 0x06001B5B RID: 7003 RVA: 0x00047250 File Offset: 0x00045450
	public int NewMmr { get; set; }

	// Token: 0x06001B5C RID: 7004 RVA: 0x0004725C File Offset: 0x0004545C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerMmrChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B5D RID: 7005 RVA: 0x000472A8 File Offset: 0x000454A8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldMmr = ");
		builder.Append(this.OldMmr.ToString());
		builder.Append(", NewMmr = ");
		builder.Append(this.NewMmr.ToString());
		return true;
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x0004731D File Offset: 0x0004551D
	[CompilerGenerated]
	public static bool operator !=(PlayerMmrChanged left, PlayerMmrChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x00047329 File Offset: 0x00045529
	[CompilerGenerated]
	public static bool operator ==(PlayerMmrChanged left, PlayerMmrChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x00047333 File Offset: 0x00045533
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldMmr>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewMmr>k__BackingField);
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x00047373 File Offset: 0x00045573
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerMmrChanged && this.Equals((PlayerMmrChanged)obj);
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x0004738C File Offset: 0x0004558C
	[CompilerGenerated]
	public bool Equals(PlayerMmrChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldMmr>k__BackingField, other.<OldMmr>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewMmr>k__BackingField, other.<NewMmr>k__BackingField);
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x000473E1 File Offset: 0x000455E1
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldMmr, out int NewMmr)
	{
		Player = this.Player;
		OldMmr = this.OldMmr;
		NewMmr = this.NewMmr;
	}
}
