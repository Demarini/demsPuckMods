using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003B3 RID: 947
public readonly struct PuckDespawnRequested : IServerEvent, IEquatable<PuckDespawnRequested>
{
	// Token: 0x06002147 RID: 8519 RVA: 0x0005A84A File Offset: 0x00058A4A
	public PuckDespawnRequested(Puck Puck)
	{
		this.Puck = Puck;
	}

	// Token: 0x1700054B RID: 1355
	// (get) Token: 0x06002148 RID: 8520 RVA: 0x0005A853 File Offset: 0x00058A53
	// (set) Token: 0x06002149 RID: 8521 RVA: 0x0005A84A File Offset: 0x00058A4A
	public Puck Puck { get; set; }

	// Token: 0x0600214A RID: 8522 RVA: 0x0005A85C File Offset: 0x00058A5C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckDespawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600214B RID: 8523 RVA: 0x0005A8A8 File Offset: 0x00058AA8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Puck = ");
		builder.Append(this.Puck);
		return true;
	}

	// Token: 0x0600214C RID: 8524 RVA: 0x0005A8C4 File Offset: 0x00058AC4
	[CompilerGenerated]
	public static bool operator !=(PuckDespawnRequested left, PuckDespawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600214D RID: 8525 RVA: 0x0005A8D0 File Offset: 0x00058AD0
	[CompilerGenerated]
	public static bool operator ==(PuckDespawnRequested left, PuckDespawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600214E RID: 8526 RVA: 0x0005A8DA File Offset: 0x00058ADA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField);
	}

	// Token: 0x0600214F RID: 8527 RVA: 0x0005A8EC File Offset: 0x00058AEC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckDespawnRequested && this.Equals((PuckDespawnRequested)obj);
	}

	// Token: 0x06002150 RID: 8528 RVA: 0x0005A904 File Offset: 0x00058B04
	[CompilerGenerated]
	public bool Equals(PuckDespawnRequested other)
	{
		return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField);
	}

	// Token: 0x06002151 RID: 8529 RVA: 0x0005A91C File Offset: 0x00058B1C
	[CompilerGenerated]
	public void Deconstruct(out Puck Puck)
	{
		Puck = this.Puck;
	}
}
