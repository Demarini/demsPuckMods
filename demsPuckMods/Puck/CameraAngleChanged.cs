using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000445 RID: 1093
public readonly struct CameraAngleChanged : IEquatable<CameraAngleChanged>
{
	// Token: 0x060025C5 RID: 9669 RVA: 0x0006805B File Offset: 0x0006625B
	public CameraAngleChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005D6 RID: 1494
	// (get) Token: 0x060025C6 RID: 9670 RVA: 0x0006806B File Offset: 0x0006626B
	// (set) Token: 0x060025C7 RID: 9671 RVA: 0x00068073 File Offset: 0x00066273
	public float OldValue { get; set; }

	// Token: 0x170005D7 RID: 1495
	// (get) Token: 0x060025C8 RID: 9672 RVA: 0x0006807C File Offset: 0x0006627C
	// (set) Token: 0x060025C9 RID: 9673 RVA: 0x00068084 File Offset: 0x00066284
	public float NewValue { get; set; }

	// Token: 0x060025CA RID: 9674 RVA: 0x00068090 File Offset: 0x00066290
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CameraAngleChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060025CB RID: 9675 RVA: 0x000680DC File Offset: 0x000662DC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060025CC RID: 9676 RVA: 0x00068138 File Offset: 0x00066338
	[CompilerGenerated]
	public static bool operator !=(CameraAngleChanged left, CameraAngleChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060025CD RID: 9677 RVA: 0x00068144 File Offset: 0x00066344
	[CompilerGenerated]
	public static bool operator ==(CameraAngleChanged left, CameraAngleChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060025CE RID: 9678 RVA: 0x0006814E File Offset: 0x0006634E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060025CF RID: 9679 RVA: 0x00068177 File Offset: 0x00066377
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is CameraAngleChanged && this.Equals((CameraAngleChanged)obj);
	}

	// Token: 0x060025D0 RID: 9680 RVA: 0x0006818F File Offset: 0x0006638F
	[CompilerGenerated]
	public bool Equals(CameraAngleChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060025D1 RID: 9681 RVA: 0x000681C1 File Offset: 0x000663C1
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
