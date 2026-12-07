using UnityEngine;

public class Freshness
{
	private double staleAt = double.NegativeInfinity;

	public bool IsStale => Time.realtimeSinceStartupAsDouble >= staleAt;

	public void Renew(float maxAgeSeconds)
	{
		staleAt = Time.realtimeSinceStartupAsDouble + (double)maxAgeSeconds;
	}

	public void Expire()
	{
		staleAt = double.NegativeInfinity;
	}
}
