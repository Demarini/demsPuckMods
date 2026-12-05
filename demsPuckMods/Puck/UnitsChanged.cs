using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004AE RID: 1198
public readonly struct UnitsChanged : IEquatable<UnitsChanged>
{
	// Token: 0x06002AC8 RID: 10952 RVA: 0x00070543 File Offset: 0x0006E743
	public UnitsChanged(Units OldValue, Units NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700067F RID: 1663
	// (get) Token: 0x06002AC9 RID: 10953 RVA: 0x00070553 File Offset: 0x0006E753
	// (set) Token: 0x06002ACA RID: 10954 RVA: 0x0007055B File Offset: 0x0006E75B
	public Units OldValue { get; set; }

	// Token: 0x17000680 RID: 1664
	// (get) Token: 0x06002ACB RID: 10955 RVA: 0x00070564 File Offset: 0x0006E764
	// (set) Token: 0x06002ACC RID: 10956 RVA: 0x0007056C File Offset: 0x0006E76C
	public Units NewValue { get; set; }

	// Token: 0x06002ACD RID: 10957 RVA: 0x00070578 File Offset: 0x0006E778
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UnitsChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002ACE RID: 10958 RVA: 0x000705C4 File Offset: 0x0006E7C4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002ACF RID: 10959 RVA: 0x00070620 File Offset: 0x0006E820
	[CompilerGenerated]
	public static bool operator !=(UnitsChanged left, UnitsChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002AD0 RID: 10960 RVA: 0x0007062C File Offset: 0x0006E82C
	[CompilerGenerated]
	public static bool operator ==(UnitsChanged left, UnitsChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002AD1 RID: 10961 RVA: 0x00070636 File Offset: 0x0006E836
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Units>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<Units>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002AD2 RID: 10962 RVA: 0x0007065F File Offset: 0x0006E85F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UnitsChanged && this.Equals((UnitsChanged)obj);
	}

	// Token: 0x06002AD3 RID: 10963 RVA: 0x00070677 File Offset: 0x0006E877
	[CompilerGenerated]
	public bool Equals(UnitsChanged other)
	{
		return EqualityComparer<Units>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<Units>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002AD4 RID: 10964 RVA: 0x000706A9 File Offset: 0x0006E8A9
	[CompilerGenerated]
	public void Deconstruct(out Units OldValue, out Units NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
