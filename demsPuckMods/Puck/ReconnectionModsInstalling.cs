using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001E9 RID: 489
public readonly struct ReconnectionModsInstalling : IEquatable<ReconnectionModsInstalling>
{
	// Token: 0x06000E8B RID: 3723 RVA: 0x0001F696 File Offset: 0x0001D896
	public ReconnectionModsInstalling(int PendingModCount)
	{
		this.PendingModCount = PendingModCount;
	}

	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06000E8C RID: 3724 RVA: 0x0001F69F File Offset: 0x0001D89F
	// (set) Token: 0x06000E8D RID: 3725 RVA: 0x0001F696 File Offset: 0x0001D896
	public int PendingModCount { get; set; }

	// Token: 0x06000E8E RID: 3726 RVA: 0x0001F6A8 File Offset: 0x0001D8A8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReconnectionModsInstalling");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x0001F6F4 File Offset: 0x0001D8F4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PendingModCount = ");
		builder.Append(this.PendingModCount.ToString());
		return true;
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x0001F729 File Offset: 0x0001D929
	[CompilerGenerated]
	public static bool operator !=(ReconnectionModsInstalling left, ReconnectionModsInstalling right)
	{
		return !(left == right);
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x0001F735 File Offset: 0x0001D935
	[CompilerGenerated]
	public static bool operator ==(ReconnectionModsInstalling left, ReconnectionModsInstalling right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0001F73F File Offset: 0x0001D93F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<PendingModCount>k__BackingField);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x0001F751 File Offset: 0x0001D951
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReconnectionModsInstalling && this.Equals((ReconnectionModsInstalling)obj);
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x0001F769 File Offset: 0x0001D969
	[CompilerGenerated]
	public bool Equals(ReconnectionModsInstalling other)
	{
		return EqualityComparer<int>.Default.Equals(this.<PendingModCount>k__BackingField, other.<PendingModCount>k__BackingField);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x0001F781 File Offset: 0x0001D981
	[CompilerGenerated]
	public void Deconstruct(out int PendingModCount)
	{
		PendingModCount = this.PendingModCount;
	}
}
