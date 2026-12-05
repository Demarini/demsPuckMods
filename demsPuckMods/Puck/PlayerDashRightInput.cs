using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000291 RID: 657
public readonly struct PlayerDashRightInput : IServerEvent, IEquatable<PlayerDashRightInput>
{
	// Token: 0x06001517 RID: 5399 RVA: 0x00032576 File Offset: 0x00030776
	public PlayerDashRightInput(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x06001518 RID: 5400 RVA: 0x0003257F File Offset: 0x0003077F
	// (set) Token: 0x06001519 RID: 5401 RVA: 0x00032576 File Offset: 0x00030776
	public Player Player { get; set; }

	// Token: 0x0600151A RID: 5402 RVA: 0x00032588 File Offset: 0x00030788
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerDashRightInput");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x000325D4 File Offset: 0x000307D4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x000325F0 File Offset: 0x000307F0
	[CompilerGenerated]
	public static bool operator !=(PlayerDashRightInput left, PlayerDashRightInput right)
	{
		return !(left == right);
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x000325FC File Offset: 0x000307FC
	[CompilerGenerated]
	public static bool operator ==(PlayerDashRightInput left, PlayerDashRightInput right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x00032606 File Offset: 0x00030806
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x00032618 File Offset: 0x00030818
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerDashRightInput && this.Equals((PlayerDashRightInput)obj);
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x00032630 File Offset: 0x00030830
	[CompilerGenerated]
	public bool Equals(PlayerDashRightInput other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x00032648 File Offset: 0x00030848
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
