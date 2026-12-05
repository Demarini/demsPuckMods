using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000292 RID: 658
public readonly struct PlayerJumpInput : IServerEvent, IEquatable<PlayerJumpInput>
{
	// Token: 0x06001522 RID: 5410 RVA: 0x00032652 File Offset: 0x00030852
	public PlayerJumpInput(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000363 RID: 867
	// (get) Token: 0x06001523 RID: 5411 RVA: 0x0003265B File Offset: 0x0003085B
	// (set) Token: 0x06001524 RID: 5412 RVA: 0x00032652 File Offset: 0x00030852
	public Player Player { get; set; }

	// Token: 0x06001525 RID: 5413 RVA: 0x00032664 File Offset: 0x00030864
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerJumpInput");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x000326B0 File Offset: 0x000308B0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x000326CC File Offset: 0x000308CC
	[CompilerGenerated]
	public static bool operator !=(PlayerJumpInput left, PlayerJumpInput right)
	{
		return !(left == right);
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x000326D8 File Offset: 0x000308D8
	[CompilerGenerated]
	public static bool operator ==(PlayerJumpInput left, PlayerJumpInput right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x000326E2 File Offset: 0x000308E2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x000326F4 File Offset: 0x000308F4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerJumpInput && this.Equals((PlayerJumpInput)obj);
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x0003270C File Offset: 0x0003090C
	[CompilerGenerated]
	public bool Equals(PlayerJumpInput other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x00032724 File Offset: 0x00030924
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
