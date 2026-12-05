using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000436 RID: 1078
public readonly struct ReadinessChanged : IServerEvent, IEquatable<ReadinessChanged>
{
	// Token: 0x0600252D RID: 9517 RVA: 0x00066031 File Offset: 0x00064231
	public ReadinessChanged(ServerReadinessPhase OldPhase, ServerReadinessPhase NewPhase)
	{
		this.OldPhase = OldPhase;
		this.NewPhase = NewPhase;
	}

	// Token: 0x170005CA RID: 1482
	// (get) Token: 0x0600252E RID: 9518 RVA: 0x00066041 File Offset: 0x00064241
	// (set) Token: 0x0600252F RID: 9519 RVA: 0x00066049 File Offset: 0x00064249
	public ServerReadinessPhase OldPhase { get; set; }

	// Token: 0x170005CB RID: 1483
	// (get) Token: 0x06002530 RID: 9520 RVA: 0x00066052 File Offset: 0x00064252
	// (set) Token: 0x06002531 RID: 9521 RVA: 0x0006605A File Offset: 0x0006425A
	public ServerReadinessPhase NewPhase { get; set; }

	// Token: 0x06002532 RID: 9522 RVA: 0x00066064 File Offset: 0x00064264
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReadinessChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002533 RID: 9523 RVA: 0x000660B0 File Offset: 0x000642B0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPhase = ");
		builder.Append(this.OldPhase.ToString());
		builder.Append(", NewPhase = ");
		builder.Append(this.NewPhase.ToString());
		return true;
	}

	// Token: 0x06002534 RID: 9524 RVA: 0x0006610C File Offset: 0x0006430C
	[CompilerGenerated]
	public static bool operator !=(ReadinessChanged left, ReadinessChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002535 RID: 9525 RVA: 0x00066118 File Offset: 0x00064318
	[CompilerGenerated]
	public static bool operator ==(ReadinessChanged left, ReadinessChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002536 RID: 9526 RVA: 0x00066122 File Offset: 0x00064322
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerReadinessPhase>.Default.GetHashCode(this.<OldPhase>k__BackingField) * -1521134295 + EqualityComparer<ServerReadinessPhase>.Default.GetHashCode(this.<NewPhase>k__BackingField);
	}

	// Token: 0x06002537 RID: 9527 RVA: 0x0006614B File Offset: 0x0006434B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReadinessChanged && this.Equals((ReadinessChanged)obj);
	}

	// Token: 0x06002538 RID: 9528 RVA: 0x00066163 File Offset: 0x00064363
	[CompilerGenerated]
	public bool Equals(ReadinessChanged other)
	{
		return EqualityComparer<ServerReadinessPhase>.Default.Equals(this.<OldPhase>k__BackingField, other.<OldPhase>k__BackingField) && EqualityComparer<ServerReadinessPhase>.Default.Equals(this.<NewPhase>k__BackingField, other.<NewPhase>k__BackingField);
	}

	// Token: 0x06002539 RID: 9529 RVA: 0x00066195 File Offset: 0x00064395
	[CompilerGenerated]
	public void Deconstruct(out ServerReadinessPhase OldPhase, out ServerReadinessPhase NewPhase)
	{
		OldPhase = this.OldPhase;
		NewPhase = this.NewPhase;
	}
}
