using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000327 RID: 807
public readonly struct PlayerAssistsChanged : IEveryoneEvent, IEquatable<PlayerAssistsChanged>
{
	// Token: 0x06001AC0 RID: 6848 RVA: 0x00046133 File Offset: 0x00044333
	public PlayerAssistsChanged(Player Player, int OldAssists, int NewAssists)
	{
		this.Player = Player;
		this.OldAssists = OldAssists;
		this.NewAssists = NewAssists;
	}

	// Token: 0x17000444 RID: 1092
	// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x0004614A File Offset: 0x0004434A
	// (set) Token: 0x06001AC2 RID: 6850 RVA: 0x00046152 File Offset: 0x00044352
	public Player Player { get; set; }

	// Token: 0x17000445 RID: 1093
	// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x0004615B File Offset: 0x0004435B
	// (set) Token: 0x06001AC4 RID: 6852 RVA: 0x00046163 File Offset: 0x00044363
	public int OldAssists { get; set; }

	// Token: 0x17000446 RID: 1094
	// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x0004616C File Offset: 0x0004436C
	// (set) Token: 0x06001AC6 RID: 6854 RVA: 0x00046174 File Offset: 0x00044374
	public int NewAssists { get; set; }

	// Token: 0x06001AC7 RID: 6855 RVA: 0x00046180 File Offset: 0x00044380
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerAssistsChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001AC8 RID: 6856 RVA: 0x000461CC File Offset: 0x000443CC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldAssists = ");
		builder.Append(this.OldAssists.ToString());
		builder.Append(", NewAssists = ");
		builder.Append(this.NewAssists.ToString());
		return true;
	}

	// Token: 0x06001AC9 RID: 6857 RVA: 0x00046241 File Offset: 0x00044441
	[CompilerGenerated]
	public static bool operator !=(PlayerAssistsChanged left, PlayerAssistsChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001ACA RID: 6858 RVA: 0x0004624D File Offset: 0x0004444D
	[CompilerGenerated]
	public static bool operator ==(PlayerAssistsChanged left, PlayerAssistsChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001ACB RID: 6859 RVA: 0x00046257 File Offset: 0x00044457
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldAssists>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewAssists>k__BackingField);
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x00046297 File Offset: 0x00044497
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerAssistsChanged && this.Equals((PlayerAssistsChanged)obj);
	}

	// Token: 0x06001ACD RID: 6861 RVA: 0x000462B0 File Offset: 0x000444B0
	[CompilerGenerated]
	public bool Equals(PlayerAssistsChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldAssists>k__BackingField, other.<OldAssists>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewAssists>k__BackingField, other.<NewAssists>k__BackingField);
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x00046305 File Offset: 0x00044505
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldAssists, out int NewAssists)
	{
		Player = this.Player;
		OldAssists = this.OldAssists;
		NewAssists = this.NewAssists;
	}
}
