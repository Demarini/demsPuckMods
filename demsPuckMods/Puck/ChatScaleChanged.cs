using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000447 RID: 1095
public readonly struct ChatScaleChanged : IEquatable<ChatScaleChanged>
{
	// Token: 0x060025DF RID: 9695 RVA: 0x0006834B File Offset: 0x0006654B
	public ChatScaleChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005DA RID: 1498
	// (get) Token: 0x060025E0 RID: 9696 RVA: 0x0006835B File Offset: 0x0006655B
	// (set) Token: 0x060025E1 RID: 9697 RVA: 0x00068363 File Offset: 0x00066563
	public float OldValue { get; set; }

	// Token: 0x170005DB RID: 1499
	// (get) Token: 0x060025E2 RID: 9698 RVA: 0x0006836C File Offset: 0x0006656C
	// (set) Token: 0x060025E3 RID: 9699 RVA: 0x00068374 File Offset: 0x00066574
	public float NewValue { get; set; }

	// Token: 0x060025E4 RID: 9700 RVA: 0x00068380 File Offset: 0x00066580
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatScaleChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060025E5 RID: 9701 RVA: 0x000683CC File Offset: 0x000665CC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060025E6 RID: 9702 RVA: 0x00068428 File Offset: 0x00066628
	[CompilerGenerated]
	public static bool operator !=(ChatScaleChanged left, ChatScaleChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060025E7 RID: 9703 RVA: 0x00068434 File Offset: 0x00066634
	[CompilerGenerated]
	public static bool operator ==(ChatScaleChanged left, ChatScaleChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060025E8 RID: 9704 RVA: 0x0006843E File Offset: 0x0006663E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060025E9 RID: 9705 RVA: 0x00068467 File Offset: 0x00066667
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ChatScaleChanged && this.Equals((ChatScaleChanged)obj);
	}

	// Token: 0x060025EA RID: 9706 RVA: 0x0006847F File Offset: 0x0006667F
	[CompilerGenerated]
	public bool Equals(ChatScaleChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060025EB RID: 9707 RVA: 0x000684B1 File Offset: 0x000666B1
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
