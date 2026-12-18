using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class ChristmasPresent : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private Transform model;

	[SerializeField]
	private ParticleSystem burst;

	[Header("Hits")]
	[SerializeField]
	[Min(1f)]
	private int minHits = 3;

	[SerializeField]
	[Min(1f)]
	private int maxHits = 5;

	[SerializeField]
	private float hitBumpMultiplier = 1.4f;

	[Header("Bumps")]
	[SerializeField]
	private float bumpSpeed = 0.7f;

	[SerializeField]
	[Range(0f, 1f)]
	private float minBumpStrength = 0.5f;

	[SerializeField]
	[Min(1f)]
	private int minBumpsPerBurst = 2;

	[SerializeField]
	[Min(1f)]
	private int maxBumpsPerBurst = 4;

	[SerializeField]
	private float minBumpGapSeconds = 0.15f;

	[SerializeField]
	private float maxBumpGapSeconds = 0.35f;

	[SerializeField]
	private float maxPauseSeconds = 30f;

	[Header("Break")]
	[SerializeField]
	private float swellScale = 1.15f;

	[SerializeField]
	private float swellSeconds = 0.1f;

	private BoxCollider boxCollider;

	private Rigidbody body;

	private int remainingHits;

	private Tween bumpDelay;

	public bool IsBroken { get; private set; }

	public bool HasHitsLeft => remainingHits > 0;

	public ShopOffer Offer { get; private set; }

	public Vector3 Center => boxCollider.bounds.center;

	public int MaxHits => maxHits;

	private void Awake()
	{
		boxCollider = GetComponent<BoxCollider>();
		body = GetComponent<Rigidbody>();
		remainingHits = Random.Range(minHits, maxHits + 1);
	}

	public void Fill(ShopOffer offer)
	{
		Offer = offer;
	}

	public bool TryGetHitDistance(Ray ray, out float distance)
	{
		RaycastHit hitInfo;
		bool num = boxCollider.Raycast(ray, out hitInfo, float.PositiveInfinity);
		distance = hitInfo.distance;
		if (num)
		{
			return !IsBroken;
		}
		return false;
	}

	public void Hit()
	{
		Bump(bumpSpeed * hitBumpMultiplier);
		remainingHits--;
	}

	public void Break(TweenCallback onBurst)
	{
		IsBroken = true;
		boxCollider.enabled = false;
		body.isKinematic = true;
		bumpDelay?.Kill();
		DOTween.Sequence().Append(model.DOScale(model.localScale * swellScale, swellSeconds).SetEase(Ease.OutQuad)).AppendCallback(Burst)
			.AppendCallback(onBurst)
			.SetLink(base.gameObject);
	}

	public void SetBumping(bool isBumping)
	{
		if (!IsBroken)
		{
			bumpDelay?.Kill();
			if (isBumping)
			{
				PauseBeforeBurst();
			}
		}
	}

	private void Burst()
	{
		model.gameObject.SetActive(value: false);
		burst.Play();
	}

	private void PauseBeforeBurst()
	{
		DelayBump(Random.Range(0f, maxPauseSeconds), Random.Range(minBumpsPerBurst, maxBumpsPerBurst + 1));
	}

	private void DelayBump(float delaySeconds, int remainingBumps)
	{
		bumpDelay = TimeManager.Delay(delaySeconds, delegate
		{
			BumpInBurst(remainingBumps);
		}, Clock.Game).SetLink(base.gameObject);
	}

	private void BumpInBurst(int remainingBumps)
	{
		Bump(bumpSpeed * Random.Range(minBumpStrength, 1f));
		if (remainingBumps > 1)
		{
			DelayBump(Random.Range(minBumpGapSeconds, maxBumpGapSeconds), remainingBumps - 1);
		}
		else
		{
			PauseBeforeBurst();
		}
	}

	private void Bump(float speed)
	{
		body.AddForceAtPosition(Vector3.up * (speed * body.mass), GetRandomPointInside(), ForceMode.Impulse);
	}

	private Vector3 GetRandomPointInside()
	{
		Vector3 b = new Vector3(Random.value - 0.5f, Random.value - 0.5f, Random.value - 0.5f);
		return base.transform.TransformPoint(boxCollider.center + Vector3.Scale(boxCollider.size, b));
	}
}
