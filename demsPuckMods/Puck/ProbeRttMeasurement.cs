using System;
using System.Collections.Generic;
using System.Linq;

public readonly record struct ProbeRttMeasurement()
{
	public ProbeRttMeasurementPhase Phase { get; init; } = ProbeRttMeasurementPhase.Idle;

	public IReadOnlyList<ProbeRtt> Rtts { get; init; } = Array.Empty<ProbeRtt>();

	public bool IsInProgress => Phase != ProbeRttMeasurementPhase.Idle;

	public bool IsUnmeasured
	{
		get
		{
			if (Rtts.Count == 0)
			{
				return !IsInProgress;
			}
			return false;
		}
	}

	public ProbeRtt[] GetRegionRtts()
	{
		return ProbeUtils.GetOnePerRegion(Rtts, (ProbeRtt probeRtt) => probeRtt.Probe);
	}

	public bool TryGetRtt(string probeId, out ProbeRtt probeRtt)
	{
		for (int i = 0; i < Rtts.Count; i++)
		{
			if (!(Rtts[i].Probe.id != probeId))
			{
				probeRtt = Rtts[i];
				return true;
			}
		}
		probeRtt = default(ProbeRtt);
		return false;
	}

	public ProbeRtt GetRtt(Probe probe)
	{
		if (!TryGetRtt(probe.id, out var probeRtt))
		{
			return new ProbeRtt(probe, null, IsMeasured: false);
		}
		return probeRtt with
		{
			Probe = probe
		};
	}

	public bool HasMeasured(IEnumerable<Probe> probes)
	{
		ProbeRttMeasurement measurement = this;
		return probes.All((Probe probe) => measurement.GetRtt(probe).IsMeasured);
	}

	public bool Equals(ProbeRttMeasurement other)
	{
		if (Phase == other.Phase)
		{
			return Rtts.SequenceEqual(other.Rtts);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Phase, Rtts.Count);
	}

	public override string ToString()
	{
		return string.Format("Phase: {0}, Rtts: [{1}]", Phase, string.Join(", ", Rtts.Select((ProbeRtt probeRtt) => probeRtt.Probe.id + ": " + (probeRtt.RoundTripMs?.ToString() ?? "-"))));
	}
}
