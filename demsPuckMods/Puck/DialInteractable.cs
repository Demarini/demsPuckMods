using DG.Tweening;
using UnityEngine;

public class DialInteractable : Interactable
{
	[Header("Dial")]
	[SerializeField]
	private Transform knob;

	[SerializeField]
	private float sweepAngle = 270f;

	[SerializeField]
	private float turnSeconds = 0.15f;

	[SerializeField]
	private Ease turnEase = Ease.OutBack;

	private Quaternion restRotation;

	private float angle;

	private Tween turnMovement;

	protected override void Awake()
	{
		base.Awake();
		restRotation = knob.localRotation;
	}

	public void Show(DialNotches notches, int notch)
	{
		Turn(notch, notches.Count);
		SetLabel(notches.GetLabel(notch));
	}

	private void Turn(int notch, int notchCount)
	{
		float t = ((notchCount > 1) ? ((float)notch / (float)(notchCount - 1)) : 0f);
		float endValue = Mathf.Lerp(sweepAngle / 2f, (0f - sweepAngle) / 2f, t);
		turnMovement?.Kill();
		turnMovement = DOTween.To(() => angle, SetAngle, endValue, turnSeconds).SetEase(turnEase).SetLink(base.gameObject);
	}

	private void SetAngle(float newAngle)
	{
		angle = newAngle;
		knob.localRotation = restRotation * Quaternion.Euler(0f, 0f, angle);
	}
}
