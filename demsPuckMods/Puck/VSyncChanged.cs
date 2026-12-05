using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004B0 RID: 1200
public readonly struct VSyncChanged : IEquatable<VSyncChanged>
{
	// Token: 0x06002AE2 RID: 10978 RVA: 0x00070833 File Offset: 0x0006EA33
	public VSyncChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000683 RID: 1667
	// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x00070843 File Offset: 0x0006EA43
	// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x0007084B File Offset: 0x0006EA4B
	public bool OldValue { get; set; }

	// Token: 0x17000684 RID: 1668
	// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x00070854 File Offset: 0x0006EA54
	// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x0007085C File Offset: 0x0006EA5C
	public bool NewValue { get; set; }

	// Token: 0x06002AE7 RID: 10983 RVA: 0x00070868 File Offset: 0x0006EA68
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VSyncChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002AE8 RID: 10984 RVA: 0x000708B4 File Offset: 0x0006EAB4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002AE9 RID: 10985 RVA: 0x00070910 File Offset: 0x0006EB10
	[CompilerGenerated]
	public static bool operator !=(VSyncChanged left, VSyncChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002AEA RID: 10986 RVA: 0x0007091C File Offset: 0x0006EB1C
	[CompilerGenerated]
	public static bool operator ==(VSyncChanged left, VSyncChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002AEB RID: 10987 RVA: 0x00070926 File Offset: 0x0006EB26
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002AEC RID: 10988 RVA: 0x0007094F File Offset: 0x0006EB4F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VSyncChanged && this.Equals((VSyncChanged)obj);
	}

	// Token: 0x06002AED RID: 10989 RVA: 0x00070967 File Offset: 0x0006EB67
	[CompilerGenerated]
	public bool Equals(VSyncChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002AEE RID: 10990 RVA: 0x00070999 File Offset: 0x0006EB99
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
