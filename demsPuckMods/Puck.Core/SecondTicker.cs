using System;
using DG.Tweening;

public class SecondTicker
{
	private const float TickSeconds = 1f;

	private readonly Clock clock;

	private Tween tickTween;

	public bool IsRunning => tickTween.IsActive();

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
