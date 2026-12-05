using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004D7 RID: 1239
public readonly struct FriendInviteRequested : IEquatable<FriendInviteRequested>
{
	// Token: 0x06002D15 RID: 11541 RVA: 0x0007528B File Offset: 0x0007348B
	public FriendInviteRequested(string SteamId)
	{
		this.SteamId = SteamId;
	}

	// Token: 0x170006E4 RID: 1764
	// (get) Token: 0x06002D16 RID: 11542 RVA: 0x00075294 File Offset: 0x00073494
	// (set) Token: 0x06002D17 RID: 11543 RVA: 0x0007528B File Offset: 0x0007348B
	public string SteamId { get; set; }

	// Token: 0x06002D18 RID: 11544 RVA: 0x0007529C File Offset: 0x0007349C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FriendInviteRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x000752E8 File Offset: 0x000734E8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SteamId = ");
		builder.Append(this.SteamId);
		return true;
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x00075304 File Offset: 0x00073504
	[CompilerGenerated]
	public static bool operator !=(FriendInviteRequested left, FriendInviteRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002D1B RID: 11547 RVA: 0x00075310 File Offset: 0x00073510
	[CompilerGenerated]
	public static bool operator ==(FriendInviteRequested left, FriendInviteRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D1C RID: 11548 RVA: 0x0007531A File Offset: 0x0007351A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<SteamId>k__BackingField);
	}

	// Token: 0x06002D1D RID: 11549 RVA: 0x0007532C File Offset: 0x0007352C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is FriendInviteRequested && this.Equals((FriendInviteRequested)obj);
	}

	// Token: 0x06002D1E RID: 11550 RVA: 0x00075344 File Offset: 0x00073544
	[CompilerGenerated]
	public bool Equals(FriendInviteRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<SteamId>k__BackingField, other.<SteamId>k__BackingField);
	}

	// Token: 0x06002D1F RID: 11551 RVA: 0x0007535C File Offset: 0x0007355C
	[CompilerGenerated]
	public void Deconstruct(out string SteamId)
	{
		SteamId = this.SteamId;
	}
}
