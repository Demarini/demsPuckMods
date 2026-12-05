using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001E8 RID: 488
public readonly struct ReconnectionModsRequired : IEquatable<ReconnectionModsRequired>
{
	// Token: 0x06000E80 RID: 3712 RVA: 0x0001F5BB File Offset: 0x0001D7BB
	public ReconnectionModsRequired(string[] ModIds)
	{
		this.ModIds = ModIds;
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06000E81 RID: 3713 RVA: 0x0001F5C4 File Offset: 0x0001D7C4
	// (set) Token: 0x06000E82 RID: 3714 RVA: 0x0001F5BB File Offset: 0x0001D7BB
	public string[] ModIds { get; set; }

	// Token: 0x06000E83 RID: 3715 RVA: 0x0001F5CC File Offset: 0x0001D7CC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReconnectionModsRequired");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x0001F618 File Offset: 0x0001D818
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ModIds = ");
		builder.Append(this.ModIds);
		return true;
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x0001F634 File Offset: 0x0001D834
	[CompilerGenerated]
	public static bool operator !=(ReconnectionModsRequired left, ReconnectionModsRequired right)
	{
		return !(left == right);
	}

	// Token: 0x06000E86 RID: 3718 RVA: 0x0001F640 File Offset: 0x0001D840
	[CompilerGenerated]
	public static bool operator ==(ReconnectionModsRequired left, ReconnectionModsRequired right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E87 RID: 3719 RVA: 0x0001F64A File Offset: 0x0001D84A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string[]>.Default.GetHashCode(this.<ModIds>k__BackingField);
	}

	// Token: 0x06000E88 RID: 3720 RVA: 0x0001F65C File Offset: 0x0001D85C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReconnectionModsRequired && this.Equals((ReconnectionModsRequired)obj);
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x0001F674 File Offset: 0x0001D874
	[CompilerGenerated]
	public bool Equals(ReconnectionModsRequired other)
	{
		return EqualityComparer<string[]>.Default.Equals(this.<ModIds>k__BackingField, other.<ModIds>k__BackingField);
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x0001F68C File Offset: 0x0001D88C
	[CompilerGenerated]
	public void Deconstruct(out string[] ModIds)
	{
		ModIds = this.ModIds;
	}
}
