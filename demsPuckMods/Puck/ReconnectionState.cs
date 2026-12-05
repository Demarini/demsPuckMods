using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001FF RID: 511
public readonly struct ReconnectionState : IEquatable<ReconnectionState>
{
	// Token: 0x170002AA RID: 682
	// (get) Token: 0x06000F45 RID: 3909 RVA: 0x000213F8 File Offset: 0x0001F5F8
	// (set) Token: 0x06000F46 RID: 3910 RVA: 0x00021400 File Offset: 0x0001F600
	public ReconnectionPhase Phase { get; set; }

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x06000F47 RID: 3911 RVA: 0x00021409 File Offset: 0x0001F609
	// (set) Token: 0x06000F48 RID: 3912 RVA: 0x00021411 File Offset: 0x0001F611
	public IReadOnlyList<string> ClientRequiredModIds { get; set; }

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x06000F49 RID: 3913 RVA: 0x0002141A File Offset: 0x0001F61A
	// (set) Token: 0x06000F4A RID: 3914 RVA: 0x00021422 File Offset: 0x0001F622
	public IReadOnlyList<string> PendingReadinessModIds { get; set; }

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x06000F4B RID: 3915 RVA: 0x0002142B File Offset: 0x0001F62B
	// (set) Token: 0x06000F4C RID: 3916 RVA: 0x00021433 File Offset: 0x0001F633
	public IReadOnlyList<string> PendingEnablingModIds { get; set; }

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0002143C File Offset: 0x0001F63C
	public string[] PendingModIds
	{
		get
		{
			return this.PendingReadinessModIds.Union(this.PendingEnablingModIds).ToArray<string>();
		}
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x00021454 File Offset: 0x0001F654
	public ReconnectionState()
	{
		this.Phase = ReconnectionPhase.None;
		this.ClientRequiredModIds = Array.Empty<string>();
		this.PendingReadinessModIds = Array.Empty<string>();
		this.PendingEnablingModIds = Array.Empty<string>();
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x0002147E File Offset: 0x0001F67E
	public bool IsPendingModId(string modId)
	{
		return this.PendingReadinessModIds.Contains(modId) || this.PendingEnablingModIds.Contains(modId);
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x0002149C File Offset: 0x0001F69C
	public bool Equals(ReconnectionState other)
	{
		return this.Phase == other.Phase && this.ClientRequiredModIds.SequenceEqual(other.ClientRequiredModIds) && this.PendingReadinessModIds.SequenceEqual(other.PendingReadinessModIds) && this.PendingEnablingModIds.SequenceEqual(other.PendingEnablingModIds);
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x000214F4 File Offset: 0x0001F6F4
	public override int GetHashCode()
	{
		return HashCode.Combine<ReconnectionPhase, int, int, int>(this.Phase, this.ClientRequiredModIds.Count, this.PendingReadinessModIds.Count, this.PendingEnablingModIds.Count);
	}

	// Token: 0x06000F52 RID: 3922 RVA: 0x00021524 File Offset: 0x0001F724
	public override string ToString()
	{
		return string.Format("Phase: {0}, ClientRequiredModIds: [{1}], PendingReadinessModIds: [{2}], PendingEnablingModIds: [{3}]", new object[]
		{
			this.Phase,
			string.Join(", ", this.ClientRequiredModIds),
			string.Join(", ", this.PendingReadinessModIds),
			string.Join(", ", this.PendingEnablingModIds)
		});
	}

	// Token: 0x06000F53 RID: 3923 RVA: 0x00021588 File Offset: 0x0001F788
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Phase = ");
		builder.Append(this.Phase.ToString());
		builder.Append(", ClientRequiredModIds = ");
		builder.Append(this.ClientRequiredModIds);
		builder.Append(", PendingReadinessModIds = ");
		builder.Append(this.PendingReadinessModIds);
		builder.Append(", PendingEnablingModIds = ");
		builder.Append(this.PendingEnablingModIds);
		builder.Append(", PendingModIds = ");
		builder.Append(this.PendingModIds);
		return true;
	}

	// Token: 0x06000F54 RID: 3924 RVA: 0x00021621 File Offset: 0x0001F821
	[CompilerGenerated]
	public static bool operator !=(ReconnectionState left, ReconnectionState right)
	{
		return !(left == right);
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x0002162D File Offset: 0x0001F82D
	[CompilerGenerated]
	public static bool operator ==(ReconnectionState left, ReconnectionState right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x00021637 File Offset: 0x0001F837
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReconnectionState && this.Equals((ReconnectionState)obj);
	}
}
