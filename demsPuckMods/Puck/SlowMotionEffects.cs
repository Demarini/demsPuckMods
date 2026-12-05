using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200025F RID: 607
public class SlowMotionEffects : MonoBehaviour
{
	// Token: 0x06001344 RID: 4932 RVA: 0x0002D46F File Offset: 0x0002B66F
	private void Awake()
	{
		this.eventListener.Subscribe<SlowMotionStarted>(new Action<SlowMotionStarted>(this.OnSlowMotionStarted));
		this.eventListener.Subscribe<SlowMotionStopped>(new Action<SlowMotionStopped>(this.OnSlowMotionStopped));
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x0002D49F File Offset: 0x0002B69F
	private void OnDestroy()
	{
		Sequence sequence = this.cameraPunchSequence;
		if (sequence != null)
		{
			sequence.Kill(false);
		}
		this.ApplyCameraPunch(0f);
		this.eventListener.Dispose();
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x0002D4CC File Offset: 0x0002B6CC
	private void OnSlowMotionStarted(SlowMotionStarted message)
	{
		float rampInSeconds = message.RampInSeconds;
		float holdSeconds = message.HoldSeconds;
		float rampOutSeconds = message.RampOutSeconds;
		float duration = rampInSeconds + holdSeconds;
		this.slowMotionCameraFovPunch = message.CameraFovPunch;
		Sequence sequence = this.cameraPunchSequence;
		if (sequence != null)
		{
			sequence.Kill(false);
		}
		if (this.slowMotionCameraFovPunch > 0f)
		{
			this.cameraPunchSequence = DOTween.Sequence().SetUpdate(true).SetTarget(this);
			this.cameraPunchSequence.Append(DOVirtual.Float(this.slowMotionCameraAmount, 1f, duration, new TweenCallback<float>(this.ApplyCameraPunch)).SetEase(Ease.InOutSine));
			this.cameraPunchSequence.Append(DOVirtual.Float(1f, 0f, rampOutSeconds, new TweenCallback<float>(this.ApplyCameraPunch)).SetEase(Ease.InOutSine));
			this.cameraPunchSequence.OnComplete(delegate
			{
				this.ApplyCameraPunch(0f);
			});
			this.cameraPunchSequence.OnKill(delegate
			{
				this.cameraPunchSequence = null;
			});
			return;
		}
		this.ApplyCameraPunch(0f);
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x0002D5D2 File Offset: 0x0002B7D2
	private void OnSlowMotionStopped(SlowMotionStopped message)
	{
		Sequence sequence = this.cameraPunchSequence;
		if (sequence != null)
		{
			sequence.Kill(false);
		}
		this.ApplyCameraPunch(0f);
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x0002D5F4 File Offset: 0x0002B7F4
	private void ApplyCameraPunch(float amount)
	{
		this.slowMotionCameraAmount = amount;
		BaseCamera activeCamera = CameraManager.GetActiveCamera();
		if (activeCamera == null || activeCamera.Type == GameCameraType.Spectator)
		{
			return;
		}
		activeCamera.SetFieldOfView(SettingsManager.Fov - this.slowMotionCameraFovPunch * amount);
	}

	// Token: 0x040006EC RID: 1772
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040006ED RID: 1773
	private Sequence cameraPunchSequence;

	// Token: 0x040006EE RID: 1774
	private float slowMotionCameraFovPunch;

	// Token: 0x040006EF RID: 1775
	private float slowMotionCameraAmount;
}
