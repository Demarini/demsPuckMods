using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000293 RID: 659
public readonly struct PlayerTwistLeftInput : IServerEvent, IEquatable<PlayerTwistLeftInput>
{
	// Token: 0x0600152D RID: 5421 RVA: 0x0003272E File Offset: 0x0003092E
	public PlayerTwistLeftInput(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000364 RID: 868
	// (get) Token: 0x0600152E RID: 5422 RVA: 0x00032737 File Offset: 0x00030937
	// (set) Token: 0x0600152F RID: 5423 RVA: 0x0003272E File Offset: 0x0003092E
	public Player Player { get; set; }

	// Token: 0x06001530 RID: 5424 RVA: 0x00032740 File Offset: 0x00030940
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerTwistLeftInput");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x0003278C File Offset: 0x0003098C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x000327A8 File Offset: 0x000309A8
	[CompilerGenerated]
	public static bool operator !=(PlayerTwistLeftInput left, PlayerTwistLeftInput right)
	{
		return !(left == right);
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x000327B4 File Offset: 0x000309B4
	[CompilerGenerated]
	public static bool operator ==(PlayerTwistLeftInput left, PlayerTwistLeftInput right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x000327BE File Offset: 0x000309BE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x000327D0 File Offset: 0x000309D0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerTwistLeftInput && this.Equals((PlayerTwistLeftInput)obj);
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x000327E8 File Offset: 0x000309E8
	[CompilerGenerated]
	public bool Equals(PlayerTwistLeftInput other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x00032800 File Offset: 0x00030A00
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
