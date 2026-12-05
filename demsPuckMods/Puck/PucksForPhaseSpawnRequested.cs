using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003B9 RID: 953
public readonly struct PucksForPhaseSpawnRequested : IServerEvent, IEquatable<PucksForPhaseSpawnRequested>
{
	// Token: 0x06002192 RID: 8594 RVA: 0x0005B1B3 File Offset: 0x000593B3
	public PucksForPhaseSpawnRequested(GamePhase Phase)
	{
		this.Phase = Phase;
	}

	// Token: 0x1700055A RID: 1370
	// (get) Token: 0x06002193 RID: 8595 RVA: 0x0005B1BC File Offset: 0x000593BC
	// (set) Token: 0x06002194 RID: 8596 RVA: 0x0005B1B3 File Offset: 0x000593B3
	public GamePhase Phase { get; set; }

	// Token: 0x06002195 RID: 8597 RVA: 0x0005B1C4 File Offset: 0x000593C4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PucksForPhaseSpawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002196 RID: 8598 RVA: 0x0005B210 File Offset: 0x00059410
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Phase = ");
		builder.Append(this.Phase.ToString());
		return true;
	}

	// Token: 0x06002197 RID: 8599 RVA: 0x0005B245 File Offset: 0x00059445
	[CompilerGenerated]
	public static bool operator !=(PucksForPhaseSpawnRequested left, PucksForPhaseSpawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002198 RID: 8600 RVA: 0x0005B251 File Offset: 0x00059451
	[CompilerGenerated]
	public static bool operator ==(PucksForPhaseSpawnRequested left, PucksForPhaseSpawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002199 RID: 8601 RVA: 0x0005B25B File Offset: 0x0005945B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<GamePhase>.Default.GetHashCode(this.<Phase>k__BackingField);
	}

	// Token: 0x0600219A RID: 8602 RVA: 0x0005B26D File Offset: 0x0005946D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PucksForPhaseSpawnRequested && this.Equals((PucksForPhaseSpawnRequested)obj);
	}

	// Token: 0x0600219B RID: 8603 RVA: 0x0005B285 File Offset: 0x00059485
	[CompilerGenerated]
	public bool Equals(PucksForPhaseSpawnRequested other)
	{
		return EqualityComparer<GamePhase>.Default.Equals(this.<Phase>k__BackingField, other.<Phase>k__BackingField);
	}

	// Token: 0x0600219C RID: 8604 RVA: 0x0005B29D File Offset: 0x0005949D
	[CompilerGenerated]
	public void Deconstruct(out GamePhase Phase)
	{
		Phase = this.Phase;
	}
}
