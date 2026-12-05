using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004AF RID: 1199
public readonly struct UserInterfaceScaleChanged : IEquatable<UserInterfaceScaleChanged>
{
	// Token: 0x06002AD5 RID: 10965 RVA: 0x000706BB File Offset: 0x0006E8BB
	public UserInterfaceScaleChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000681 RID: 1665
	// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x000706CB File Offset: 0x0006E8CB
	// (set) Token: 0x06002AD7 RID: 10967 RVA: 0x000706D3 File Offset: 0x0006E8D3
	public float OldValue { get; set; }

	// Token: 0x17000682 RID: 1666
	// (get) Token: 0x06002AD8 RID: 10968 RVA: 0x000706DC File Offset: 0x0006E8DC
	// (set) Token: 0x06002AD9 RID: 10969 RVA: 0x000706E4 File Offset: 0x0006E8E4
	public float NewValue { get; set; }

	// Token: 0x06002ADA RID: 10970 RVA: 0x000706F0 File Offset: 0x0006E8F0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UserInterfaceScaleChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002ADB RID: 10971 RVA: 0x0007073C File Offset: 0x0006E93C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002ADC RID: 10972 RVA: 0x00070798 File Offset: 0x0006E998
	[CompilerGenerated]
	public static bool operator !=(UserInterfaceScaleChanged left, UserInterfaceScaleChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002ADD RID: 10973 RVA: 0x000707A4 File Offset: 0x0006E9A4
	[CompilerGenerated]
	public static bool operator ==(UserInterfaceScaleChanged left, UserInterfaceScaleChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002ADE RID: 10974 RVA: 0x000707AE File Offset: 0x0006E9AE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002ADF RID: 10975 RVA: 0x000707D7 File Offset: 0x0006E9D7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UserInterfaceScaleChanged && this.Equals((UserInterfaceScaleChanged)obj);
	}

	// Token: 0x06002AE0 RID: 10976 RVA: 0x000707EF File Offset: 0x0006E9EF
	[CompilerGenerated]
	public bool Equals(UserInterfaceScaleChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002AE1 RID: 10977 RVA: 0x00070821 File Offset: 0x0006EA21
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
