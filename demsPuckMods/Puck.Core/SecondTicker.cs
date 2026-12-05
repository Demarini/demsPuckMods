using System;
using DG.Tweening;

public class SecondTicker
{
	private const float TickSeconds = 1f;

	private Tween tickTween;

	public bool IsRunning => tickTween.IsActive();

	public void Start(Action tick)
	{
		Stop();
		tickTween = DOVirtual.DelayedCall(1f, tick.Invoke).SetLoops(-1);
	}

	public void Stop()
	{
		tickTween?.Kill();
		tickTween = null;
	}
}
