using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[DisallowMultipleComponent]
public class ChristmasPresents : MonoBehaviour
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ChristmasPresents");

	private readonly EventListener eventListener = new EventListener();

	[Header("References")]
	[SerializeField]
	private List<ChristmasPresent> presents = new List<ChristmasPresent>();

	[SerializeField]
	private AudioSource hitAudioSource;

	[SerializeField]
	private AudioSource breakAudioSource;

	[Header("Sounds")]
	[SerializeField]
	private AudioClip hitSound;

	[SerializeField]
	private float minHitPitch = 0.85f;

	[SerializeField]
	private float maxHitPitch = 1.15f;

	[SerializeField]
	[Range(0f, 1f)]
	private float minHitVolume = 0.7f;

	[SerializeField]
	private List<AudioClip> breakSounds = new List<AudioClip>();

	public IReadOnlyList<ChristmasPresent> Presents => presents;

	public bool IsFilled { get; private set; }

	private static bool IsOnMainMenu => GlobalStateManager.UINavigation.Screen == UIScreen.MainMenu;

	private void Awake()
	{
		eventListener.Subscribe<ItemCatalogPhaseChanged>(OnItemCatalogPhaseChanged);
		eventListener.Subscribe<PlayerClaimOfferResponded>(OnPlayerClaimOfferResponded);
		eventListener.Subscribe<UINavigationChanged>(OnUINavigationChanged);
	}

	private void OnEnable()
	{
		if (!IsFilled)
		{
			SetWatchingShop(isWatching: true);
		}
	}

	private void OnDisable()
	{
		if (!IsFilled)
		{
			SetWatchingShop(isWatching: false);
		}
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void Update()
	{
		if (IsFilled && IsOnMainMenu && !GlobalStateManager.IsMouseOverUI && InputManager.ClickAction.WasPressedThisFrame() && TryGetPointedPresent(out var pointedPresent))
		{
			HitPresent(pointedPresent);
		}
	}

	private static void SetWatchingShop(bool isWatching)
	{
		EventManager.Trigger(new ItemShopWatchChangeRequested("ChristmasPresents", isWatching));
	}

	private void Fill()
	{
		IsFilled = true;
		SetWatchingShop(isWatching: false);
		List<ShopOffer> claimOffers = ItemManager.GetClaimOffers();
		List<ChristmasPresent> list = presents.OrderBy((ChristmasPresent _) => Random.value).ToList();
		if (claimOffers.Count > presents.Count)
		{
			Logger.Warning($"Only {presents.Count} of {claimOffers.Count} claimable offers fit in the presents");
		}
		for (int num = 0; num < Mathf.Min(claimOffers.Count, list.Count); num++)
		{
			list[num].Fill(claimOffers[num]);
		}
		SetBumping(IsOnMainMenu);
	}

	private void SetBumping(bool isBumping)
	{
		foreach (ChristmasPresent present in presents)
		{
			present.SetBumping(isBumping);
		}
	}

	private bool TryGetPointedPresent(out ChristmasPresent pointedPresent)
	{
		pointedPresent = null;
		BaseCamera activeCamera = CameraManager.GetActiveCamera();
		if (!activeCamera)
		{
			return false;
		}
		Ray ray = activeCamera.UnityCamera.ScreenPointToRay(InputManager.PointAction.ReadValue<Vector2>());
		float num = float.PositiveInfinity;
		foreach (ChristmasPresent present in presents)
		{
			if (present.TryGetHitDistance(ray, out var distance) && !(distance >= num))
			{
				pointedPresent = present;
				num = distance;
			}
		}
		return pointedPresent;
	}

	private void HitPresent(ChristmasPresent present)
	{
		present.Hit();
		PlayHitSound();
		if (!present.HasHitsLeft)
		{
			BreakPresent(present);
		}
	}

	private void PlayHitSound()
	{
		hitAudioSource.pitch = Random.Range(minHitPitch, maxHitPitch);
		hitAudioSource.PlayOneShot(hitSound, Random.Range(minHitVolume, 1f));
	}

	private void PlayBreakSound()
	{
		breakAudioSource.PlayOneShot(breakSounds[Random.Range(0, breakSounds.Count)]);
	}

	private void BreakPresent(ChristmasPresent present)
	{
		present.Break(delegate
		{
			PlayBreakSound();
			ClaimOffer(present);
		});
	}

	private static void ClaimOffer(ChristmasPresent present)
	{
		if (present.Offer != null)
		{
			EventManager.Trigger(new ItemClaimRequested(present.Offer));
		}
	}

	private void OnItemCatalogPhaseChanged(ItemCatalogPhaseChanged message)
	{
		if (base.isActiveAndEnabled && !IsFilled && message.NewItemCatalogPhase == ItemCatalogPhase.Idle)
		{
			Fill();
		}
	}

	private void OnPlayerClaimOfferResponded(PlayerClaimOfferResponded message)
	{
		if (!message.Response.success)
		{
			Logger.Warning($"Failed to claim offer {message.Request.offerId}: {message.Response.errorData?.message}");
		}
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		if (IsFilled && message.OldUINavigation.Screen != message.NewUINavigation.Screen)
		{
			SetBumping(IsOnMainMenu);
		}
	}
}
