using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000298 RID: 664
public readonly struct MousePollingRateWarningPhaseChanged : IEquatable<MousePollingRateWarningPhaseChanged>
{
	// Token: 0x06001566 RID: 5478 RVA: 0x00032C1B File Offset: 0x00030E1B
	public MousePollingRateWarningPhaseChanged(MousePollingRateWarningPhase OldMousePollingRateWarningPhase, MousePollingRateWarningPhase NewMousePollingRateWarningPhase)
	{
		this.OldMousePollingRateWarningPhase = OldMousePollingRateWarningPhase;
		this.NewMousePollingRateWarningPhase = NewMousePollingRateWarningPhase;
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x06001567 RID: 5479 RVA: 0x00032C2B File Offset: 0x00030E2B
	// (set) Token: 0x06001568 RID: 5480 RVA: 0x00032C33 File Offset: 0x00030E33
	public MousePollingRateWarningPhase OldMousePollingRateWarningPhase { get; set; }

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x06001569 RID: 5481 RVA: 0x00032C3C File Offset: 0x00030E3C
	// (set) Token: 0x0600156A RID: 5482 RVA: 0x00032C44 File Offset: 0x00030E44
	public MousePollingRateWarningPhase NewMousePollingRateWarningPhase { get; set; }

	// Token: 0x0600156B RID: 5483 RVA: 0x00032C50 File Offset: 0x00030E50
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MousePollingRateWarningPhaseChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x00032C9C File Offset: 0x00030E9C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldMousePollingRateWarningPhase = ");
		builder.Append(this.OldMousePollingRateWarningPhase.ToString());
		builder.Append(", NewMousePollingRateWarningPhase = ");
		builder.Append(this.NewMousePollingRateWarningPhase.ToString());
		return true;
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x00032CF8 File Offset: 0x00030EF8
	[CompilerGenerated]
	public static bool operator !=(MousePollingRateWarningPhaseChanged left, MousePollingRateWarningPhaseChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600156E RID: 5486 RVA: 0x00032D04 File Offset: 0x00030F04
	[CompilerGenerated]
	public static bool operator ==(MousePollingRateWarningPhaseChanged left, MousePollingRateWarningPhaseChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x00032D0E File Offset: 0x00030F0E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MousePollingRateWarningPhase>.Default.GetHashCode(this.<OldMousePollingRateWarningPhase>k__BackingField) * -1521134295 + EqualityComparer<MousePollingRateWarningPhase>.Default.GetHashCode(this.<NewMousePollingRateWarningPhase>k__BackingField);
	}

	// Token: 0x06001570 RID: 5488 RVA: 0x00032D37 File Offset: 0x00030F37
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MousePollingRateWarningPhaseChanged && this.Equals((MousePollingRateWarningPhaseChanged)obj);
	}

	// Token: 0x06001571 RID: 5489 RVA: 0x00032D4F File Offset: 0x00030F4F
	[CompilerGenerated]
	public bool Equals(MousePollingRateWarningPhaseChanged other)
	{
		return EqualityComparer<MousePollingRateWarningPhase>.Default.Equals(this.<OldMousePollingRateWarningPhase>k__BackingField, other.<OldMousePollingRateWarningPhase>k__BackingField) && EqualityComparer<MousePollingRateWarningPhase>.Default.Equals(this.<NewMousePollingRateWarningPhase>k__BackingField, other.<NewMousePollingRateWarningPhase>k__BackingField);
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x00032D81 File Offset: 0x00030F81
	[CompilerGenerated]
	public void Deconstruct(out MousePollingRateWarningPhase OldMousePollingRateWarningPhase, out MousePollingRateWarningPhase NewMousePollingRateWarningPhase)
	{
		OldMousePollingRateWarningPhase = this.OldMousePollingRateWarningPhase;
		NewMousePollingRateWarningPhase = this.NewMousePollingRateWarningPhase;
	}
}
