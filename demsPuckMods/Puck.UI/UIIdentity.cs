using System;
using UI;
using UnityEngine.UIElements;

public class UIIdentity : UIView
{
	private const float LockRepaintIntervalSeconds = 1f;

	private Window identity;

	private ValidatedInput usernameInput;

	private ValidatedInput numberInput;

	private TextField usernameTextField;

	private TextField numberTextField;

	private Label lockLabel;

	private Button confirmButton;

	private FieldSeed<string> usernameSeed;

	private FieldSeed<string> numberSeed;

	private double nextLockRepaintTime;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Identity;

	protected override UITransition ShowTransition => FadeTransition.Window;

	protected override void Initialize()
	{
		identity = base.View.Q<Window>("Identity");
		identity.CloseClicked += OnClickClose;
		confirmButton = identity.Query<Button>("ConfirmButton");
		confirmButton.clicked += OnClickConfirm;
		usernameInput = identity.Q("UsernameTextField").Q<ValidatedInput>();
		usernameTextField = usernameInput.Q<TextField>();
		usernameTextField.RegisterValueChangedCallback(OnNameChanged);
		usernameSeed = new FieldSeed<string>(usernameTextField);
		numberInput = identity.Q("NumberTextField").Q<ValidatedInput>();
		numberTextField = numberInput.Q<TextField>();
		numberTextField.RegisterValueChangedCallback(OnNumberChanged);
		numberSeed = new FieldSeed<string>(numberTextField);
		lockLabel = identity.Q<Label>("LockLabel");
	}

	protected override void HandleShown()
	{
		usernameSeed.Reset();
		numberSeed.Reset();
		EventManager.Trigger<IdentityShown>();
	}

	protected override void HandleHidden()
	{
		EventManager.Trigger<IdentityHidden>();
	}

	private void Update()
	{
		if (base.IsVisible && !(TimeManager.AppTime < nextLockRepaintTime) && IsLockShownOrDue())
		{
			nextLockRepaintTime = TimeManager.AppTime + 1.0;
			MarkDirty();
		}
	}

	private bool IsLockShownOrDue()
	{
		if (!(lockLabel.style.display == DisplayStyle.Flex))
		{
			return IdentityUtils.GetIdentityLockRemaining(GlobalStateManager.PlayerState.PlayerData) > TimeSpan.Zero;
		}
		return true;
	}

	private void OnNameChanged(ChangeEvent<string> changeEvent)
	{
		MarkDirty();
	}

	private void OnNumberChanged(ChangeEvent<string> changeEvent)
	{
		MarkDirty();
	}

	private int? GetNumber()
	{
		return StringUtils.ParseDigits(numberTextField.value);
	}

	private void OnClickClose()
	{
		EventManager.Trigger<IdentityClickClose>();
	}

	private void OnClickConfirm()
	{
		int? number = GetNumber();
		if (number.HasValue)
		{
			int valueOrDefault = number.GetValueOrDefault();
			EventManager.Trigger(new IdentityClickConfirm(usernameTextField.value, valueOrDefault));
		}
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
	}

	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		MarkDirty();
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		usernameTextField.isPasswordField = SettingsManager.HideMyIdentity;
		numberTextField.isPasswordField = SettingsManager.HideMyIdentity;
		PlayerData playerData = GlobalStateManager.PlayerState.PlayerData;
		if (playerData != null)
		{
			usernameSeed.Seed(playerData.username);
			numberSeed.Seed(playerData.number.ToString());
		}
		string value = usernameTextField.value;
		int? number = GetNumber();
		TimeSpan identityLockRemaining = IdentityUtils.GetIdentityLockRemaining(playerData);
		bool flag = identityLockRemaining > TimeSpan.Zero;
		usernameInput.Error = IdentityUtils.GetUsernameChangeError(value, playerData);
		numberInput.Error = IdentityUtils.GetNumberChangeError(numberTextField.value, playerData);
		UIUtils.SetShown(lockLabel, flag);
		lockLabel.text = (flag ? ("Identity locked for " + TimeUtils.HumanizeDuration(identityLockRemaining)) : string.Empty);
		confirmButton.SetEnabled(!flag && usernameInput.IsValid && numberInput.IsValid && IdentityUtils.IsIdentityChanged(value, number, playerData));
	}
}
