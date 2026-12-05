using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200006C RID: 108
public class SlowMotionAudio
{
	// Token: 0x06000370 RID: 880 RVA: 0x0000ADD8 File Offset: 0x00008FD8
	public SlowMotionAudio(MixerVolumes mixer)
	{
		this.mixer = mixer;
	}

	// Token: 0x06000371 RID: 881 RVA: 0x0000AE08 File Offset: 0x00009008
	public void Start(SlowMotionStarted slowMotion)
	{
		this.targetScale = slowMotion.Scale;
		this.pitchFloor = slowMotion.AudioPitchFloor;
		Sequence sequence = this.sequence;
		if (sequence != null)
		{
			sequence.Kill(false);
		}
		this.sequence = TweenUtils.RampHoldRamp(this.scale, slowMotion.Scale, 1f, slowMotion.RampInSeconds, slowMotion.HoldSeconds, slowMotion.RampOutSeconds, Ease.InQuad, Ease.OutQuad, new TweenCallback<float>(this.ApplyScale)).SetTarget(this);
		this.sequence.OnComplete(delegate
		{
			this.ApplyScale(1f);
		});
		this.sequence.OnKill(delegate
		{
			this.sequence = null;
		});
	}

	// Token: 0x06000372 RID: 882 RVA: 0x0000AEB7 File Offset: 0x000090B7
	public void Stop()
	{
		Sequence sequence = this.sequence;
		if (sequence != null)
		{
			sequence.Kill(false);
		}
		this.ApplyScale(1f);
	}

	// Token: 0x06000373 RID: 883 RVA: 0x0000AED8 File Offset: 0x000090D8
	private void ApplyScale(float value)
	{
		this.scale = value;
		float depth = this.GetDepth(value);
		this.mixer.SetSlowMotionLowpassCutoff(SlowMotionAudio.GetLowpassCutoff(depth));
		this.mixer.SetSlowMotionPitch(Mathf.Lerp(1f, this.pitchFloor, depth));
	}

	// Token: 0x06000374 RID: 884 RVA: 0x0000AF21 File Offset: 0x00009121
	private float GetDepth(float value)
	{
		if (this.targetScale >= 1f)
		{
			return 0f;
		}
		return Mathf.InverseLerp(1f, this.targetScale, value);
	}

	// Token: 0x06000375 RID: 885 RVA: 0x0000AF47 File Offset: 0x00009147
	private static float GetLowpassCutoff(float depth)
	{
		return Mathf.Exp(Mathf.Lerp(Mathf.Log(22000f), Mathf.Log(900f), depth));
	}

	// Token: 0x040001B0 RID: 432
	private readonly MixerVolumes mixer;

	// Token: 0x040001B1 RID: 433
	private Sequence sequence;

	// Token: 0x040001B2 RID: 434
	private float targetScale = 1f;

	// Token: 0x040001B3 RID: 435
	private float pitchFloor = 1f;

	// Token: 0x040001B4 RID: 436
	private float scale = 1f;
}
