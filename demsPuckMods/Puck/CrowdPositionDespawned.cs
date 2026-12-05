using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000045 RID: 69
public readonly struct CrowdPositionDespawned : IEquatable<CrowdPositionDespawned>
{
	// Token: 0x060001D8 RID: 472 RVA: 0x00005EDA File Offset: 0x000040DA
	public CrowdPositionDespawned(CrowdPosition CrowdPosition)
	{
		this.CrowdPosition = CrowdPosition;
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x060001D9 RID: 473 RVA: 0x00005EE3 File Offset: 0x000040E3
	// (set) Token: 0x060001DA RID: 474 RVA: 0x00005EDA File Offset: 0x000040DA
	public CrowdPosition CrowdPosition { get; set; }

	// Token: 0x060001DB RID: 475 RVA: 0x00005EEC File Offset: 0x000040EC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CrowdPositionDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00005F38 File Offset: 0x00004138
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("CrowdPosition = ");
		builder.Append(this.CrowdPosition);
		return true;
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00005F54 File Offset: 0x00004154
	[CompilerGenerated]
	public static bool operator !=(CrowdPositionDespawned left, CrowdPositionDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00005F60 File Offset: 0x00004160
	[CompilerGenerated]
	public static bool operator ==(CrowdPositionDespawned left, CrowdPositionDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00005F6A File Offset: 0x0000416A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<CrowdPosition>.Default.GetHashCode(this.<CrowdPosition>k__BackingField);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00005F7C File Offset: 0x0000417C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is CrowdPositionDespawned && this.Equals((CrowdPositionDespawned)obj);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00005F94 File Offset: 0x00004194
	[CompilerGenerated]
	public bool Equals(CrowdPositionDespawned other)
	{
		return EqualityComparer<CrowdPosition>.Default.Equals(this.<CrowdPosition>k__BackingField, other.<CrowdPosition>k__BackingField);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x00005FAC File Offset: 0x000041AC
	[CompilerGenerated]
	public void Deconstruct(out CrowdPosition CrowdPosition)
	{
		CrowdPosition = this.CrowdPosition;
	}
}
