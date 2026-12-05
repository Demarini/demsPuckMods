using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200018E RID: 398
public readonly struct ProbeRtt : IEquatable<ProbeRtt>
{
	// Token: 0x06000BAD RID: 2989 RVA: 0x0001876E File Offset: 0x0001696E
	public ProbeRtt(Probe Probe, int? RoundTripMs, bool IsMeasured)
	{
		this.Probe = Probe;
		this.RoundTripMs = RoundTripMs;
		this.IsMeasured = IsMeasured;
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x06000BAE RID: 2990 RVA: 0x00018785 File Offset: 0x00016985
	// (set) Token: 0x06000BAF RID: 2991 RVA: 0x0001878D File Offset: 0x0001698D
	public Probe Probe { get; set; }

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00018796 File Offset: 0x00016996
	// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x0001879E File Offset: 0x0001699E
	public int? RoundTripMs { get; set; }

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x000187A7 File Offset: 0x000169A7
	// (set) Token: 0x06000BB3 RID: 2995 RVA: 0x000187AF File Offset: 0x000169AF
	public bool IsMeasured { get; set; }

	// Token: 0x06000BB4 RID: 2996 RVA: 0x000187B8 File Offset: 0x000169B8
	public bool IsWithin(int maxRtt)
	{
		return this.RoundTripMs != null && this.RoundTripMs.Value <= maxRtt;
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x000187EC File Offset: 0x000169EC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ProbeRtt");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000BB6 RID: 2998 RVA: 0x00018838 File Offset: 0x00016A38
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Probe = ");
		builder.Append(this.Probe);
		builder.Append(", RoundTripMs = ");
		builder.Append(this.RoundTripMs.ToString());
		builder.Append(", IsMeasured = ");
		builder.Append(this.IsMeasured.ToString());
		return true;
	}

	// Token: 0x06000BB7 RID: 2999 RVA: 0x000188AD File Offset: 0x00016AAD
	[CompilerGenerated]
	public static bool operator !=(ProbeRtt left, ProbeRtt right)
	{
		return !(left == right);
	}

	// Token: 0x06000BB8 RID: 3000 RVA: 0x000188B9 File Offset: 0x00016AB9
	[CompilerGenerated]
	public static bool operator ==(ProbeRtt left, ProbeRtt right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000BB9 RID: 3001 RVA: 0x000188C3 File Offset: 0x00016AC3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Probe>.Default.GetHashCode(this.<Probe>k__BackingField) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.<RoundTripMs>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsMeasured>k__BackingField);
	}

	// Token: 0x06000BBA RID: 3002 RVA: 0x00018903 File Offset: 0x00016B03
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ProbeRtt && this.Equals((ProbeRtt)obj);
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x0001891C File Offset: 0x00016B1C
	[CompilerGenerated]
	public bool Equals(ProbeRtt other)
	{
		return EqualityComparer<Probe>.Default.Equals(this.<Probe>k__BackingField, other.<Probe>k__BackingField) && EqualityComparer<int?>.Default.Equals(this.<RoundTripMs>k__BackingField, other.<RoundTripMs>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsMeasured>k__BackingField, other.<IsMeasured>k__BackingField);
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x00018971 File Offset: 0x00016B71
	[CompilerGenerated]
	public void Deconstruct(out Probe Probe, out int? RoundTripMs, out bool IsMeasured)
	{
		Probe = this.Probe;
		RoundTripMs = this.RoundTripMs;
		IsMeasured = this.IsMeasured;
	}
}
