public readonly record struct ProbeRtt(Probe Probe, int? RoundTripMs, bool IsMeasured)
{
	public bool IsWithin(int maxRtt)
	{
		if (RoundTripMs.HasValue)
		{
			return RoundTripMs.Value <= maxRtt;
		}
		return false;
	}
}
