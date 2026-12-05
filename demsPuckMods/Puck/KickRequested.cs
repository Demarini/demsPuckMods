using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000323 RID: 803
public readonly struct KickRequested : IEquatable<KickRequested>
{
	// Token: 0x06001A8E RID: 6798 RVA: 0x00045C1A File Offset: 0x00043E1A
	public KickRequested(Player TargetPlayer)
	{
		this.TargetPlayer = TargetPlayer;
	}

	// Token: 0x1700043D RID: 1085
	// (get) Token: 0x06001A8F RID: 6799 RVA: 0x00045C23 File Offset: 0x00043E23
	// (set) Token: 0x06001A90 RID: 6800 RVA: 0x00045C1A File Offset: 0x00043E1A
	public Player TargetPlayer { get; set; }

	// Token: 0x06001A91 RID: 6801 RVA: 0x00045C2C File Offset: 0x00043E2C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KickRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001A92 RID: 6802 RVA: 0x00045C78 File Offset: 0x00043E78
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("TargetPlayer = ");
		builder.Append(this.TargetPlayer);
		return true;
	}

	// Token: 0x06001A93 RID: 6803 RVA: 0x00045C94 File Offset: 0x00043E94
	[CompilerGenerated]
	public static bool operator !=(KickRequested left, KickRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001A94 RID: 6804 RVA: 0x00045CA0 File Offset: 0x00043EA0
	[CompilerGenerated]
	public static bool operator ==(KickRequested left, KickRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001A95 RID: 6805 RVA: 0x00045CAA File Offset: 0x00043EAA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001A96 RID: 6806 RVA: 0x00045CBC File Offset: 0x00043EBC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KickRequested && this.Equals((KickRequested)obj);
	}

	// Token: 0x06001A97 RID: 6807 RVA: 0x00045CD4 File Offset: 0x00043ED4
	[CompilerGenerated]
	public bool Equals(KickRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<TargetPlayer>k__BackingField, other.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001A98 RID: 6808 RVA: 0x00045CEC File Offset: 0x00043EEC
	[CompilerGenerated]
	public void Deconstruct(out Player TargetPlayer)
	{
		TargetPlayer = this.TargetPlayer;
	}
}
