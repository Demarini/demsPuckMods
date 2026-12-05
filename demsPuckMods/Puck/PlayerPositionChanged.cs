using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000336 RID: 822
public readonly struct PlayerPositionChanged : IEveryoneEvent, IEquatable<PlayerPositionChanged>
{
	// Token: 0x06001B91 RID: 7057 RVA: 0x000479BF File Offset: 0x00045BBF
	public PlayerPositionChanged(Player Player, PlayerPosition OldPlayerPosition, PlayerPosition NewPlayerPosition)
	{
		this.Player = Player;
		this.OldPlayerPosition = OldPlayerPosition;
		this.NewPlayerPosition = NewPlayerPosition;
	}

	// Token: 0x17000469 RID: 1129
	// (get) Token: 0x06001B92 RID: 7058 RVA: 0x000479D6 File Offset: 0x00045BD6
	// (set) Token: 0x06001B93 RID: 7059 RVA: 0x000479DE File Offset: 0x00045BDE
	public Player Player { get; set; }

	// Token: 0x1700046A RID: 1130
	// (get) Token: 0x06001B94 RID: 7060 RVA: 0x000479E7 File Offset: 0x00045BE7
	// (set) Token: 0x06001B95 RID: 7061 RVA: 0x000479EF File Offset: 0x00045BEF
	public PlayerPosition OldPlayerPosition { get; set; }

	// Token: 0x1700046B RID: 1131
	// (get) Token: 0x06001B96 RID: 7062 RVA: 0x000479F8 File Offset: 0x00045BF8
	// (set) Token: 0x06001B97 RID: 7063 RVA: 0x00047A00 File Offset: 0x00045C00
	public PlayerPosition NewPlayerPosition { get; set; }

	// Token: 0x06001B98 RID: 7064 RVA: 0x00047A0C File Offset: 0x00045C0C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPositionChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B99 RID: 7065 RVA: 0x00047A58 File Offset: 0x00045C58
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldPlayerPosition = ");
		builder.Append(this.OldPlayerPosition);
		builder.Append(", NewPlayerPosition = ");
		builder.Append(this.NewPlayerPosition);
		return true;
	}

	// Token: 0x06001B9A RID: 7066 RVA: 0x00047AB1 File Offset: 0x00045CB1
	[CompilerGenerated]
	public static bool operator !=(PlayerPositionChanged left, PlayerPositionChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B9B RID: 7067 RVA: 0x00047ABD File Offset: 0x00045CBD
	[CompilerGenerated]
	public static bool operator ==(PlayerPositionChanged left, PlayerPositionChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B9C RID: 7068 RVA: 0x00047AC7 File Offset: 0x00045CC7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PlayerPosition>.Default.GetHashCode(this.<OldPlayerPosition>k__BackingField)) * -1521134295 + EqualityComparer<PlayerPosition>.Default.GetHashCode(this.<NewPlayerPosition>k__BackingField);
	}

	// Token: 0x06001B9D RID: 7069 RVA: 0x00047B07 File Offset: 0x00045D07
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPositionChanged && this.Equals((PlayerPositionChanged)obj);
	}

	// Token: 0x06001B9E RID: 7070 RVA: 0x00047B20 File Offset: 0x00045D20
	[CompilerGenerated]
	public bool Equals(PlayerPositionChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PlayerPosition>.Default.Equals(this.<OldPlayerPosition>k__BackingField, other.<OldPlayerPosition>k__BackingField) && EqualityComparer<PlayerPosition>.Default.Equals(this.<NewPlayerPosition>k__BackingField, other.<NewPlayerPosition>k__BackingField);
	}

	// Token: 0x06001B9F RID: 7071 RVA: 0x00047B75 File Offset: 0x00045D75
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PlayerPosition OldPlayerPosition, out PlayerPosition NewPlayerPosition)
	{
		Player = this.Player;
		OldPlayerPosition = this.OldPlayerPosition;
		NewPlayerPosition = this.NewPlayerPosition;
	}
}
