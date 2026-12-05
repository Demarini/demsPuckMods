using System;
using DG.Tweening;

public class Debouncer
{
	private readonly float delaySeconds;

	private Tween delayTween;

	private Action pendingAction;

	public bool IsPending => delayTween.IsActive();

	public Debouncer(float delaySeconds)
	{
		this.delaySeconds = delaySeconds;
	}

	public void Run(Action action)
	{
		Cancel();
		pendingAction = action;
		delayTween = DOVirtual.DelayedCall(delaySeconds, RunPendingAction);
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
