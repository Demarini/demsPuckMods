using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x0200053D RID: 1341
public readonly struct PlayerVoiceStarted : IEveryoneEvent, IEquatable<PlayerVoiceStarted>
{
	// Token: 0x06003058 RID: 12376 RVA: 0x0007E450 File Offset: 0x0007C650
	public PlayerVoiceStarted(Player Player, AudioClip AudioClip)
	{
		this.Player = Player;
		this.AudioClip = AudioClip;
	}

	// Token: 0x1700075E RID: 1886
	// (get) Token: 0x06003059 RID: 12377 RVA: 0x0007E460 File Offset: 0x0007C660
	// (set) Token: 0x0600305A RID: 12378 RVA: 0x0007E468 File Offset: 0x0007C668
	public Player Player { get; set; }

	// Token: 0x1700075F RID: 1887
	// (get) Token: 0x0600305B RID: 12379 RVA: 0x0007E471 File Offset: 0x0007C671
	// (set) Token: 0x0600305C RID: 12380 RVA: 0x0007E479 File Offset: 0x0007C679
	public AudioClip AudioClip { get; set; }

	// Token: 0x0600305D RID: 12381 RVA: 0x0007E484 File Offset: 0x0007C684
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerVoiceStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600305E RID: 12382 RVA: 0x0007E4D0 File Offset: 0x0007C6D0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", AudioClip = ");
		builder.Append(this.AudioClip);
		return true;
	}

	// Token: 0x0600305F RID: 12383 RVA: 0x0007E505 File Offset: 0x0007C705
	[CompilerGenerated]
	public static bool operator !=(PlayerVoiceStarted left, PlayerVoiceStarted right)
	{
		return !(left == right);
	}

	// Token: 0x06003060 RID: 12384 RVA: 0x0007E511 File Offset: 0x0007C711
	[CompilerGenerated]
	public static bool operator ==(PlayerVoiceStarted left, PlayerVoiceStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x06003061 RID: 12385 RVA: 0x0007E51B File Offset: 0x0007C71B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<AudioClip>.Default.GetHashCode(this.<AudioClip>k__BackingField);
	}

	// Token: 0x06003062 RID: 12386 RVA: 0x0007E544 File Offset: 0x0007C744
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerVoiceStarted && this.Equals((PlayerVoiceStarted)obj);
	}

	// Token: 0x06003063 RID: 12387 RVA: 0x0007E55C File Offset: 0x0007C75C
	[CompilerGenerated]
	public bool Equals(PlayerVoiceStarted other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<AudioClip>.Default.Equals(this.<AudioClip>k__BackingField, other.<AudioClip>k__BackingField);
	}

	// Token: 0x06003064 RID: 12388 RVA: 0x0007E58E File Offset: 0x0007C78E
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out AudioClip AudioClip)
	{
		Player = this.Player;
		AudioClip = this.AudioClip;
	}
}
