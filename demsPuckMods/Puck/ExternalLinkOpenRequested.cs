using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200000E RID: 14
public readonly struct ExternalLinkOpenRequested : IEquatable<ExternalLinkOpenRequested>
{
	// Token: 0x0600005F RID: 95 RVA: 0x00002A5C File Offset: 0x00000C5C
	public ExternalLinkOpenRequested(string Link)
	{
		this.Link = Link;
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000060 RID: 96 RVA: 0x00002A65 File Offset: 0x00000C65
	// (set) Token: 0x06000061 RID: 97 RVA: 0x00002A5C File Offset: 0x00000C5C
	public string Link { get; set; }

	// Token: 0x06000062 RID: 98 RVA: 0x00002A70 File Offset: 0x00000C70
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ExternalLinkOpenRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00002ABC File Offset: 0x00000CBC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Link = ");
		builder.Append(this.Link);
		return true;
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00002AD8 File Offset: 0x00000CD8
	[CompilerGenerated]
	public static bool operator !=(ExternalLinkOpenRequested left, ExternalLinkOpenRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00002AE4 File Offset: 0x00000CE4
	[CompilerGenerated]
	public static bool operator ==(ExternalLinkOpenRequested left, ExternalLinkOpenRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00002AEE File Offset: 0x00000CEE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Link>k__BackingField);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00002B00 File Offset: 0x00000D00
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ExternalLinkOpenRequested && this.Equals((ExternalLinkOpenRequested)obj);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00002B18 File Offset: 0x00000D18
	[CompilerGenerated]
	public bool Equals(ExternalLinkOpenRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Link>k__BackingField, other.<Link>k__BackingField);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00002B30 File Offset: 0x00000D30
	[CompilerGenerated]
	public void Deconstruct(out string Link)
	{
		Link = this.Link;
	}
}
