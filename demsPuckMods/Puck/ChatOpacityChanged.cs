using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000446 RID: 1094
public readonly struct ChatOpacityChanged : IEquatable<ChatOpacityChanged>
{
	// Token: 0x060025D2 RID: 9682 RVA: 0x000681D3 File Offset: 0x000663D3
	public ChatOpacityChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005D8 RID: 1496
	// (get) Token: 0x060025D3 RID: 9683 RVA: 0x000681E3 File Offset: 0x000663E3
	// (set) Token: 0x060025D4 RID: 9684 RVA: 0x000681EB File Offset: 0x000663EB
	public float OldValue { get; set; }

	// Token: 0x170005D9 RID: 1497
	// (get) Token: 0x060025D5 RID: 9685 RVA: 0x000681F4 File Offset: 0x000663F4
	// (set) Token: 0x060025D6 RID: 9686 RVA: 0x000681FC File Offset: 0x000663FC
	public float NewValue { get; set; }

	// Token: 0x060025D7 RID: 9687 RVA: 0x00068208 File Offset: 0x00066408
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatOpacityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060025D8 RID: 9688 RVA: 0x00068254 File Offset: 0x00066454
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060025D9 RID: 9689 RVA: 0x000682B0 File Offset: 0x000664B0
	[CompilerGenerated]
	public static bool operator !=(ChatOpacityChanged left, ChatOpacityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060025DA RID: 9690 RVA: 0x000682BC File Offset: 0x000664BC
	[CompilerGenerated]
	public static bool operator ==(ChatOpacityChanged left, ChatOpacityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060025DB RID: 9691 RVA: 0x000682C6 File Offset: 0x000664C6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060025DC RID: 9692 RVA: 0x000682EF File Offset: 0x000664EF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ChatOpacityChanged && this.Equals((ChatOpacityChanged)obj);
	}

	// Token: 0x060025DD RID: 9693 RVA: 0x00068307 File Offset: 0x00066507
	[CompilerGenerated]
	public bool Equals(ChatOpacityChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060025DE RID: 9694 RVA: 0x00068339 File Offset: 0x00066539
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
