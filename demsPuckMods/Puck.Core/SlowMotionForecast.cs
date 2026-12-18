using System;
using DG.Tweening;

public class SlowMotionForecast : IDisposable
{
	private const float StepSeconds = 0.005f;

	private float timeScale = 1f;

	private Sequence slowMotionSequence;

	private float slowMotionStartedAt;

	public float AppSeconds { get; private set; }

	public float GameSeconds { get; private set; }

	public void StartSlowMotion(SlowMotion slowMotion)
	{
		slowMotionSequence?.Kill();
		slowMotionSequence = slowMotion.RampScale(timeScale, delegate(float value)
		{
			timeScale = value;
		}).SetAutoKill(autoKillOnCompletion: false).Pause();
		slowMotionStartedAt = AppSeconds;
	}

	public void AdvanceToAppSeconds(float appSeconds)
	{
		while (AppSeconds < appSeconds)
		{
			Step();
		}
	}

	public void AdvanceToGameSeconds(float gameSeconds)
	{
		while (GameSeconds < gameSeconds)
		{
			Step();
		}
	}

	public void Dispose()
	{
		slowMotionSequence?.Kill();
	}

	private void Step()
	{
		AppSeconds += 0.005f;
		slowMotionSequence?.Goto(AppSeconds - slowMotionStartedAt);
		GameSeconds += 0.005f * timeScale;
	}
}
