using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000A2 RID: 162
public readonly struct LeaderboardRequested : IEquatable<LeaderboardRequested>
{
	// Token: 0x0600053C RID: 1340 RVA: 0x0000D469 File Offset: 0x0000B669
	public LeaderboardRequested(string LeaderboardId)
	{
		this.LeaderboardId = LeaderboardId;
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x0600053D RID: 1341 RVA: 0x0000D472 File Offset: 0x0000B672
	// (set) Token: 0x0600053E RID: 1342 RVA: 0x0000D469 File Offset: 0x0000B669
	public string LeaderboardId { get; set; }

	// Token: 0x0600053F RID: 1343 RVA: 0x0000D47C File Offset: 0x0000B67C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LeaderboardRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x0000D4C8 File Offset: 0x0000B6C8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("LeaderboardId = ");
		builder.Append(this.LeaderboardId);
		return true;
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x0000D4E4 File Offset: 0x0000B6E4
	[CompilerGenerated]
	public static bool operator !=(LeaderboardRequested left, LeaderboardRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x0000D4F0 File Offset: 0x0000B6F0
	[CompilerGenerated]
	public static bool operator ==(LeaderboardRequested left, LeaderboardRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x0000D4FA File Offset: 0x0000B6FA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<LeaderboardId>k__BackingField);
	}

	// Token: 0x06000544 RID: 1348 RVA: 0x0000D50C File Offset: 0x0000B70C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LeaderboardRequested && this.Equals((LeaderboardRequested)obj);
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x0000D524 File Offset: 0x0000B724
	[CompilerGenerated]
	public bool Equals(LeaderboardRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<LeaderboardId>k__BackingField, other.<LeaderboardId>k__BackingField);
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x0000D53C File Offset: 0x0000B73C
	[CompilerGenerated]
	public void Deconstruct(out string LeaderboardId)
	{
		LeaderboardId = this.LeaderboardId;
	}
}
