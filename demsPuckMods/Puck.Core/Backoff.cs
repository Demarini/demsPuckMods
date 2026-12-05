using System;
using DG.Tweening;

public class Backoff
{
	private readonly float baseDelaySeconds;

	private readonly float maxDelaySeconds;

	private Tween delayTween;

	private int attempts;

	public float NextDelaySeconds => (float)Math.Min((double)baseDelaySeconds * Math.Pow(2.0, attempts), maxDelaySeconds);

	public Backoff(float baseDelaySeconds, float maxDelaySeconds)
	{
		this.baseDelaySeconds = baseDelaySeconds;
		this.maxDelaySeconds = maxDelaySeconds;
	}

	public void Run(Action action)
	{
		float nextDelaySeconds = NextDelaySeconds;
		attempts++;
		delayTween?.Kill();
		delayTween = DOVirtual.DelayedCall(nextDelaySeconds, action.Invoke);
	}

	public void Reset()
	{
		delayTween?.Kill();
		delayTween = null;
		attempts = 0;
	}
}
