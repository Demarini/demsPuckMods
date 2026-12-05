using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200048D RID: 1165
public readonly struct SettingsQualityChangeRequested : IEquatable<SettingsQualityChangeRequested>
{
	// Token: 0x06002933 RID: 10547 RVA: 0x0006DB07 File Offset: 0x0006BD07
	public SettingsQualityChangeRequested(ApplicationQuality Quality)
	{
		this.Quality = Quality;
	}

	// Token: 0x17000649 RID: 1609
	// (get) Token: 0x06002934 RID: 10548 RVA: 0x0006DB10 File Offset: 0x0006BD10
	// (set) Token: 0x06002935 RID: 10549 RVA: 0x0006DB07 File Offset: 0x0006BD07
	public ApplicationQuality Quality { get; set; }

	// Token: 0x06002936 RID: 10550 RVA: 0x0006DB18 File Offset: 0x0006BD18
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsQualityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002937 RID: 10551 RVA: 0x0006DB64 File Offset: 0x0006BD64
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Quality = ");
		builder.Append(this.Quality.ToString());
		return true;
	}

	// Token: 0x06002938 RID: 10552 RVA: 0x0006DB99 File Offset: 0x0006BD99
	[CompilerGenerated]
	public static bool operator !=(SettingsQualityChangeRequested left, SettingsQualityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002939 RID: 10553 RVA: 0x0006DBA5 File Offset: 0x0006BDA5
	[CompilerGenerated]
	public static bool operator ==(SettingsQualityChangeRequested left, SettingsQualityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600293A RID: 10554 RVA: 0x0006DBAF File Offset: 0x0006BDAF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ApplicationQuality>.Default.GetHashCode(this.<Quality>k__BackingField);
	}

	// Token: 0x0600293B RID: 10555 RVA: 0x0006DBC1 File Offset: 0x0006BDC1
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsQualityChangeRequested && this.Equals((SettingsQualityChangeRequested)obj);
	}

	// Token: 0x0600293C RID: 10556 RVA: 0x0006DBD9 File Offset: 0x0006BDD9
	[CompilerGenerated]
	public bool Equals(SettingsQualityChangeRequested other)
	{
		return EqualityComparer<ApplicationQuality>.Default.Equals(this.<Quality>k__BackingField, other.<Quality>k__BackingField);
	}

	// Token: 0x0600293D RID: 10557 RVA: 0x0006DBF1 File Offset: 0x0006BDF1
	[CompilerGenerated]
	public void Deconstruct(out ApplicationQuality Quality)
	{
		Quality = this.Quality;
	}
}
