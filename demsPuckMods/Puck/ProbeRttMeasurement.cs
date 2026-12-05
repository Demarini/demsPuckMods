using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200018F RID: 399
public readonly struct ProbeRttMeasurement : IEquatable<ProbeRttMeasurement>
{
	// Token: 0x17000234 RID: 564
	// (get) Token: 0x06000BBD RID: 3005 RVA: 0x0001898F File Offset: 0x00016B8F
	// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00018997 File Offset: 0x00016B97
	public ProbeRttMeasurementPhase Phase { get; set; }

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x06000BBF RID: 3007 RVA: 0x000189A0 File Offset: 0x00016BA0
	// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x000189A8 File Offset: 0x00016BA8
	public IReadOnlyList<ProbeRtt> Rtts { get; set; }

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x000189B1 File Offset: 0x00016BB1
	public bool IsInProgress
	{
		get
		{
			return this.Phase > ProbeRttMeasurementPhase.Idle;
		}
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x000189BC File Offset: 0x00016BBC
	public bool IsUnmeasured
	{
		get
		{
			return this.Rtts.Count == 0 && !this.IsInProgress;
		}
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x000189D6 File Offset: 0x00016BD6
	public ProbeRttMeasurement()
	{
		this.Phase = ProbeRttMeasurementPhase.Idle;
		this.Rtts = Array.Empty<ProbeRtt>();
	}

	// Token: 0x06000BC4 RID: 3012 RVA: 0x000189EA File Offset: 0x00016BEA
	public ProbeRtt[] GetRegionRtts()
	{
		return ProbeUtils.GetOnePerRegion<ProbeRtt>(this.Rtts, (ProbeRtt probeRtt) => probeRtt.Probe);
	}

	// Token: 0x06000BC5 RID: 3013 RVA: 0x00018A18 File Offset: 0x00016C18
	public bool TryGetRtt(string probeId, out ProbeRtt probeRtt)
	{
		for (int i = 0; i < this.Rtts.Count; i++)
		{
			if (!(this.Rtts[i].Probe.id != probeId))
			{
				probeRtt = this.Rtts[i];
				return true;
			}
		}
		probeRtt = default(ProbeRtt);
		return false;
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x00018A78 File Offset: 0x00016C78
	public ProbeRtt GetRtt(Probe probe)
	{
		ProbeRtt probeRtt;
		if (!this.TryGetRtt(probe.id, out probeRtt))
		{
			return new ProbeRtt(probe, null, false);
		}
		ProbeRtt result = probeRtt;
		result.Probe = probe;
		return result;
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x00018AB4 File Offset: 0x00016CB4
	public bool HasMeasured(IEnumerable<Probe> probes)
	{
		return probes.All((Probe probe) => this.GetRtt(probe).IsMeasured);
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x00018AE5 File Offset: 0x00016CE5
	public bool Equals(ProbeRttMeasurement other)
	{
		return this.Phase == other.Phase && this.Rtts.SequenceEqual(other.Rtts);
	}

	// Token: 0x06000BC9 RID: 3017 RVA: 0x00018B0A File Offset: 0x00016D0A
	public override int GetHashCode()
	{
		return HashCode.Combine<ProbeRttMeasurementPhase, int>(this.Phase, this.Rtts.Count);
	}

	// Token: 0x06000BCA RID: 3018 RVA: 0x00018B24 File Offset: 0x00016D24
	public override string ToString()
	{
		return string.Format("Phase: {0}, Rtts: [{1}]", this.Phase, string.Join(", ", this.Rtts.Select(delegate(ProbeRtt probeRtt)
		{
			int? num;
			return probeRtt.Probe.id + ": " + (((probeRtt.RoundTripMs != null) ? num.GetValueOrDefault().ToString() : null) ?? "-");
		})));
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x00018B7C File Offset: 0x00016D7C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Phase = ");
		builder.Append(this.Phase.ToString());
		builder.Append(", Rtts = ");
		builder.Append(this.Rtts);
		builder.Append(", IsInProgress = ");
		builder.Append(this.IsInProgress.ToString());
		builder.Append(", IsUnmeasured = ");
		builder.Append(this.IsUnmeasured.ToString());
		return true;
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x00018C18 File Offset: 0x00016E18
	[CompilerGenerated]
	public static bool operator !=(ProbeRttMeasurement left, ProbeRttMeasurement right)
	{
		return !(left == right);
	}

	// Token: 0x06000BCD RID: 3021 RVA: 0x00018C24 File Offset: 0x00016E24
	[CompilerGenerated]
	public static bool operator ==(ProbeRttMeasurement left, ProbeRttMeasurement right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x00018C2E File Offset: 0x00016E2E
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ProbeRttMeasurement && this.Equals((ProbeRttMeasurement)obj);
	}
}
