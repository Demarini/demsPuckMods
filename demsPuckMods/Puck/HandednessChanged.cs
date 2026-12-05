using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000452 RID: 1106
public readonly struct HandednessChanged : IEquatable<HandednessChanged>
{
	// Token: 0x0600266E RID: 9838 RVA: 0x00069373 File Offset: 0x00067573
	public HandednessChanged(PlayerHandedness OldValue, PlayerHandedness NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005F0 RID: 1520
	// (get) Token: 0x0600266F RID: 9839 RVA: 0x00069383 File Offset: 0x00067583
	// (set) Token: 0x06002670 RID: 9840 RVA: 0x0006938B File Offset: 0x0006758B
	public PlayerHandedness OldValue { get; set; }

	// Token: 0x170005F1 RID: 1521
	// (get) Token: 0x06002671 RID: 9841 RVA: 0x00069394 File Offset: 0x00067594
	// (set) Token: 0x06002672 RID: 9842 RVA: 0x0006939C File Offset: 0x0006759C
	public PlayerHandedness NewValue { get; set; }

	// Token: 0x06002673 RID: 9843 RVA: 0x000693A8 File Offset: 0x000675A8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HandednessChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002674 RID: 9844 RVA: 0x000693F4 File Offset: 0x000675F4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002675 RID: 9845 RVA: 0x00069450 File Offset: 0x00067650
	[CompilerGenerated]
	public static bool operator !=(HandednessChanged left, HandednessChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002676 RID: 9846 RVA: 0x0006945C File Offset: 0x0006765C
	[CompilerGenerated]
	public static bool operator ==(HandednessChanged left, HandednessChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002677 RID: 9847 RVA: 0x00069466 File Offset: 0x00067666
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerHandedness>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<PlayerHandedness>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002678 RID: 9848 RVA: 0x0006948F File Offset: 0x0006768F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is HandednessChanged && this.Equals((HandednessChanged)obj);
	}

	// Token: 0x06002679 RID: 9849 RVA: 0x000694A7 File Offset: 0x000676A7
	[CompilerGenerated]
	public bool Equals(HandednessChanged other)
	{
		return EqualityComparer<PlayerHandedness>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<PlayerHandedness>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x0600267A RID: 9850 RVA: 0x000694D9 File Offset: 0x000676D9
	[CompilerGenerated]
	public void Deconstruct(out PlayerHandedness OldValue, out PlayerHandedness NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
