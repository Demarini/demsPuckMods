using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000467 RID: 1127
public readonly struct PlayerUsernamesFadeThresholdChanged : IEquatable<PlayerUsernamesFadeThresholdChanged>
{
	// Token: 0x06002787 RID: 10119 RVA: 0x0006B453 File Offset: 0x00069653
	public PlayerUsernamesFadeThresholdChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700061E RID: 1566
	// (get) Token: 0x06002788 RID: 10120 RVA: 0x0006B463 File Offset: 0x00069663
	// (set) Token: 0x06002789 RID: 10121 RVA: 0x0006B46B File Offset: 0x0006966B
	public float OldValue { get; set; }

	// Token: 0x1700061F RID: 1567
	// (get) Token: 0x0600278A RID: 10122 RVA: 0x0006B474 File Offset: 0x00069674
	// (set) Token: 0x0600278B RID: 10123 RVA: 0x0006B47C File Offset: 0x0006967C
	public float NewValue { get; set; }

	// Token: 0x0600278C RID: 10124 RVA: 0x0006B488 File Offset: 0x00069688
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerUsernamesFadeThresholdChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600278D RID: 10125 RVA: 0x0006B4D4 File Offset: 0x000696D4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600278E RID: 10126 RVA: 0x0006B530 File Offset: 0x00069730
	[CompilerGenerated]
	public static bool operator !=(PlayerUsernamesFadeThresholdChanged left, PlayerUsernamesFadeThresholdChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600278F RID: 10127 RVA: 0x0006B53C File Offset: 0x0006973C
	[CompilerGenerated]
	public static bool operator ==(PlayerUsernamesFadeThresholdChanged left, PlayerUsernamesFadeThresholdChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002790 RID: 10128 RVA: 0x0006B546 File Offset: 0x00069746
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002791 RID: 10129 RVA: 0x0006B56F File Offset: 0x0006976F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerUsernamesFadeThresholdChanged && this.Equals((PlayerUsernamesFadeThresholdChanged)obj);
	}

	// Token: 0x06002792 RID: 10130 RVA: 0x0006B587 File Offset: 0x00069787
	[CompilerGenerated]
	public bool Equals(PlayerUsernamesFadeThresholdChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002793 RID: 10131 RVA: 0x0006B5B9 File Offset: 0x000697B9
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
