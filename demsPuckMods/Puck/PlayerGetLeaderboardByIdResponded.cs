using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000101 RID: 257
public readonly struct PlayerGetLeaderboardByIdResponded : IEquatable<PlayerGetLeaderboardByIdResponded>
{
	// Token: 0x0600090E RID: 2318 RVA: 0x0001437C File Offset: 0x0001257C
	public PlayerGetLeaderboardByIdResponded(PlayerGetLeaderboardByIdRequest Request, PlayerGetLeaderboardByIdResponse Response)
	{
		this.Request = Request;
		this.Response = Response;
	}

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x0600090F RID: 2319 RVA: 0x0001438C File Offset: 0x0001258C
	// (set) Token: 0x06000910 RID: 2320 RVA: 0x00014394 File Offset: 0x00012594
	public PlayerGetLeaderboardByIdRequest Request { get; set; }

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x06000911 RID: 2321 RVA: 0x0001439D File Offset: 0x0001259D
	// (set) Token: 0x06000912 RID: 2322 RVA: 0x000143A5 File Offset: 0x000125A5
	public PlayerGetLeaderboardByIdResponse Response { get; set; }

	// Token: 0x06000913 RID: 2323 RVA: 0x000143B0 File Offset: 0x000125B0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGetLeaderboardByIdResponded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x000143FC File Offset: 0x000125FC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Request = ");
		builder.Append(this.Request);
		builder.Append(", Response = ");
		builder.Append(this.Response);
		return true;
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x00014431 File Offset: 0x00012631
	[CompilerGenerated]
	public static bool operator !=(PlayerGetLeaderboardByIdResponded left, PlayerGetLeaderboardByIdResponded right)
	{
		return !(left == right);
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0001443D File Offset: 0x0001263D
	[CompilerGenerated]
	public static bool operator ==(PlayerGetLeaderboardByIdResponded left, PlayerGetLeaderboardByIdResponded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x00014447 File Offset: 0x00012647
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerGetLeaderboardByIdRequest>.Default.GetHashCode(this.<Request>k__BackingField) * -1521134295 + EqualityComparer<PlayerGetLeaderboardByIdResponse>.Default.GetHashCode(this.<Response>k__BackingField);
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x00014470 File Offset: 0x00012670
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGetLeaderboardByIdResponded && this.Equals((PlayerGetLeaderboardByIdResponded)obj);
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x00014488 File Offset: 0x00012688
	[CompilerGenerated]
	public bool Equals(PlayerGetLeaderboardByIdResponded other)
	{
		return EqualityComparer<PlayerGetLeaderboardByIdRequest>.Default.Equals(this.<Request>k__BackingField, other.<Request>k__BackingField) && EqualityComparer<PlayerGetLeaderboardByIdResponse>.Default.Equals(this.<Response>k__BackingField, other.<Response>k__BackingField);
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x000144BA File Offset: 0x000126BA
	[CompilerGenerated]
	public void Deconstruct(out PlayerGetLeaderboardByIdRequest Request, out PlayerGetLeaderboardByIdResponse Response)
	{
		Request = this.Request;
		Response = this.Response;
	}
}
