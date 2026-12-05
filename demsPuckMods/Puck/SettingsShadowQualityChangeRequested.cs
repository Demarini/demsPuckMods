using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200048F RID: 1167
public readonly struct SettingsShadowQualityChangeRequested : IEquatable<SettingsShadowQualityChangeRequested>
{
	// Token: 0x06002949 RID: 10569 RVA: 0x0006DCEF File Offset: 0x0006BEEF
	public SettingsShadowQualityChangeRequested(ShadowQuality ShadowQuality)
	{
		this.ShadowQuality = ShadowQuality;
	}

	// Token: 0x1700064B RID: 1611
	// (get) Token: 0x0600294A RID: 10570 RVA: 0x0006DCF8 File Offset: 0x0006BEF8
	// (set) Token: 0x0600294B RID: 10571 RVA: 0x0006DCEF File Offset: 0x0006BEEF
	public ShadowQuality ShadowQuality { get; set; }

	// Token: 0x0600294C RID: 10572 RVA: 0x0006DD00 File Offset: 0x0006BF00
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShadowQualityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600294D RID: 10573 RVA: 0x0006DD4C File Offset: 0x0006BF4C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ShadowQuality = ");
		builder.Append(this.ShadowQuality.ToString());
		return true;
	}

	// Token: 0x0600294E RID: 10574 RVA: 0x0006DD81 File Offset: 0x0006BF81
	[CompilerGenerated]
	public static bool operator !=(SettingsShadowQualityChangeRequested left, SettingsShadowQualityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600294F RID: 10575 RVA: 0x0006DD8D File Offset: 0x0006BF8D
	[CompilerGenerated]
	public static bool operator ==(SettingsShadowQualityChangeRequested left, SettingsShadowQualityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002950 RID: 10576 RVA: 0x0006DD97 File Offset: 0x0006BF97
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ShadowQuality>.Default.GetHashCode(this.<ShadowQuality>k__BackingField);
	}

	// Token: 0x06002951 RID: 10577 RVA: 0x0006DDA9 File Offset: 0x0006BFA9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShadowQualityChangeRequested && this.Equals((SettingsShadowQualityChangeRequested)obj);
	}

	// Token: 0x06002952 RID: 10578 RVA: 0x0006DDC1 File Offset: 0x0006BFC1
	[CompilerGenerated]
	public bool Equals(SettingsShadowQualityChangeRequested other)
	{
		return EqualityComparer<ShadowQuality>.Default.Equals(this.<ShadowQuality>k__BackingField, other.<ShadowQuality>k__BackingField);
	}

	// Token: 0x06002953 RID: 10579 RVA: 0x0006DDD9 File Offset: 0x0006BFD9
	[CompilerGenerated]
	public void Deconstruct(out ShadowQuality ShadowQuality)
	{
		ShadowQuality = this.ShadowQuality;
	}
}
