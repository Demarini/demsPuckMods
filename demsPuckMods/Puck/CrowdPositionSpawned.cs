using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000046 RID: 70
public readonly struct CrowdPositionSpawned : IEquatable<CrowdPositionSpawned>
{
	// Token: 0x060001E3 RID: 483 RVA: 0x00005FB6 File Offset: 0x000041B6
	public CrowdPositionSpawned(CrowdPosition CrowdPosition)
	{
		this.CrowdPosition = CrowdPosition;
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x060001E4 RID: 484 RVA: 0x00005FBF File Offset: 0x000041BF
	// (set) Token: 0x060001E5 RID: 485 RVA: 0x00005FB6 File Offset: 0x000041B6
	public CrowdPosition CrowdPosition { get; set; }

	// Token: 0x060001E6 RID: 486 RVA: 0x00005FC8 File Offset: 0x000041C8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CrowdPositionSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00006014 File Offset: 0x00004214
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("CrowdPosition = ");
		builder.Append(this.CrowdPosition);
		return true;
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00006030 File Offset: 0x00004230
	[CompilerGenerated]
	public static bool operator !=(CrowdPositionSpawned left, CrowdPositionSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000603C File Offset: 0x0000423C
	[CompilerGenerated]
	public static bool operator ==(CrowdPositionSpawned left, CrowdPositionSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00006046 File Offset: 0x00004246
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<CrowdPosition>.Default.GetHashCode(this.<CrowdPosition>k__BackingField);
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00006058 File Offset: 0x00004258
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is CrowdPositionSpawned && this.Equals((CrowdPositionSpawned)obj);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00006070 File Offset: 0x00004270
	[CompilerGenerated]
	public bool Equals(CrowdPositionSpawned other)
	{
		return EqualityComparer<CrowdPosition>.Default.Equals(this.<CrowdPosition>k__BackingField, other.<CrowdPosition>k__BackingField);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00006088 File Offset: 0x00004288
	[CompilerGenerated]
	public void Deconstruct(out CrowdPosition CrowdPosition)
	{
		CrowdPosition = this.CrowdPosition;
	}
}
