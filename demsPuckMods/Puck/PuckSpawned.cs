using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003B5 RID: 949
public readonly struct PuckSpawned : IEveryoneEvent, IEquatable<PuckSpawned>
{
	// Token: 0x06002167 RID: 8551 RVA: 0x0005AC7E File Offset: 0x00058E7E
	public PuckSpawned(Puck Puck)
	{
		this.Puck = Puck;
	}

	// Token: 0x17000552 RID: 1362
	// (get) Token: 0x06002168 RID: 8552 RVA: 0x0005AC87 File Offset: 0x00058E87
	// (set) Token: 0x06002169 RID: 8553 RVA: 0x0005AC7E File Offset: 0x00058E7E
	public Puck Puck { get; set; }

	// Token: 0x0600216A RID: 8554 RVA: 0x0005AC90 File Offset: 0x00058E90
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600216B RID: 8555 RVA: 0x0005ACDC File Offset: 0x00058EDC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Puck = ");
		builder.Append(this.Puck);
		return true;
	}

	// Token: 0x0600216C RID: 8556 RVA: 0x0005ACF8 File Offset: 0x00058EF8
	[CompilerGenerated]
	public static bool operator !=(PuckSpawned left, PuckSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x0600216D RID: 8557 RVA: 0x0005AD04 File Offset: 0x00058F04
	[CompilerGenerated]
	public static bool operator ==(PuckSpawned left, PuckSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600216E RID: 8558 RVA: 0x0005AD0E File Offset: 0x00058F0E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField);
	}

	// Token: 0x0600216F RID: 8559 RVA: 0x0005AD20 File Offset: 0x00058F20
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckSpawned && this.Equals((PuckSpawned)obj);
	}

	// Token: 0x06002170 RID: 8560 RVA: 0x0005AD38 File Offset: 0x00058F38
	[CompilerGenerated]
	public bool Equals(PuckSpawned other)
	{
		return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField);
	}

	// Token: 0x06002171 RID: 8561 RVA: 0x0005AD50 File Offset: 0x00058F50
	[CompilerGenerated]
	public void Deconstruct(out Puck Puck)
	{
		Puck = this.Puck;
	}
}
