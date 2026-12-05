using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200045A RID: 1114
public readonly struct HorizontalStickSensitivityChanged : IEquatable<HorizontalStickSensitivityChanged>
{
	// Token: 0x060026DA RID: 9946 RVA: 0x0006A037 File Offset: 0x00068237
	public HorizontalStickSensitivityChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000602 RID: 1538
	// (get) Token: 0x060026DB RID: 9947 RVA: 0x0006A047 File Offset: 0x00068247
	// (set) Token: 0x060026DC RID: 9948 RVA: 0x0006A04F File Offset: 0x0006824F
	public float OldValue { get; set; }

	// Token: 0x17000603 RID: 1539
	// (get) Token: 0x060026DD RID: 9949 RVA: 0x0006A058 File Offset: 0x00068258
	// (set) Token: 0x060026DE RID: 9950 RVA: 0x0006A060 File Offset: 0x00068260
	public float NewValue { get; set; }

	// Token: 0x060026DF RID: 9951 RVA: 0x0006A06C File Offset: 0x0006826C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HorizontalStickSensitivityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060026E0 RID: 9952 RVA: 0x0006A0B8 File Offset: 0x000682B8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060026E1 RID: 9953 RVA: 0x0006A114 File Offset: 0x00068314
	[CompilerGenerated]
	public static bool operator !=(HorizontalStickSensitivityChanged left, HorizontalStickSensitivityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060026E2 RID: 9954 RVA: 0x0006A120 File Offset: 0x00068320
	[CompilerGenerated]
	public static bool operator ==(HorizontalStickSensitivityChanged left, HorizontalStickSensitivityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060026E3 RID: 9955 RVA: 0x0006A12A File Offset: 0x0006832A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060026E4 RID: 9956 RVA: 0x0006A153 File Offset: 0x00068353
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is HorizontalStickSensitivityChanged && this.Equals((HorizontalStickSensitivityChanged)obj);
	}

	// Token: 0x060026E5 RID: 9957 RVA: 0x0006A16B File Offset: 0x0006836B
	[CompilerGenerated]
	public bool Equals(HorizontalStickSensitivityChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060026E6 RID: 9958 RVA: 0x0006A19D File Offset: 0x0006839D
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
