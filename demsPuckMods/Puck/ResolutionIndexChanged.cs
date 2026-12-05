using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200046A RID: 1130
public readonly struct ResolutionIndexChanged : IEquatable<ResolutionIndexChanged>
{
	// Token: 0x060027AE RID: 10158 RVA: 0x0006B8BB File Offset: 0x00069ABB
	public ResolutionIndexChanged(int OldValue, int NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000624 RID: 1572
	// (get) Token: 0x060027AF RID: 10159 RVA: 0x0006B8CB File Offset: 0x00069ACB
	// (set) Token: 0x060027B0 RID: 10160 RVA: 0x0006B8D3 File Offset: 0x00069AD3
	public int OldValue { get; set; }

	// Token: 0x17000625 RID: 1573
	// (get) Token: 0x060027B1 RID: 10161 RVA: 0x0006B8DC File Offset: 0x00069ADC
	// (set) Token: 0x060027B2 RID: 10162 RVA: 0x0006B8E4 File Offset: 0x00069AE4
	public int NewValue { get; set; }

	// Token: 0x060027B3 RID: 10163 RVA: 0x0006B8F0 File Offset: 0x00069AF0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ResolutionIndexChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060027B4 RID: 10164 RVA: 0x0006B93C File Offset: 0x00069B3C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060027B5 RID: 10165 RVA: 0x0006B998 File Offset: 0x00069B98
	[CompilerGenerated]
	public static bool operator !=(ResolutionIndexChanged left, ResolutionIndexChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060027B6 RID: 10166 RVA: 0x0006B9A4 File Offset: 0x00069BA4
	[CompilerGenerated]
	public static bool operator ==(ResolutionIndexChanged left, ResolutionIndexChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060027B7 RID: 10167 RVA: 0x0006B9AE File Offset: 0x00069BAE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060027B8 RID: 10168 RVA: 0x0006B9D7 File Offset: 0x00069BD7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ResolutionIndexChanged && this.Equals((ResolutionIndexChanged)obj);
	}

	// Token: 0x060027B9 RID: 10169 RVA: 0x0006B9EF File Offset: 0x00069BEF
	[CompilerGenerated]
	public bool Equals(ResolutionIndexChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060027BA RID: 10170 RVA: 0x0006BA21 File Offset: 0x00069C21
	[CompilerGenerated]
	public void Deconstruct(out int OldValue, out int NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
