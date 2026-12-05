using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000A3 RID: 163
public readonly struct LeaderboardReceived : IEquatable<LeaderboardReceived>
{
	// Token: 0x06000547 RID: 1351 RVA: 0x0000D546 File Offset: 0x0000B746
	public LeaderboardReceived(string LeaderboardId, LeaderboardData Leaderboard, LeaderboardEntry PlayerEntry)
	{
		this.LeaderboardId = LeaderboardId;
		this.Leaderboard = Leaderboard;
		this.PlayerEntry = PlayerEntry;
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000D55D File Offset: 0x0000B75D
	// (set) Token: 0x06000549 RID: 1353 RVA: 0x0000D565 File Offset: 0x0000B765
	public string LeaderboardId { get; set; }

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x0600054A RID: 1354 RVA: 0x0000D56E File Offset: 0x0000B76E
	// (set) Token: 0x0600054B RID: 1355 RVA: 0x0000D576 File Offset: 0x0000B776
	public LeaderboardData Leaderboard { get; set; }

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x0600054C RID: 1356 RVA: 0x0000D57F File Offset: 0x0000B77F
	// (set) Token: 0x0600054D RID: 1357 RVA: 0x0000D587 File Offset: 0x0000B787
	public LeaderboardEntry PlayerEntry { get; set; }

	// Token: 0x0600054E RID: 1358 RVA: 0x0000D590 File Offset: 0x0000B790
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LeaderboardReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x0000D5DC File Offset: 0x0000B7DC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("LeaderboardId = ");
		builder.Append(this.LeaderboardId);
		builder.Append(", Leaderboard = ");
		builder.Append(this.Leaderboard);
		builder.Append(", PlayerEntry = ");
		builder.Append(this.PlayerEntry);
		return true;
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x0000D635 File Offset: 0x0000B835
	[CompilerGenerated]
	public static bool operator !=(LeaderboardReceived left, LeaderboardReceived right)
	{
		return !(left == right);
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x0000D641 File Offset: 0x0000B841
	[CompilerGenerated]
	public static bool operator ==(LeaderboardReceived left, LeaderboardReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x0000D64B File Offset: 0x0000B84B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(this.<LeaderboardId>k__BackingField) * -1521134295 + EqualityComparer<LeaderboardData>.Default.GetHashCode(this.<Leaderboard>k__BackingField)) * -1521134295 + EqualityComparer<LeaderboardEntry>.Default.GetHashCode(this.<PlayerEntry>k__BackingField);
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x0000D68B File Offset: 0x0000B88B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LeaderboardReceived && this.Equals((LeaderboardReceived)obj);
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x0000D6A4 File Offset: 0x0000B8A4
	[CompilerGenerated]
	public bool Equals(LeaderboardReceived other)
	{
		return EqualityComparer<string>.Default.Equals(this.<LeaderboardId>k__BackingField, other.<LeaderboardId>k__BackingField) && EqualityComparer<LeaderboardData>.Default.Equals(this.<Leaderboard>k__BackingField, other.<Leaderboard>k__BackingField) && EqualityComparer<LeaderboardEntry>.Default.Equals(this.<PlayerEntry>k__BackingField, other.<PlayerEntry>k__BackingField);
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x0000D6F9 File Offset: 0x0000B8F9
	[CompilerGenerated]
	public void Deconstruct(out string LeaderboardId, out LeaderboardData Leaderboard, out LeaderboardEntry PlayerEntry)
	{
		LeaderboardId = this.LeaderboardId;
		Leaderboard = this.Leaderboard;
		PlayerEntry = this.PlayerEntry;
	}
}
