using DG.Tweening;
using UnityEngine;

public class ToggleInteractable : Interactable
{
	[Header("Toggle")]
	[SerializeField]
	private Renderer indicator;

	[SerializeField]
	private Material onMaterial;

	[SerializeField]
	private Material offMaterial;

	[SerializeField]
	private Transform pressable;

	[SerializeField]
	private float pressDepth = 0.008f;

	[SerializeField]
	private float pressSeconds = 0.08f;

	[SerializeField]
	private Ease pressEase = Ease.OutQuad;

	[SerializeField]
	private float releaseSeconds = 0.12f;

	[SerializeField]
	private Ease releaseEase = Ease.OutBack;

	[SerializeField]
	private string labelWhenOn = "OFF";

	[SerializeField]
	private string labelWhenOff = "ON";

	private Vector3 releasedPosition;

	private Vector3 pressedPosition;

	private Tween pressMovement;

	protected override void Awake()
	{
		base.Awake();
		if ((bool)pressable)
		{
			releasedPosition = pressable.localPosition;
			pressedPosition = releasedPosition + pressable.parent.InverseTransformVector(-base.transform.forward * pressDepth);
		}
	}

	public void SetOn(bool isOn)
	{
		if ((bool)indicator)
		{
			indicator.sharedMaterial = (isOn ? onMaterial : offMaterial);
		}
		if ((bool)pressable)
		{
			pressMovement?.Kill();
			pressMovement = (isOn ? pressable.DOLocalMove(pressedPosition, pressSeconds).SetEase(pressEase) : pressable.DOLocalMove(releasedPosition, releaseSeconds).SetEase(releaseEase));
			pressMovement.SetLink(base.gameObject);
		}
		SetLabel(isOn ? labelWhenOn : labelWhenOff);
	}
}
