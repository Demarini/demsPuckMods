using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000337 RID: 823
public readonly struct PlayerPositionClaimedByPlayerChanged : IEveryoneEvent, IEquatable<PlayerPositionClaimedByPlayerChanged>
{
	// Token: 0x06001BA0 RID: 7072 RVA: 0x00047B8F File Offset: 0x00045D8F
	public PlayerPositionClaimedByPlayerChanged(PlayerPosition PlayerPosition, Player OldClaimedByPlayer, Player NewClaimedByPlayer)
	{
		this.PlayerPosition = PlayerPosition;
		this.OldClaimedByPlayer = OldClaimedByPlayer;
		this.NewClaimedByPlayer = NewClaimedByPlayer;
	}

	// Token: 0x1700046C RID: 1132
	// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x00047BA6 File Offset: 0x00045DA6
	// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x00047BAE File Offset: 0x00045DAE
	public PlayerPosition PlayerPosition { get; set; }

	// Token: 0x1700046D RID: 1133
	// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x00047BB7 File Offset: 0x00045DB7
	// (set) Token: 0x06001BA4 RID: 7076 RVA: 0x00047BBF File Offset: 0x00045DBF
	public Player OldClaimedByPlayer { get; set; }

	// Token: 0x1700046E RID: 1134
	// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x00047BC8 File Offset: 0x00045DC8
	// (set) Token: 0x06001BA6 RID: 7078 RVA: 0x00047BD0 File Offset: 0x00045DD0
	public Player NewClaimedByPlayer { get; set; }

	// Token: 0x06001BA7 RID: 7079 RVA: 0x00047BDC File Offset: 0x00045DDC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPositionClaimedByPlayerChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001BA8 RID: 7080 RVA: 0x00047C28 File Offset: 0x00045E28
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerPosition = ");
		builder.Append(this.PlayerPosition);
		builder.Append(", OldClaimedByPlayer = ");
		builder.Append(this.OldClaimedByPlayer);
		builder.Append(", NewClaimedByPlayer = ");
		builder.Append(this.NewClaimedByPlayer);
		return true;
	}

	// Token: 0x06001BA9 RID: 7081 RVA: 0x00047C81 File Offset: 0x00045E81
	[CompilerGenerated]
	public static bool operator !=(PlayerPositionClaimedByPlayerChanged left, PlayerPositionClaimedByPlayerChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001BAA RID: 7082 RVA: 0x00047C8D File Offset: 0x00045E8D
	[CompilerGenerated]
	public static bool operator ==(PlayerPositionClaimedByPlayerChanged left, PlayerPositionClaimedByPlayerChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x00047C97 File Offset: 0x00045E97
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerPosition>.Default.GetHashCode(this.<PlayerPosition>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<OldClaimedByPlayer>k__BackingField)) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<NewClaimedByPlayer>k__BackingField);
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x00047CD7 File Offset: 0x00045ED7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPositionClaimedByPlayerChanged && this.Equals((PlayerPositionClaimedByPlayerChanged)obj);
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x00047CF0 File Offset: 0x00045EF0
	[CompilerGenerated]
	public bool Equals(PlayerPositionClaimedByPlayerChanged other)
	{
		return EqualityComparer<PlayerPosition>.Default.Equals(this.<PlayerPosition>k__BackingField, other.<PlayerPosition>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<OldClaimedByPlayer>k__BackingField, other.<OldClaimedByPlayer>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<NewClaimedByPlayer>k__BackingField, other.<NewClaimedByPlayer>k__BackingField);
	}

	// Token: 0x06001BAE RID: 7086 RVA: 0x00047D45 File Offset: 0x00045F45
	[CompilerGenerated]
	public void Deconstruct(out PlayerPosition PlayerPosition, out Player OldClaimedByPlayer, out Player NewClaimedByPlayer)
	{
		PlayerPosition = this.PlayerPosition;
		OldClaimedByPlayer = this.OldClaimedByPlayer;
		NewClaimedByPlayer = this.NewClaimedByPlayer;
	}
}
