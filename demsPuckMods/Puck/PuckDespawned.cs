using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003B2 RID: 946
public readonly struct PuckDespawned : IEveryoneEvent, IEquatable<PuckDespawned>
{
	// Token: 0x0600213C RID: 8508 RVA: 0x0005A76F File Offset: 0x0005896F
	public PuckDespawned(Puck Puck)
	{
		this.Puck = Puck;
	}

	// Token: 0x1700054A RID: 1354
	// (get) Token: 0x0600213D RID: 8509 RVA: 0x0005A778 File Offset: 0x00058978
	// (set) Token: 0x0600213E RID: 8510 RVA: 0x0005A76F File Offset: 0x0005896F
	public Puck Puck { get; set; }

	// Token: 0x0600213F RID: 8511 RVA: 0x0005A780 File Offset: 0x00058980
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002140 RID: 8512 RVA: 0x0005A7CC File Offset: 0x000589CC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Puck = ");
		builder.Append(this.Puck);
		return true;
	}

	// Token: 0x06002141 RID: 8513 RVA: 0x0005A7E8 File Offset: 0x000589E8
	[CompilerGenerated]
	public static bool operator !=(PuckDespawned left, PuckDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x06002142 RID: 8514 RVA: 0x0005A7F4 File Offset: 0x000589F4
	[CompilerGenerated]
	public static bool operator ==(PuckDespawned left, PuckDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002143 RID: 8515 RVA: 0x0005A7FE File Offset: 0x000589FE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField);
	}

	// Token: 0x06002144 RID: 8516 RVA: 0x0005A810 File Offset: 0x00058A10
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckDespawned && this.Equals((PuckDespawned)obj);
	}

	// Token: 0x06002145 RID: 8517 RVA: 0x0005A828 File Offset: 0x00058A28
	[CompilerGenerated]
	public bool Equals(PuckDespawned other)
	{
		return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField);
	}

	// Token: 0x06002146 RID: 8518 RVA: 0x0005A840 File Offset: 0x00058A40
	[CompilerGenerated]
	public void Deconstruct(out Puck Puck)
	{
		Puck = this.Puck;
	}
}
