using System;
using DG.Tweening;

public class Debouncer
{
	private readonly float delaySeconds;

	private readonly Clock clock;

	private Tween delayTween;

	private Action pendingAction;

	public bool IsPending => delayTween.IsActive();

	public Debouncer(float delaySeconds, Clock clock)
	{
		this.delaySeconds = delaySeconds;
		this.clock = clock;
	}

	public void Run(Action action)
	{
		Cancel();
		pendingAction = action;
		delayTween = TimeManager.Delay(delaySeconds, RunPendingAction, clock);
	}

	public void Flush()
	{
		if (IsPending)
		{
			RunPendingAction();
		}
	}

	public void Cancel()
	{
		delayTween?.Kill();
		delayTween = null;
		pendingAction = null;
	}

	private void RunPendingAction()
	{
		Action action = pendingAction;
		Cancel();
		action();
	}
}
