using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000335 RID: 821
public readonly struct PlayerPingChanged : IEveryoneEvent, IEquatable<PlayerPingChanged>
{
	// Token: 0x06001B82 RID: 7042 RVA: 0x000477D3 File Offset: 0x000459D3
	public PlayerPingChanged(Player Player, ulong OldPing, ulong NewPing)
	{
		this.Player = Player;
		this.OldPing = OldPing;
		this.NewPing = NewPing;
	}

	// Token: 0x17000466 RID: 1126
	// (get) Token: 0x06001B83 RID: 7043 RVA: 0x000477EA File Offset: 0x000459EA
	// (set) Token: 0x06001B84 RID: 7044 RVA: 0x000477F2 File Offset: 0x000459F2
	public Player Player { get; set; }

	// Token: 0x17000467 RID: 1127
	// (get) Token: 0x06001B85 RID: 7045 RVA: 0x000477FB File Offset: 0x000459FB
	// (set) Token: 0x06001B86 RID: 7046 RVA: 0x00047803 File Offset: 0x00045A03
	public ulong OldPing { get; set; }

	// Token: 0x17000468 RID: 1128
	// (get) Token: 0x06001B87 RID: 7047 RVA: 0x0004780C File Offset: 0x00045A0C
	// (set) Token: 0x06001B88 RID: 7048 RVA: 0x00047814 File Offset: 0x00045A14
	public ulong NewPing { get; set; }

	// Token: 0x06001B89 RID: 7049 RVA: 0x00047820 File Offset: 0x00045A20
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B8A RID: 7050 RVA: 0x0004786C File Offset: 0x00045A6C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldPing = ");
		builder.Append(this.OldPing.ToString());
		builder.Append(", NewPing = ");
		builder.Append(this.NewPing.ToString());
		return true;
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x000478E1 File Offset: 0x00045AE1
	[CompilerGenerated]
	public static bool operator !=(PlayerPingChanged left, PlayerPingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B8C RID: 7052 RVA: 0x000478ED File Offset: 0x00045AED
	[CompilerGenerated]
	public static bool operator ==(PlayerPingChanged left, PlayerPingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B8D RID: 7053 RVA: 0x000478F7 File Offset: 0x00045AF7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<ulong>.Default.GetHashCode(this.<OldPing>k__BackingField)) * -1521134295 + EqualityComparer<ulong>.Default.GetHashCode(this.<NewPing>k__BackingField);
	}

	// Token: 0x06001B8E RID: 7054 RVA: 0x00047937 File Offset: 0x00045B37
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPingChanged && this.Equals((PlayerPingChanged)obj);
	}

	// Token: 0x06001B8F RID: 7055 RVA: 0x00047950 File Offset: 0x00045B50
	[CompilerGenerated]
	public bool Equals(PlayerPingChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<ulong>.Default.Equals(this.<OldPing>k__BackingField, other.<OldPing>k__BackingField) && EqualityComparer<ulong>.Default.Equals(this.<NewPing>k__BackingField, other.<NewPing>k__BackingField);
	}

	// Token: 0x06001B90 RID: 7056 RVA: 0x000479A5 File Offset: 0x00045BA5
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out ulong OldPing, out ulong NewPing)
	{
		Player = this.Player;
		OldPing = this.OldPing;
		NewPing = this.NewPing;
	}
}
