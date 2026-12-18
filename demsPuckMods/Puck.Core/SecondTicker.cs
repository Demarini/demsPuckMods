using System;
using DG.Tweening;

public class SecondTicker
{
	public const float TickSeconds = 1f;

	private readonly Clock clock;

	private Tween tickTween;

	public bool IsRunning => tickTween.IsActive();

	public float SecondsUntilTick
	{
		get
		{
			if (!IsRunning)
			{
				return 1f;
			}
			return 1f - tickTween.Elapsed(includeLoops: false);
		}
	}

	public SecondTicker(Clock clock)
	{
		this.clock = clock;
	}

	public void Start(Action tick)
	{
		Stop();
		tickTween = TimeManager.Delay(1f, tick.Invoke, clock).SetLoops(-1);
	}

	public void Stop()
	{
		tickTween?.Kill();
		tickTween = null;
	}
}
