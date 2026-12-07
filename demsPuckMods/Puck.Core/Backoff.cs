using System;
using DG.Tweening;

public class Backoff
{
	private Tween delayTween;

	private int attempts;

	public float GetNextDelaySeconds(BackoffDelays delays)
	{
		return (float)Math.Min((double)delays.BaseSeconds * Math.Pow(2.0, attempts), delays.MaxSeconds);
	}

	public void Run(Action action, BackoffDelays delays)
	{
		float nextDelaySeconds = GetNextDelaySeconds(delays);
		attempts++;
		delayTween?.Kill();
		delayTween = TimeManager.Delay(nextDelaySeconds, action.Invoke, Clock.Real);
	}

	public void Reset()
	{
		delayTween?.Kill();
		delayTween = null;
		attempts = 0;
	}
}
