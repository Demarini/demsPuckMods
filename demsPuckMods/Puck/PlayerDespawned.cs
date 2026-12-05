using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200032D RID: 813
public readonly struct PlayerDespawned : IEveryoneEvent, IEquatable<PlayerDespawned>
{
	// Token: 0x06001B0E RID: 6926 RVA: 0x0004697F File Offset: 0x00044B7F
	public PlayerDespawned(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000450 RID: 1104
	// (get) Token: 0x06001B0F RID: 6927 RVA: 0x00046988 File Offset: 0x00044B88
	// (set) Token: 0x06001B10 RID: 6928 RVA: 0x0004697F File Offset: 0x00044B7F
	public Player Player { get; set; }

	// Token: 0x06001B11 RID: 6929 RVA: 0x00046990 File Offset: 0x00044B90
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B12 RID: 6930 RVA: 0x000469DC File Offset: 0x00044BDC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06001B13 RID: 6931 RVA: 0x000469F8 File Offset: 0x00044BF8
	[CompilerGenerated]
	public static bool operator !=(PlayerDespawned left, PlayerDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001B14 RID: 6932 RVA: 0x00046A04 File Offset: 0x00044C04
	[CompilerGenerated]
	public static bool operator ==(PlayerDespawned left, PlayerDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B15 RID: 6933 RVA: 0x00046A0E File Offset: 0x00044C0E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06001B16 RID: 6934 RVA: 0x00046A20 File Offset: 0x00044C20
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerDespawned && this.Equals((PlayerDespawned)obj);
	}

	// Token: 0x06001B17 RID: 6935 RVA: 0x00046A38 File Offset: 0x00044C38
	[CompilerGenerated]
	public bool Equals(PlayerDespawned other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001B18 RID: 6936 RVA: 0x00046A50 File Offset: 0x00044C50
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
