using DG.Tweening;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIMmrResult : UIView
{
	public const float LowTickPitch = 1f;

	public const float HighTickPitch = 2f;

	public const float CountSeconds = 5f;

	private const string IncreaseHeadline = "RATING INCREASED";

	private const string DecreaseHeadline = "RATING DECREASED";

	private const string TierUnlockedHeadline = "TIER UNLOCKED";

	private const string TierUnlockedClass = "tierUnlocked";

	private const float CountDelaySeconds = 0.4f;

	private const float FlashOpacity = 0.4f;

	private const float FlashSeconds = 0.5f;

	private const float PunchScale = 1.06f;

	private const float PunchSeconds = 0.35f;

	private VisualElement flash;

	private Label headlineLabel;

	private Mmr mmr;

	private Tween countTween;

	private Tween flashTween;

	private Tween punchTween;

	public override bool BlocksGameInput => base.IsVisible;

	protected override UITransition ShowTransition => FadeTransition.Default;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.LockerRoom)
			{
				return GlobalStateManager.PendingMmrResult.HasValue;
			}
			return false;
		}
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PendingMmrResultChanged>(OnPendingMmrResultChanged);
	}

	public override void OnDestroy()
	{
		KillResultTweens();
		base.OnDestroy();
	}

	protected override void Initialize()
	{
		base.Initialize();
		KillResultTweens();
		flash = base.View.Q("Flash");
		headlineLabel = base.View.Q<Label>("HeadlineLabel");
		mmr = base.View.Q<Mmr>();
		base.View.Q("ContinueUniversalButtonContainer").Q<UniversalButton>().clicked += Dismiss;
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		MmrResult? pendingMmrResult = GlobalStateManager.PendingMmrResult;
		if (pendingMmrResult.HasValue)
		{
			MmrResult valueOrDefault = pendingMmrResult.GetValueOrDefault();
			StartCount(valueOrDefault);
		}
	}

	protected override void HandleHidden()
	{
		base.HandleHidden();
		KillResultTweens();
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

	private static float GetTickPitch(float countedFraction, bool isRising)
	{
		if (!isRising)
		{
			return Mathf.Lerp(2f, 1f, countedFraction);
		}
		return Mathf.Lerp(1f, 2f, countedFraction);
	}

	private void StartCount(MmrResult result)
	{
		KillResultTweens();
		flash.style.opacity = 0f;
		mmr.style.scale = StyleKeyword.Null;
		mmr.Change = result.Change;
		ShowValue(result.OldMmr, result);
		EventManager.Trigger(new UISoundPlayRequested(UISound.Whoosh));
		countTween = CreateCount(result.OldMmr, result).SetDelay(0.4f);
		EventManager.Trigger<MmrResultRevealed>();
	}

	private void ContinueCount(MmrResult result)
	{
		int value = mmr.Value.Value;
		countTween?.Kill();
		mmr.Change = result.Change;
		ShowValue(value, result);
		countTween = CreateCount(value, result);
		EventManager.Trigger<MmrResultRevealed>();
	}

	private Tween CreateCount(int fromMmr, MmrResult result)
	{
		float fromPosition = MmrUtils.GetGaugePosition(fromMmr);
		float toPosition = MmrUtils.GetGaugePosition(result.NewMmr);
		bool isRising = toPosition > fromPosition;
		return DOVirtual.Float(0f, 1f, 5f, delegate(float countedFraction)
		{
			ShowCountedValue(MmrUtils.GetMmrAtGaugePosition(Mathf.Lerp(fromPosition, toPosition, countedFraction)), GetTickPitch(countedFraction, isRising), result);
		}).SetEase(Ease.OutCubic).SetClock(Clock.App);
	}

	private void ShowCountedValue(int value, float tickPitch, MmrResult result)
	{
		int value2 = mmr.Value.Value;
		if (value != value2)
		{
			bool num = MmrUtils.GetTier(value) > MmrUtils.GetTier(value2);
			ShowValue(value, result);
			if (num)
			{
				PlayTierUnlocked();
			}
			else
			{
				EventManager.Trigger(new UISoundPlayRequested(UISound.Tick, tickPitch));
			}
		}
	}

	private void ShowValue(int value, MmrResult result)
	{
		int tier = MmrUtils.GetTier(value);
		bool flag = result.Change > 0 && tier > MmrUtils.GetTier(result.OldMmr);
		mmr.Value = value;
		headlineLabel.text = (flag ? "TIER UNLOCKED" : ((result.Change > 0) ? "RATING INCREASED" : "RATING DECREASED"));
		headlineLabel.EnableInClassList("tierUnlocked", flag);
		Mmr.SetTierClass(headlineLabel, tier);
		Mmr.SetTierClass(flash, tier);
	}

	private void PlayTierUnlocked()
	{
		flashTween?.Kill();
		flashTween = DOVirtual.Float(0.4f, 0f, 0.5f, delegate(float value)
		{
			flash.style.opacity = value;
		}).SetClock(Clock.App);
		punchTween?.Kill();
		punchTween = DOVirtual.Float(1.06f, 1f, 0.35f, delegate(float value)
		{
			mmr.style.scale = new Scale(new Vector2(value, value));
		}).SetClock(Clock.App);
		EventManager.Trigger(new UISoundPlayRequested(UISound.Success));
	}

	private void KillResultTweens()
	{
		countTween?.Kill();
		flashTween?.Kill();
		punchTween?.Kill();
	}

	private void Dismiss()
	{
		EventManager.Trigger<MmrResultDismissRequested>();
	}

	private void OnPendingMmrResultChanged(PendingMmrResultChanged message)
	{
		if (!base.IsVisible)
		{
			return;
		}
		MmrResult? newPendingMmrResult = message.NewPendingMmrResult;
		if (newPendingMmrResult.HasValue)
		{
			MmrResult valueOrDefault = newPendingMmrResult.GetValueOrDefault();
			if (!message.OldPendingMmrResult.HasValue)
			{
				StartCount(valueOrDefault);
			}
			else
			{
				ContinueCount(valueOrDefault);
			}
		}
	}
}
