using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000465 RID: 1125
public readonly struct MustacheIDChanged : IEquatable<MustacheIDChanged>
{
	// Token: 0x0600276D RID: 10093 RVA: 0x0006B163 File Offset: 0x00069363
	public MustacheIDChanged(int OldValue, int NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700061A RID: 1562
	// (get) Token: 0x0600276E RID: 10094 RVA: 0x0006B173 File Offset: 0x00069373
	// (set) Token: 0x0600276F RID: 10095 RVA: 0x0006B17B File Offset: 0x0006937B
	public int OldValue { get; set; }

	// Token: 0x1700061B RID: 1563
	// (get) Token: 0x06002770 RID: 10096 RVA: 0x0006B184 File Offset: 0x00069384
	// (set) Token: 0x06002771 RID: 10097 RVA: 0x0006B18C File Offset: 0x0006938C
	public int NewValue { get; set; }

	// Token: 0x06002772 RID: 10098 RVA: 0x0006B198 File Offset: 0x00069398
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MustacheIDChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002773 RID: 10099 RVA: 0x0006B1E4 File Offset: 0x000693E4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002774 RID: 10100 RVA: 0x0006B240 File Offset: 0x00069440
	[CompilerGenerated]
	public static bool operator !=(MustacheIDChanged left, MustacheIDChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002775 RID: 10101 RVA: 0x0006B24C File Offset: 0x0006944C
	[CompilerGenerated]
	public static bool operator ==(MustacheIDChanged left, MustacheIDChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002776 RID: 10102 RVA: 0x0006B256 File Offset: 0x00069456
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002777 RID: 10103 RVA: 0x0006B27F File Offset: 0x0006947F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MustacheIDChanged && this.Equals((MustacheIDChanged)obj);
	}

	// Token: 0x06002778 RID: 10104 RVA: 0x0006B297 File Offset: 0x00069497
	[CompilerGenerated]
	public bool Equals(MustacheIDChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002779 RID: 10105 RVA: 0x0006B2C9 File Offset: 0x000694C9
	[CompilerGenerated]
	public void Deconstruct(out int OldValue, out int NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
