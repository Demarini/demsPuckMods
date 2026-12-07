using DG.Tweening;
using UnityEngine;

public class LeverInteractable : Interactable
{
	[Header("Lever")]
	[SerializeField]
	private Transform lever;

	[SerializeField]
	private LeverMode mode;

	[SerializeField]
	private float pullAngle = 30f;

	[SerializeField]
	private float pullSeconds = 0.2f;

	[SerializeField]
	private Ease pullEase = Ease.InBack;

	[SerializeField]
	private float returnSeconds = 0.3f;

	[SerializeField]
	private Ease returnEase = Ease.OutBounce;

	private Quaternion upRotation;

	private Sequence movement;

	public Transform Lever => lever;

	public LeverMode Mode => mode;

	public bool IsDown { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		upRotation = lever.localRotation;
	}

	public void Pull()
	{
		if (mode == LeverMode.Toggle)
		{
			SetDown(!IsDown);
		}
		else
		{
			Move(DOTween.Sequence().Append(MoveDown()).Append(MoveUp()));
		}
	}

	public void SetDown(bool isDown)
	{
		if (IsDown != isDown)
		{
			IsDown = isDown;
			Move(DOTween.Sequence().Append(isDown ? MoveDown() : MoveUp()));
		}
	}

	private Tween MoveDown()
	{
		return lever.DOLocalRotateQuaternion(upRotation * Quaternion.Euler(pullAngle, 0f, 0f), pullSeconds).SetEase(pullEase);
	}

	private Tween MoveUp()
	{
		return lever.DOLocalRotateQuaternion(upRotation, returnSeconds).SetEase(returnEase);
	}

	private void Move(Sequence next)
	{
		movement?.Kill();
		movement = next.SetLink(base.gameObject);
	}
}
