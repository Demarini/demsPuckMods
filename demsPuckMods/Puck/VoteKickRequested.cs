using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000322 RID: 802
public readonly struct VoteKickRequested : IEquatable<VoteKickRequested>
{
	// Token: 0x06001A83 RID: 6787 RVA: 0x00045B3F File Offset: 0x00043D3F
	public VoteKickRequested(Player TargetPlayer)
	{
		this.TargetPlayer = TargetPlayer;
	}

	// Token: 0x1700043C RID: 1084
	// (get) Token: 0x06001A84 RID: 6788 RVA: 0x00045B48 File Offset: 0x00043D48
	// (set) Token: 0x06001A85 RID: 6789 RVA: 0x00045B3F File Offset: 0x00043D3F
	public Player TargetPlayer { get; set; }

	// Token: 0x06001A86 RID: 6790 RVA: 0x00045B50 File Offset: 0x00043D50
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoteKickRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001A87 RID: 6791 RVA: 0x00045B9C File Offset: 0x00043D9C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("TargetPlayer = ");
		builder.Append(this.TargetPlayer);
		return true;
	}

	// Token: 0x06001A88 RID: 6792 RVA: 0x00045BB8 File Offset: 0x00043DB8
	[CompilerGenerated]
	public static bool operator !=(VoteKickRequested left, VoteKickRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001A89 RID: 6793 RVA: 0x00045BC4 File Offset: 0x00043DC4
	[CompilerGenerated]
	public static bool operator ==(VoteKickRequested left, VoteKickRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001A8A RID: 6794 RVA: 0x00045BCE File Offset: 0x00043DCE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001A8B RID: 6795 RVA: 0x00045BE0 File Offset: 0x00043DE0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VoteKickRequested && this.Equals((VoteKickRequested)obj);
	}

	// Token: 0x06001A8C RID: 6796 RVA: 0x00045BF8 File Offset: 0x00043DF8
	[CompilerGenerated]
	public bool Equals(VoteKickRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<TargetPlayer>k__BackingField, other.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001A8D RID: 6797 RVA: 0x00045C10 File Offset: 0x00043E10
	[CompilerGenerated]
	public void Deconstruct(out Player TargetPlayer)
	{
		TargetPlayer = this.TargetPlayer;
	}
}
