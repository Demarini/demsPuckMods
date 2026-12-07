using DG.Tweening;
using UnityEngine;

public class SlowMotionAudio
{
	private readonly MixerVolumes mixer;

	private Sequence sequence;

	private float targetScale = 1f;

	private float pitchFloor = 1f;

	private float scale = 1f;

	public SlowMotionAudio(MixerVolumes mixer)
	{
		this.mixer = mixer;
	}

	public void Start(SlowMotionStarted slowMotion)
	{
		targetScale = slowMotion.Scale;
		pitchFloor = slowMotion.AudioPitchFloor;
		sequence?.Kill();
		sequence = TweenUtils.RampHoldRamp(scale, slowMotion.Scale, 1f, slowMotion.RampInSeconds, slowMotion.HoldSeconds, slowMotion.RampOutSeconds, Ease.InQuad, Ease.OutQuad, ApplyScale).SetClock(Clock.App).SetTarget(this);
		sequence.OnComplete(delegate
		{
			ApplyScale(1f);
		});
		sequence.OnKill(delegate
		{
			sequence = null;
		});
	}

	public void Stop()
	{
		sequence?.Kill();
		ApplyScale(1f);
	}

	private void ApplyScale(float value)
	{
		scale = value;
		float depth = GetDepth(value);
		mixer.SetSlowMotionLowpassCutoff(GetLowpassCutoff(depth));
		mixer.SetSlowMotionPitch(Mathf.Lerp(1f, pitchFloor, depth));
	}

	private float GetDepth(float value)
	{
		if (!(targetScale < 1f))
		{
			return 0f;
		}
		return Mathf.InverseLerp(1f, targetScale, value);
	}

	private static float GetLowpassCutoff(float depth)
	{
		return Mathf.Exp(Mathf.Lerp(Mathf.Log(22000f), Mathf.Log(900f), depth));
	}
}
