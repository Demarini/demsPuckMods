using DG.Tweening;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIItemReveal : UIView
{
	private const float GlowSeconds = 2.5f;

	private const float DimmedGlowOpacity = 0.85f;

	private const float SmallGlowScale = 0.95f;

	private VisualElement glow;

	private ModelPreview preview;

	private Turntable turntable;

	private Label nameLabel;

	private Label typeLabel;

	private UITransitionPlayer contentTransitionPlayer;

	private int? shownItemId;

	private ItemModel model;

	private Tween glowTween;

	private Tween showTween;

	public override bool BlocksGameInput => base.IsVisible;

	protected override UITransition ShowTransition => FadeTransition.Default;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.LockerRoom && GlobalStateManager.RevealedItemId.HasValue)
			{
				return !GlobalStateManager.PendingMmrResult.HasValue;
			}
			return false;
		}
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<RevealedItemIdChanged>(OnRevealedItemIdChanged);
	}

	public override void OnDestroy()
	{
		KillTweens();
		RemoveModel();
		base.OnDestroy();
	}

	protected override void Initialize()
	{
		base.Initialize();
		KillTweens();
		glow = base.View.Q("Glow");
		preview = base.View.Q<ModelPreview>("Preview");
		turntable = new Turntable(preview);
		nameLabel = base.View.Q<Label>("NameLabel");
		typeLabel = base.View.Q<Label>("TypeLabel");
		contentTransitionPlayer = new UITransitionPlayer(base.View.Q("Content"));
		base.View.Q("ContinueUniversalButtonContainer").Q<UniversalButton>().clicked += Dismiss;
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			turntable.Update(TimeManager.AppDeltaTime);
		}
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		contentTransitionPlayer.HideAtOnce();
		StartGlow();
		PlayRevealSound();
		showTween = TimeManager.Delay(0.2f, ShowItem, Clock.App);
	}

	protected override void HandleHidden()
	{
		base.HandleHidden();
		KillTweens();
		RemoveModel();
		shownItemId = null;
	}

	protected internal override bool HandleCancel()
	{
		if (!base.IsVisible)
		{
			return base.HandleCancel();
		}
		Dismiss();
		return true;
	}

	private void KillTweens()
	{
		contentTransitionPlayer?.Kill();
		glowTween?.Kill();
		showTween?.Kill();
	}

	private void StartGlow()
	{
		glowTween = DOVirtual.Float(0f, 1f, 2.5f, ShowGlow).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo)
			.SetClock(Clock.App);
	}

	private void ShowGlow(float strength)
	{
		float num = Mathf.Lerp(0.95f, 1f, strength);
		glow.style.opacity = Mathf.Lerp(0.85f, 1f, strength);
		glow.style.scale = new Scale(new Vector2(num, num));
	}

	private void ShowItem()
	{
		int? revealedItemId = GlobalStateManager.RevealedItemId;
		if (revealedItemId.HasValue)
		{
			int valueOrDefault = revealedItemId.GetValueOrDefault();
			Item itemById = ItemManager.GetItemById(valueOrDefault);
			nameLabel.text = itemById?.name.ToUpperInvariant() ?? string.Empty;
			typeLabel.text = ItemUtils.GetTypeName(itemById?.type);
			ShowModel(itemById);
			shownItemId = valueOrDefault;
			contentTransitionPlayer.Show(FadeTransition.Default);
		}
	}

	private static void PlayRevealSound()
	{
		EventManager.Trigger(new UISoundPlayRequested(UISound.Reveal));
	}

	private void ShowModel(Item item)
	{
		RemoveModel();
		preview.visible = false;
		ItemModel prefab = ItemModelCatalog.GetPrefab(item);
		if ((bool)prefab)
		{
			model = ModelPreviewManager.CreateSource(prefab);
			model.Show(item);
			turntable.Reset();
			preview.SceneFieldOfView = SettingsManager.Fov;
			preview.Prefab = model.gameObject;
			preview.visible = true;
		}
	}

	private void RemoveModel()
	{
		if ((bool)model)
		{
			preview.Prefab = null;
			ModelPreviewManager.DestroySource(model);
			model = null;
		}
	}

	private void Dismiss()
	{
		if (shownItemId == GlobalStateManager.RevealedItemId)
		{
			EventManager.Trigger<ItemRevealDismissRequested>();
		}
	}

	private void OnRevealedItemIdChanged(RevealedItemIdChanged message)
	{
		shownItemId = null;
		if (base.IsVisible && message.NewRevealedItemId.HasValue)
		{
			showTween?.Kill();
			PlayRevealSound();
			contentTransitionPlayer.Hide(FadeTransition.Default, ShowItem);
		}
	}
}
