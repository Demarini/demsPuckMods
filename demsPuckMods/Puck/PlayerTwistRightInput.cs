using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000294 RID: 660
public readonly struct PlayerTwistRightInput : IServerEvent, IEquatable<PlayerTwistRightInput>
{
	// Token: 0x06001538 RID: 5432 RVA: 0x0003280A File Offset: 0x00030A0A
	public PlayerTwistRightInput(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000365 RID: 869
	// (get) Token: 0x06001539 RID: 5433 RVA: 0x00032813 File Offset: 0x00030A13
	// (set) Token: 0x0600153A RID: 5434 RVA: 0x0003280A File Offset: 0x00030A0A
	public Player Player { get; set; }

	// Token: 0x0600153B RID: 5435 RVA: 0x0003281C File Offset: 0x00030A1C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerTwistRightInput");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x00032868 File Offset: 0x00030A68
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x00032884 File Offset: 0x00030A84
	[CompilerGenerated]
	public static bool operator !=(PlayerTwistRightInput left, PlayerTwistRightInput right)
	{
		return !(left == right);
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x00032890 File Offset: 0x00030A90
	[CompilerGenerated]
	public static bool operator ==(PlayerTwistRightInput left, PlayerTwistRightInput right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x0003289A File Offset: 0x00030A9A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x000328AC File Offset: 0x00030AAC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerTwistRightInput && this.Equals((PlayerTwistRightInput)obj);
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x000328C4 File Offset: 0x00030AC4
	[CompilerGenerated]
	public bool Equals(PlayerTwistRightInput other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001542 RID: 5442 RVA: 0x000328DC File Offset: 0x00030ADC
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
