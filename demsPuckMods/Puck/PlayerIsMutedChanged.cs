using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000355 RID: 853
public readonly struct PlayerIsMutedChanged : IEveryoneEvent, IEquatable<PlayerIsMutedChanged>
{
	// Token: 0x06001D4E RID: 7502 RVA: 0x0004AEEF File Offset: 0x000490EF
	public PlayerIsMutedChanged(Player Player, bool OldIsMuted, bool NewIsMuted)
	{
		this.Player = Player;
		this.OldIsMuted = OldIsMuted;
		this.NewIsMuted = NewIsMuted;
	}

	// Token: 0x170004BC RID: 1212
	// (get) Token: 0x06001D4F RID: 7503 RVA: 0x0004AF06 File Offset: 0x00049106
	// (set) Token: 0x06001D50 RID: 7504 RVA: 0x0004AF0E File Offset: 0x0004910E
	public Player Player { get; set; }

	// Token: 0x170004BD RID: 1213
	// (get) Token: 0x06001D51 RID: 7505 RVA: 0x0004AF17 File Offset: 0x00049117
	// (set) Token: 0x06001D52 RID: 7506 RVA: 0x0004AF1F File Offset: 0x0004911F
	public bool OldIsMuted { get; set; }

	// Token: 0x170004BE RID: 1214
	// (get) Token: 0x06001D53 RID: 7507 RVA: 0x0004AF28 File Offset: 0x00049128
	// (set) Token: 0x06001D54 RID: 7508 RVA: 0x0004AF30 File Offset: 0x00049130
	public bool NewIsMuted { get; set; }

	// Token: 0x06001D55 RID: 7509 RVA: 0x0004AF3C File Offset: 0x0004913C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerIsMutedChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x0004AF88 File Offset: 0x00049188
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldIsMuted = ");
		builder.Append(this.OldIsMuted.ToString());
		builder.Append(", NewIsMuted = ");
		builder.Append(this.NewIsMuted.ToString());
		return true;
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x0004AFFD File Offset: 0x000491FD
	[CompilerGenerated]
	public static bool operator !=(PlayerIsMutedChanged left, PlayerIsMutedChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x0004B009 File Offset: 0x00049209
	[CompilerGenerated]
	public static bool operator ==(PlayerIsMutedChanged left, PlayerIsMutedChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D59 RID: 7513 RVA: 0x0004B013 File Offset: 0x00049213
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsMuted>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsMuted>k__BackingField);
	}

	// Token: 0x06001D5A RID: 7514 RVA: 0x0004B053 File Offset: 0x00049253
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerIsMutedChanged && this.Equals((PlayerIsMutedChanged)obj);
	}

	// Token: 0x06001D5B RID: 7515 RVA: 0x0004B06C File Offset: 0x0004926C
	[CompilerGenerated]
	public bool Equals(PlayerIsMutedChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsMuted>k__BackingField, other.<OldIsMuted>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsMuted>k__BackingField, other.<NewIsMuted>k__BackingField);
	}

	// Token: 0x06001D5C RID: 7516 RVA: 0x0004B0C1 File Offset: 0x000492C1
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out bool OldIsMuted, out bool NewIsMuted)
	{
		Player = this.Player;
		OldIsMuted = this.OldIsMuted;
		NewIsMuted = this.NewIsMuted;
	}
}
