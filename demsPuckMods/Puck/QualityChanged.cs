using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000469 RID: 1129
public readonly struct QualityChanged : IEquatable<QualityChanged>
{
	// Token: 0x060027A1 RID: 10145 RVA: 0x0006B743 File Offset: 0x00069943
	public QualityChanged(ApplicationQuality OldValue, ApplicationQuality NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000622 RID: 1570
	// (get) Token: 0x060027A2 RID: 10146 RVA: 0x0006B753 File Offset: 0x00069953
	// (set) Token: 0x060027A3 RID: 10147 RVA: 0x0006B75B File Offset: 0x0006995B
	public ApplicationQuality OldValue { get; set; }

	// Token: 0x17000623 RID: 1571
	// (get) Token: 0x060027A4 RID: 10148 RVA: 0x0006B764 File Offset: 0x00069964
	// (set) Token: 0x060027A5 RID: 10149 RVA: 0x0006B76C File Offset: 0x0006996C
	public ApplicationQuality NewValue { get; set; }

	// Token: 0x060027A6 RID: 10150 RVA: 0x0006B778 File Offset: 0x00069978
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("QualityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060027A7 RID: 10151 RVA: 0x0006B7C4 File Offset: 0x000699C4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060027A8 RID: 10152 RVA: 0x0006B820 File Offset: 0x00069A20
	[CompilerGenerated]
	public static bool operator !=(QualityChanged left, QualityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060027A9 RID: 10153 RVA: 0x0006B82C File Offset: 0x00069A2C
	[CompilerGenerated]
	public static bool operator ==(QualityChanged left, QualityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060027AA RID: 10154 RVA: 0x0006B836 File Offset: 0x00069A36
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ApplicationQuality>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<ApplicationQuality>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060027AB RID: 10155 RVA: 0x0006B85F File Offset: 0x00069A5F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is QualityChanged && this.Equals((QualityChanged)obj);
	}

	// Token: 0x060027AC RID: 10156 RVA: 0x0006B877 File Offset: 0x00069A77
	[CompilerGenerated]
	public bool Equals(QualityChanged other)
	{
		return EqualityComparer<ApplicationQuality>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<ApplicationQuality>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060027AD RID: 10157 RVA: 0x0006B8A9 File Offset: 0x00069AA9
	[CompilerGenerated]
	public void Deconstruct(out ApplicationQuality OldValue, out ApplicationQuality NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
