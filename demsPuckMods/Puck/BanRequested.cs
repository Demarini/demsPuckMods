using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000324 RID: 804
public readonly struct BanRequested : IEquatable<BanRequested>
{
	// Token: 0x06001A99 RID: 6809 RVA: 0x00045CF6 File Offset: 0x00043EF6
	public BanRequested(Player TargetPlayer)
	{
		this.TargetPlayer = TargetPlayer;
	}

	// Token: 0x1700043E RID: 1086
	// (get) Token: 0x06001A9A RID: 6810 RVA: 0x00045CFF File Offset: 0x00043EFF
	// (set) Token: 0x06001A9B RID: 6811 RVA: 0x00045CF6 File Offset: 0x00043EF6
	public Player TargetPlayer { get; set; }

	// Token: 0x06001A9C RID: 6812 RVA: 0x00045D08 File Offset: 0x00043F08
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BanRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001A9D RID: 6813 RVA: 0x00045D54 File Offset: 0x00043F54
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("TargetPlayer = ");
		builder.Append(this.TargetPlayer);
		return true;
	}

	// Token: 0x06001A9E RID: 6814 RVA: 0x00045D70 File Offset: 0x00043F70
	[CompilerGenerated]
	public static bool operator !=(BanRequested left, BanRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001A9F RID: 6815 RVA: 0x00045D7C File Offset: 0x00043F7C
	[CompilerGenerated]
	public static bool operator ==(BanRequested left, BanRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001AA0 RID: 6816 RVA: 0x00045D86 File Offset: 0x00043F86
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001AA1 RID: 6817 RVA: 0x00045D98 File Offset: 0x00043F98
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BanRequested && this.Equals((BanRequested)obj);
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x00045DB0 File Offset: 0x00043FB0
	[CompilerGenerated]
	public bool Equals(BanRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<TargetPlayer>k__BackingField, other.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001AA3 RID: 6819 RVA: 0x00045DC8 File Offset: 0x00043FC8
	[CompilerGenerated]
	public void Deconstruct(out Player TargetPlayer)
	{
		TargetPlayer = this.TargetPlayer;
	}
}
