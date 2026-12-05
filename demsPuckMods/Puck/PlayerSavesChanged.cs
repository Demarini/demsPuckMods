using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200033A RID: 826
public readonly struct PlayerSavesChanged : IEveryoneEvent, IEquatable<PlayerSavesChanged>
{
	// Token: 0x06001BC5 RID: 7109 RVA: 0x00047F16 File Offset: 0x00046116
	public PlayerSavesChanged(Player Player, int OldSaves, int NewSaves)
	{
		this.Player = Player;
		this.OldSaves = OldSaves;
		this.NewSaves = NewSaves;
	}

	// Token: 0x17000471 RID: 1137
	// (get) Token: 0x06001BC6 RID: 7110 RVA: 0x00047F2D File Offset: 0x0004612D
	// (set) Token: 0x06001BC7 RID: 7111 RVA: 0x00047F35 File Offset: 0x00046135
	public Player Player { get; set; }

	// Token: 0x17000472 RID: 1138
	// (get) Token: 0x06001BC8 RID: 7112 RVA: 0x00047F3E File Offset: 0x0004613E
	// (set) Token: 0x06001BC9 RID: 7113 RVA: 0x00047F46 File Offset: 0x00046146
	public int OldSaves { get; set; }

	// Token: 0x17000473 RID: 1139
	// (get) Token: 0x06001BCA RID: 7114 RVA: 0x00047F4F File Offset: 0x0004614F
	// (set) Token: 0x06001BCB RID: 7115 RVA: 0x00047F57 File Offset: 0x00046157
	public int NewSaves { get; set; }

	// Token: 0x06001BCC RID: 7116 RVA: 0x00047F60 File Offset: 0x00046160
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSavesChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001BCD RID: 7117 RVA: 0x00047FAC File Offset: 0x000461AC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldSaves = ");
		builder.Append(this.OldSaves.ToString());
		builder.Append(", NewSaves = ");
		builder.Append(this.NewSaves.ToString());
		return true;
	}

	// Token: 0x06001BCE RID: 7118 RVA: 0x00048021 File Offset: 0x00046221
	[CompilerGenerated]
	public static bool operator !=(PlayerSavesChanged left, PlayerSavesChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001BCF RID: 7119 RVA: 0x0004802D File Offset: 0x0004622D
	[CompilerGenerated]
	public static bool operator ==(PlayerSavesChanged left, PlayerSavesChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001BD0 RID: 7120 RVA: 0x00048037 File Offset: 0x00046237
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldSaves>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewSaves>k__BackingField);
	}

	// Token: 0x06001BD1 RID: 7121 RVA: 0x00048077 File Offset: 0x00046277
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerSavesChanged && this.Equals((PlayerSavesChanged)obj);
	}

	// Token: 0x06001BD2 RID: 7122 RVA: 0x00048090 File Offset: 0x00046290
	[CompilerGenerated]
	public bool Equals(PlayerSavesChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldSaves>k__BackingField, other.<OldSaves>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewSaves>k__BackingField, other.<NewSaves>k__BackingField);
	}

	// Token: 0x06001BD3 RID: 7123 RVA: 0x000480E5 File Offset: 0x000462E5
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldSaves, out int NewSaves)
	{
		Player = this.Player;
		OldSaves = this.OldSaves;
		NewSaves = this.NewSaves;
	}
}
