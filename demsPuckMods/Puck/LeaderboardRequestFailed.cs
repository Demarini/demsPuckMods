using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000A4 RID: 164
public readonly struct LeaderboardRequestFailed : IEquatable<LeaderboardRequestFailed>
{
	// Token: 0x06000556 RID: 1366 RVA: 0x0000D713 File Offset: 0x0000B913
	public LeaderboardRequestFailed(string LeaderboardId, string Error)
	{
		this.LeaderboardId = LeaderboardId;
		this.Error = Error;
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x06000557 RID: 1367 RVA: 0x0000D723 File Offset: 0x0000B923
	// (set) Token: 0x06000558 RID: 1368 RVA: 0x0000D72B File Offset: 0x0000B92B
	public string LeaderboardId { get; set; }

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000559 RID: 1369 RVA: 0x0000D734 File Offset: 0x0000B934
	// (set) Token: 0x0600055A RID: 1370 RVA: 0x0000D73C File Offset: 0x0000B93C
	public string Error { get; set; }

	// Token: 0x0600055B RID: 1371 RVA: 0x0000D748 File Offset: 0x0000B948
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LeaderboardRequestFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x0000D794 File Offset: 0x0000B994
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("LeaderboardId = ");
		builder.Append(this.LeaderboardId);
		builder.Append(", Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x0000D7C9 File Offset: 0x0000B9C9
	[CompilerGenerated]
	public static bool operator !=(LeaderboardRequestFailed left, LeaderboardRequestFailed right)
	{
		return !(left == right);
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x0000D7D5 File Offset: 0x0000B9D5
	[CompilerGenerated]
	public static bool operator ==(LeaderboardRequestFailed left, LeaderboardRequestFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x0000D7DF File Offset: 0x0000B9DF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<LeaderboardId>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x0000D808 File Offset: 0x0000BA08
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LeaderboardRequestFailed && this.Equals((LeaderboardRequestFailed)obj);
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x0000D820 File Offset: 0x0000BA20
	[CompilerGenerated]
	public bool Equals(LeaderboardRequestFailed other)
	{
		return EqualityComparer<string>.Default.Equals(this.<LeaderboardId>k__BackingField, other.<LeaderboardId>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x0000D852 File Offset: 0x0000BA52
	[CompilerGenerated]
	public void Deconstruct(out string LeaderboardId, out string Error)
	{
		LeaderboardId = this.LeaderboardId;
		Error = this.Error;
	}
}
