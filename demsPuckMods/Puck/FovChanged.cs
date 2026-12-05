using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200044C RID: 1100
public readonly struct FovChanged : IEquatable<FovChanged>
{
	// Token: 0x06002620 RID: 9760 RVA: 0x00068AA3 File Offset: 0x00066CA3
	public FovChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005E4 RID: 1508
	// (get) Token: 0x06002621 RID: 9761 RVA: 0x00068AB3 File Offset: 0x00066CB3
	// (set) Token: 0x06002622 RID: 9762 RVA: 0x00068ABB File Offset: 0x00066CBB
	public float OldValue { get; set; }

	// Token: 0x170005E5 RID: 1509
	// (get) Token: 0x06002623 RID: 9763 RVA: 0x00068AC4 File Offset: 0x00066CC4
	// (set) Token: 0x06002624 RID: 9764 RVA: 0x00068ACC File Offset: 0x00066CCC
	public float NewValue { get; set; }

	// Token: 0x06002625 RID: 9765 RVA: 0x00068AD8 File Offset: 0x00066CD8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FovChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002626 RID: 9766 RVA: 0x00068B24 File Offset: 0x00066D24
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002627 RID: 9767 RVA: 0x00068B80 File Offset: 0x00066D80
	[CompilerGenerated]
	public static bool operator !=(FovChanged left, FovChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002628 RID: 9768 RVA: 0x00068B8C File Offset: 0x00066D8C
	[CompilerGenerated]
	public static bool operator ==(FovChanged left, FovChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002629 RID: 9769 RVA: 0x00068B96 File Offset: 0x00066D96
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600262A RID: 9770 RVA: 0x00068BBF File Offset: 0x00066DBF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is FovChanged && this.Equals((FovChanged)obj);
	}

	// Token: 0x0600262B RID: 9771 RVA: 0x00068BD7 File Offset: 0x00066DD7
	[CompilerGenerated]
	public bool Equals(FovChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x0600262C RID: 9772 RVA: 0x00068C09 File Offset: 0x00066E09
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
