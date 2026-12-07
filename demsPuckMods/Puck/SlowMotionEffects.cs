using DG.Tweening;
using UnityEngine;

public class SlowMotionEffects : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	private Sequence cameraPunchSequence;

	private float slowMotionCameraFovPunch;

	private float slowMotionCameraAmount;

	private void Awake()
	{
		eventListener.Subscribe<SlowMotionStarted>(OnSlowMotionStarted);
		eventListener.Subscribe<SlowMotionStopped>(OnSlowMotionStopped);
	}

	private void OnDestroy()
	{
		cameraPunchSequence?.Kill();
		ApplyCameraPunch(0f);
		eventListener.Dispose();
	}

	private void OnSlowMotionStarted(SlowMotionStarted message)
	{
		float rampInSeconds = message.RampInSeconds;
		float holdSeconds = message.HoldSeconds;
		float rampOutSeconds = message.RampOutSeconds;
		float duration = rampInSeconds + holdSeconds;
		slowMotionCameraFovPunch = message.CameraFovPunch;
		cameraPunchSequence?.Kill();
		if (slowMotionCameraFovPunch > 0f)
		{
			cameraPunchSequence = DOTween.Sequence().SetClock(Clock.App).SetTarget(this);
			cameraPunchSequence.Append(DOVirtual.Float(slowMotionCameraAmount, 1f, duration, ApplyCameraPunch).SetEase(Ease.InOutSine));
			cameraPunchSequence.Append(DOVirtual.Float(1f, 0f, rampOutSeconds, ApplyCameraPunch).SetEase(Ease.InOutSine));
			cameraPunchSequence.OnComplete(delegate
			{
				ApplyCameraPunch(0f);
			});
			cameraPunchSequence.OnKill(delegate
			{
				cameraPunchSequence = null;
			});
		}
		else
		{
			ApplyCameraPunch(0f);
		}
	}

	private void OnSlowMotionStopped(SlowMotionStopped message)
	{
		cameraPunchSequence?.Kill();
		ApplyCameraPunch(0f);
	}

	private void ApplyCameraPunch(float amount)
	{
		slowMotionCameraAmount = amount;
		BaseCamera activeCamera = CameraManager.GetActiveCamera();
		if (!(activeCamera == null) && activeCamera.Type != GameCameraType.Spectator)
		{
			activeCamera.SetFieldOfView(SettingsManager.Fov - slowMotionCameraFovPunch * amount);
		}
	}
}
