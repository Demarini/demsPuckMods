using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000243 RID: 579
public readonly struct ReplayCellyCamStarted : IEveryoneEvent, IEquatable<ReplayCellyCamStarted>
{
	// Token: 0x0600122D RID: 4653 RVA: 0x0002AEDD File Offset: 0x000290DD
	public ReplayCellyCamStarted(ulong ScorerClientId)
	{
		this.ScorerClientId = ScorerClientId;
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x0600122E RID: 4654 RVA: 0x0002AEE6 File Offset: 0x000290E6
	// (set) Token: 0x0600122F RID: 4655 RVA: 0x0002AEDD File Offset: 0x000290DD
	public ulong ScorerClientId { get; set; }

	// Token: 0x06001230 RID: 4656 RVA: 0x0002AEF0 File Offset: 0x000290F0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReplayCellyCamStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x0002AF3C File Offset: 0x0002913C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ScorerClientId = ");
		builder.Append(this.ScorerClientId.ToString());
		return true;
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x0002AF71 File Offset: 0x00029171
	[CompilerGenerated]
	public static bool operator !=(ReplayCellyCamStarted left, ReplayCellyCamStarted right)
	{
		return !(left == right);
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x0002AF7D File Offset: 0x0002917D
	[CompilerGenerated]
	public static bool operator ==(ReplayCellyCamStarted left, ReplayCellyCamStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x0002AF87 File Offset: 0x00029187
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ScorerClientId>k__BackingField);
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x0002AF99 File Offset: 0x00029199
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReplayCellyCamStarted && this.Equals((ReplayCellyCamStarted)obj);
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x0002AFB1 File Offset: 0x000291B1
	[CompilerGenerated]
	public bool Equals(ReplayCellyCamStarted other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ScorerClientId>k__BackingField, other.<ScorerClientId>k__BackingField);
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x0002AFC9 File Offset: 0x000291C9
	[CompilerGenerated]
	public void Deconstruct(out ulong ScorerClientId)
	{
		ScorerClientId = this.ScorerClientId;
	}
}
