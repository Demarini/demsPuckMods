using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200048E RID: 1166
public readonly struct SettingsResolutionChangeRequested : IEquatable<SettingsResolutionChangeRequested>
{
	// Token: 0x0600293E RID: 10558 RVA: 0x0006DBFB File Offset: 0x0006BDFB
	public SettingsResolutionChangeRequested(int ResolutionIndex)
	{
		this.ResolutionIndex = ResolutionIndex;
	}

	// Token: 0x1700064A RID: 1610
	// (get) Token: 0x0600293F RID: 10559 RVA: 0x0006DC04 File Offset: 0x0006BE04
	// (set) Token: 0x06002940 RID: 10560 RVA: 0x0006DBFB File Offset: 0x0006BDFB
	public int ResolutionIndex { get; set; }

	// Token: 0x06002941 RID: 10561 RVA: 0x0006DC0C File Offset: 0x0006BE0C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsResolutionChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002942 RID: 10562 RVA: 0x0006DC58 File Offset: 0x0006BE58
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ResolutionIndex = ");
		builder.Append(this.ResolutionIndex.ToString());
		return true;
	}

	// Token: 0x06002943 RID: 10563 RVA: 0x0006DC8D File Offset: 0x0006BE8D
	[CompilerGenerated]
	public static bool operator !=(SettingsResolutionChangeRequested left, SettingsResolutionChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002944 RID: 10564 RVA: 0x0006DC99 File Offset: 0x0006BE99
	[CompilerGenerated]
	public static bool operator ==(SettingsResolutionChangeRequested left, SettingsResolutionChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002945 RID: 10565 RVA: 0x0006DCA3 File Offset: 0x0006BEA3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<ResolutionIndex>k__BackingField);
	}

	// Token: 0x06002946 RID: 10566 RVA: 0x0006DCB5 File Offset: 0x0006BEB5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsResolutionChangeRequested && this.Equals((SettingsResolutionChangeRequested)obj);
	}

	// Token: 0x06002947 RID: 10567 RVA: 0x0006DCCD File Offset: 0x0006BECD
	[CompilerGenerated]
	public bool Equals(SettingsResolutionChangeRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<ResolutionIndex>k__BackingField, other.<ResolutionIndex>k__BackingField);
	}

	// Token: 0x06002948 RID: 10568 RVA: 0x0006DCE5 File Offset: 0x0006BEE5
	[CompilerGenerated]
	public void Deconstruct(out int ResolutionIndex)
	{
		ResolutionIndex = this.ResolutionIndex;
	}
}
