using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200053E RID: 1342
public readonly struct PlayerVoiceStopped : IEveryoneEvent, IEquatable<PlayerVoiceStopped>
{
	// Token: 0x06003065 RID: 12389 RVA: 0x0007E5A0 File Offset: 0x0007C7A0
	public PlayerVoiceStopped(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000760 RID: 1888
	// (get) Token: 0x06003066 RID: 12390 RVA: 0x0007E5A9 File Offset: 0x0007C7A9
	// (set) Token: 0x06003067 RID: 12391 RVA: 0x0007E5A0 File Offset: 0x0007C7A0
	public Player Player { get; set; }

	// Token: 0x06003068 RID: 12392 RVA: 0x0007E5B4 File Offset: 0x0007C7B4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerVoiceStopped");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06003069 RID: 12393 RVA: 0x0007E600 File Offset: 0x0007C800
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x0600306A RID: 12394 RVA: 0x0007E61C File Offset: 0x0007C81C
	[CompilerGenerated]
	public static bool operator !=(PlayerVoiceStopped left, PlayerVoiceStopped right)
	{
		return !(left == right);
	}

	// Token: 0x0600306B RID: 12395 RVA: 0x0007E628 File Offset: 0x0007C828
	[CompilerGenerated]
	public static bool operator ==(PlayerVoiceStopped left, PlayerVoiceStopped right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600306C RID: 12396 RVA: 0x0007E632 File Offset: 0x0007C832
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x0600306D RID: 12397 RVA: 0x0007E644 File Offset: 0x0007C844
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerVoiceStopped && this.Equals((PlayerVoiceStopped)obj);
	}

	// Token: 0x0600306E RID: 12398 RVA: 0x0007E65C File Offset: 0x0007C85C
	[CompilerGenerated]
	public bool Equals(PlayerVoiceStopped other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x0600306F RID: 12399 RVA: 0x0007E674 File Offset: 0x0007C874
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
