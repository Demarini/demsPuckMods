using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200049F RID: 1183
public readonly struct ShadowQualityChanged : IEquatable<ShadowQualityChanged>
{
	// Token: 0x060029F9 RID: 10745 RVA: 0x0006EC2F File Offset: 0x0006CE2F
	public ShadowQualityChanged(ShadowQuality OldValue, ShadowQuality NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700065B RID: 1627
	// (get) Token: 0x060029FA RID: 10746 RVA: 0x0006EC3F File Offset: 0x0006CE3F
	// (set) Token: 0x060029FB RID: 10747 RVA: 0x0006EC47 File Offset: 0x0006CE47
	public ShadowQuality OldValue { get; set; }

	// Token: 0x1700065C RID: 1628
	// (get) Token: 0x060029FC RID: 10748 RVA: 0x0006EC50 File Offset: 0x0006CE50
	// (set) Token: 0x060029FD RID: 10749 RVA: 0x0006EC58 File Offset: 0x0006CE58
	public ShadowQuality NewValue { get; set; }

	// Token: 0x060029FE RID: 10750 RVA: 0x0006EC64 File Offset: 0x0006CE64
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShadowQualityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029FF RID: 10751 RVA: 0x0006ECB0 File Offset: 0x0006CEB0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A00 RID: 10752 RVA: 0x0006ED0C File Offset: 0x0006CF0C
	[CompilerGenerated]
	public static bool operator !=(ShadowQualityChanged left, ShadowQualityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A01 RID: 10753 RVA: 0x0006ED18 File Offset: 0x0006CF18
	[CompilerGenerated]
	public static bool operator ==(ShadowQualityChanged left, ShadowQualityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A02 RID: 10754 RVA: 0x0006ED22 File Offset: 0x0006CF22
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ShadowQuality>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<ShadowQuality>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A03 RID: 10755 RVA: 0x0006ED4B File Offset: 0x0006CF4B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShadowQualityChanged && this.Equals((ShadowQualityChanged)obj);
	}

	// Token: 0x06002A04 RID: 10756 RVA: 0x0006ED63 File Offset: 0x0006CF63
	[CompilerGenerated]
	public bool Equals(ShadowQualityChanged other)
	{
		return EqualityComparer<ShadowQuality>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<ShadowQuality>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A05 RID: 10757 RVA: 0x0006ED95 File Offset: 0x0006CF95
	[CompilerGenerated]
	public void Deconstruct(out ShadowQuality OldValue, out ShadowQuality NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
