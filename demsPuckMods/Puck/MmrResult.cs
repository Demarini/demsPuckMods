using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200017F RID: 383
public readonly struct MmrResult : IEquatable<MmrResult>
{
	// Token: 0x06000B56 RID: 2902 RVA: 0x00017791 File Offset: 0x00015991
	public MmrResult(int OldMmr, int NewMmr)
	{
		this.OldMmr = OldMmr;
		this.NewMmr = NewMmr;
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06000B57 RID: 2903 RVA: 0x000177A1 File Offset: 0x000159A1
	// (set) Token: 0x06000B58 RID: 2904 RVA: 0x000177A9 File Offset: 0x000159A9
	public int OldMmr { get; set; }

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06000B59 RID: 2905 RVA: 0x000177B2 File Offset: 0x000159B2
	// (set) Token: 0x06000B5A RID: 2906 RVA: 0x000177BA File Offset: 0x000159BA
	public int NewMmr { get; set; }

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06000B5B RID: 2907 RVA: 0x000177C3 File Offset: 0x000159C3
	public int Change
	{
		get
		{
			return this.NewMmr - this.OldMmr;
		}
	}

	// Token: 0x06000B5C RID: 2908 RVA: 0x000177D4 File Offset: 0x000159D4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MmrResult");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000B5D RID: 2909 RVA: 0x00017820 File Offset: 0x00015A20
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldMmr = ");
		builder.Append(this.OldMmr.ToString());
		builder.Append(", NewMmr = ");
		builder.Append(this.NewMmr.ToString());
		builder.Append(", Change = ");
		builder.Append(this.Change.ToString());
		return true;
	}

	// Token: 0x06000B5E RID: 2910 RVA: 0x000178A3 File Offset: 0x00015AA3
	[CompilerGenerated]
	public static bool operator !=(MmrResult left, MmrResult right)
	{
		return !(left == right);
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x000178AF File Offset: 0x00015AAF
	[CompilerGenerated]
	public static bool operator ==(MmrResult left, MmrResult right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x000178B9 File Offset: 0x00015AB9
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldMmr>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewMmr>k__BackingField);
	}

	// Token: 0x06000B61 RID: 2913 RVA: 0x000178E2 File Offset: 0x00015AE2
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MmrResult && this.Equals((MmrResult)obj);
	}

	// Token: 0x06000B62 RID: 2914 RVA: 0x000178FA File Offset: 0x00015AFA
	[CompilerGenerated]
	public bool Equals(MmrResult other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldMmr>k__BackingField, other.<OldMmr>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewMmr>k__BackingField, other.<NewMmr>k__BackingField);
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x0001792C File Offset: 0x00015B2C
	[CompilerGenerated]
	public void Deconstruct(out int OldMmr, out int NewMmr)
	{
		OldMmr = this.OldMmr;
		NewMmr = this.NewMmr;
	}
}
