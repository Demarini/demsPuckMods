using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000290 RID: 656
public readonly struct PlayerDashLeftInput : IServerEvent, IEquatable<PlayerDashLeftInput>
{
	// Token: 0x0600150C RID: 5388 RVA: 0x00032499 File Offset: 0x00030699
	public PlayerDashLeftInput(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x0600150D RID: 5389 RVA: 0x000324A2 File Offset: 0x000306A2
	// (set) Token: 0x0600150E RID: 5390 RVA: 0x00032499 File Offset: 0x00030699
	public Player Player { get; set; }

	// Token: 0x0600150F RID: 5391 RVA: 0x000324AC File Offset: 0x000306AC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerDashLeftInput");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x000324F8 File Offset: 0x000306F8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x00032514 File Offset: 0x00030714
	[CompilerGenerated]
	public static bool operator !=(PlayerDashLeftInput left, PlayerDashLeftInput right)
	{
		return !(left == right);
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x00032520 File Offset: 0x00030720
	[CompilerGenerated]
	public static bool operator ==(PlayerDashLeftInput left, PlayerDashLeftInput right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x0003252A File Offset: 0x0003072A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06001514 RID: 5396 RVA: 0x0003253C File Offset: 0x0003073C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerDashLeftInput && this.Equals((PlayerDashLeftInput)obj);
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x00032554 File Offset: 0x00030754
	[CompilerGenerated]
	public bool Equals(PlayerDashLeftInput other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x0003256C File Offset: 0x0003076C
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
