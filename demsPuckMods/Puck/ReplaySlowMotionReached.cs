using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003D4 RID: 980
public readonly struct ReplaySlowMotionReached : IServerEvent, IEquatable<ReplaySlowMotionReached>
{
	// Token: 0x06002219 RID: 8729 RVA: 0x0005CED5 File Offset: 0x0005B0D5
	public ReplaySlowMotionReached(ReplaySlowMotion SlowMotion)
	{
		this.SlowMotion = SlowMotion;
	}

	// Token: 0x17000566 RID: 1382
	// (get) Token: 0x0600221A RID: 8730 RVA: 0x0005CEDE File Offset: 0x0005B0DE
	// (set) Token: 0x0600221B RID: 8731 RVA: 0x0005CED5 File Offset: 0x0005B0D5
	public ReplaySlowMotion SlowMotion { get; set; }

	// Token: 0x0600221C RID: 8732 RVA: 0x0005CEE8 File Offset: 0x0005B0E8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReplaySlowMotionReached");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600221D RID: 8733 RVA: 0x0005CF34 File Offset: 0x0005B134
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SlowMotion = ");
		builder.Append(this.SlowMotion.ToString());
		return true;
	}

	// Token: 0x0600221E RID: 8734 RVA: 0x0005CF69 File Offset: 0x0005B169
	[CompilerGenerated]
	public static bool operator !=(ReplaySlowMotionReached left, ReplaySlowMotionReached right)
	{
		return !(left == right);
	}

	// Token: 0x0600221F RID: 8735 RVA: 0x0005CF75 File Offset: 0x0005B175
	[CompilerGenerated]
	public static bool operator ==(ReplaySlowMotionReached left, ReplaySlowMotionReached right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002220 RID: 8736 RVA: 0x0005CF7F File Offset: 0x0005B17F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ReplaySlowMotion>.Default.GetHashCode(this.<SlowMotion>k__BackingField);
	}

	// Token: 0x06002221 RID: 8737 RVA: 0x0005CF91 File Offset: 0x0005B191
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReplaySlowMotionReached && this.Equals((ReplaySlowMotionReached)obj);
	}

	// Token: 0x06002222 RID: 8738 RVA: 0x0005CFA9 File Offset: 0x0005B1A9
	[CompilerGenerated]
	public bool Equals(ReplaySlowMotionReached other)
	{
		return EqualityComparer<ReplaySlowMotion>.Default.Equals(this.<SlowMotion>k__BackingField, other.<SlowMotion>k__BackingField);
	}

	// Token: 0x06002223 RID: 8739 RVA: 0x0005CFC1 File Offset: 0x0005B1C1
	[CompilerGenerated]
	public void Deconstruct(out ReplaySlowMotion SlowMotion)
	{
		SlowMotion = this.SlowMotion;
	}
}
