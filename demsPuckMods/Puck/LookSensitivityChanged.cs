using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200045C RID: 1116
public readonly struct LookSensitivityChanged : IEquatable<LookSensitivityChanged>
{
	// Token: 0x060026F8 RID: 9976 RVA: 0x0006A42C File Offset: 0x0006862C
	public LookSensitivityChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000608 RID: 1544
	// (get) Token: 0x060026F9 RID: 9977 RVA: 0x0006A43C File Offset: 0x0006863C
	// (set) Token: 0x060026FA RID: 9978 RVA: 0x0006A444 File Offset: 0x00068644
	public float OldValue { get; set; }

	// Token: 0x17000609 RID: 1545
	// (get) Token: 0x060026FB RID: 9979 RVA: 0x0006A44D File Offset: 0x0006864D
	// (set) Token: 0x060026FC RID: 9980 RVA: 0x0006A455 File Offset: 0x00068655
	public float NewValue { get; set; }

	// Token: 0x060026FD RID: 9981 RVA: 0x0006A460 File Offset: 0x00068660
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LookSensitivityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060026FE RID: 9982 RVA: 0x0006A4AC File Offset: 0x000686AC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060026FF RID: 9983 RVA: 0x0006A508 File Offset: 0x00068708
	[CompilerGenerated]
	public static bool operator !=(LookSensitivityChanged left, LookSensitivityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002700 RID: 9984 RVA: 0x0006A514 File Offset: 0x00068714
	[CompilerGenerated]
	public static bool operator ==(LookSensitivityChanged left, LookSensitivityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002701 RID: 9985 RVA: 0x0006A51E File Offset: 0x0006871E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002702 RID: 9986 RVA: 0x0006A547 File Offset: 0x00068747
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LookSensitivityChanged && this.Equals((LookSensitivityChanged)obj);
	}

	// Token: 0x06002703 RID: 9987 RVA: 0x0006A55F File Offset: 0x0006875F
	[CompilerGenerated]
	public bool Equals(LookSensitivityChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002704 RID: 9988 RVA: 0x0006A591 File Offset: 0x00068791
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
