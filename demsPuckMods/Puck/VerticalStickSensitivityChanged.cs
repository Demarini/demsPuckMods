using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004B1 RID: 1201
public readonly struct VerticalStickSensitivityChanged : IEquatable<VerticalStickSensitivityChanged>
{
	// Token: 0x06002AEF RID: 10991 RVA: 0x000709AB File Offset: 0x0006EBAB
	public VerticalStickSensitivityChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000685 RID: 1669
	// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x000709BB File Offset: 0x0006EBBB
	// (set) Token: 0x06002AF1 RID: 10993 RVA: 0x000709C3 File Offset: 0x0006EBC3
	public float OldValue { get; set; }

	// Token: 0x17000686 RID: 1670
	// (get) Token: 0x06002AF2 RID: 10994 RVA: 0x000709CC File Offset: 0x0006EBCC
	// (set) Token: 0x06002AF3 RID: 10995 RVA: 0x000709D4 File Offset: 0x0006EBD4
	public float NewValue { get; set; }

	// Token: 0x06002AF4 RID: 10996 RVA: 0x000709E0 File Offset: 0x0006EBE0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VerticalStickSensitivityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002AF5 RID: 10997 RVA: 0x00070A2C File Offset: 0x0006EC2C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002AF6 RID: 10998 RVA: 0x00070A88 File Offset: 0x0006EC88
	[CompilerGenerated]
	public static bool operator !=(VerticalStickSensitivityChanged left, VerticalStickSensitivityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002AF7 RID: 10999 RVA: 0x00070A94 File Offset: 0x0006EC94
	[CompilerGenerated]
	public static bool operator ==(VerticalStickSensitivityChanged left, VerticalStickSensitivityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002AF8 RID: 11000 RVA: 0x00070A9E File Offset: 0x0006EC9E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002AF9 RID: 11001 RVA: 0x00070AC7 File Offset: 0x0006ECC7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VerticalStickSensitivityChanged && this.Equals((VerticalStickSensitivityChanged)obj);
	}

	// Token: 0x06002AFA RID: 11002 RVA: 0x00070ADF File Offset: 0x0006ECDF
	[CompilerGenerated]
	public bool Equals(VerticalStickSensitivityChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002AFB RID: 11003 RVA: 0x00070B11 File Offset: 0x0006ED11
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
