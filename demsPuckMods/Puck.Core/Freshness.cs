using UnityEngine;

public class Freshness
{
	private readonly float maxAgeSeconds;

	private double renewedAt = double.NegativeInfinity;

	public bool IsStale => Time.realtimeSinceStartupAsDouble - renewedAt >= (double)maxAgeSeconds;

	public Freshness(float maxAgeSeconds)
	{
		this.maxAgeSeconds = maxAgeSeconds;
	}

	public void Renew()
	{
		renewedAt = Time.realtimeSinceStartupAsDouble;
	}

	public void Expire()
	{
		renewedAt = double.NegativeInfinity;
	}
}
