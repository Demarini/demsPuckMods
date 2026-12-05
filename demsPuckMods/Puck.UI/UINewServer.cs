using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UINewServer : UIView
{
	private Window newServer;

	private Button startButton;

	private TabView tabView;

	private Tab dedicatedTab;

	private Tab selfHostedTab;

	private ValidatedInput dedicatedNameInput;

	private TextField dedicatedNameTextField;

	private DropdownField dedicatedProbeDropdown;

	private Slider dedicatedMaxPlayerSlider;

	private Toggle dedicatedPasswordProtectedToggle;

	private TextField dedicatedPasswordTextField;

	private ValidatedInput selfHostedNameInput;

	private TextField selfHostedNameTextField;

	private ValidatedInput selfHostedPortInput;

	private TextField selfHostedPortTextField;

	private Slider selfHostedMaxPlayerSlider;

	private Toggle selfHostedPasswordProtectedToggle;

	private TextField selfHostedPasswordTextField;

	private Toggle selfHostedVoipToggle;

	private VisualElement dedicatedForm;

	private VisualElement cloudBannerIcon;

	private Label cloudBannerLabel;

	private Button cloudPatreonButton;

	private bool dedicatedProbesLoaded;

	private FieldSeed<string> dedicatedNameSeed;

	private FieldSeed<string> selfHostedNameSeed;

	private Probe[] dedicatedProbes = new Probe[0];

	private string chosenDedicatedProbeId;

	private int dedicatedMaxPlayers = 6;

	private string dedicatedPassword;

	private int selfHostedMaxPlayers = 12;

	private string selfHostedPassword;

	private bool selfHostedUseVoip;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.NewServer;

	protected override void Initialize()
	{
		newServer = base.View.Q<Window>("NewServer");
		newServer.CloseClicked += OnClickClose;
		startButton = newServer.Query<Button>("StartButton");
		startButton.clicked += OnClickStart;
		tabView = newServer.Query<TabView>("TabView");
		dedicatedTab = newServer.Query<Tab>("DedicatedTab");
		dedicatedNameInput = dedicatedTab.Q("NameTextFieldInput").Q<ValidatedInput>();
		dedicatedNameTextField = dedicatedNameInput.Q<TextField>();
		dedicatedNameTextField.RegisterValueChangedCallback(OnDedicatedNameChanged);
		dedicatedNameTextField.SetValueWithoutNotify("MY PUCK SERVER");
		dedicatedNameSeed = new FieldSeed<string>(dedicatedNameTextField);
		dedicatedProbeDropdown = dedicatedTab.Q("ProbeDropdownInput").Q<DropdownField>();
		dedicatedProbeDropdown.formatListItemCallback = FormatProbeChoice;
		dedicatedProbeDropdown.formatSelectedValueCallback = FormatProbeChoice;
		dedicatedProbeDropdown.RegisterValueChangedCallback(OnDedicatedProbeChanged);
		dedicatedProbeDropdown.RegisterCallback<PointerDownEvent>(OnDedicatedProbePointerDown, TrickleDown.TrickleDown);
		dedicatedProbeDropdown.RegisterCallback<NavigationSubmitEvent>(OnDedicatedProbeNavigationSubmit, TrickleDown.TrickleDown);
		dedicatedMaxPlayerSlider = dedicatedTab.Q("MaxPlayersSliderInput").Q<Slider>();
		dedicatedMaxPlayerSlider.RegisterValueChangedCallback(OnDedicatedMaxPlayersChanged);
		dedicatedMaxPlayerSlider.value = dedicatedMaxPlayers;
		dedicatedPasswordTextField = dedicatedTab.Q("PasswordTextFieldInput").Q<TextField>();
		dedicatedPasswordTextField.RegisterValueChangedCallback(OnDedicatedPasswordChanged);
		dedicatedPasswordTextField.value = dedicatedPassword;
		dedicatedPasswordProtectedToggle = dedicatedTab.Q("PasswordProtectedToggleInput").Q<Toggle>();
		dedicatedPasswordProtectedToggle.RegisterValueChangedCallback(OnDedicatedPasswordProtectedChanged);
		dedicatedPasswordProtectedToggle.value = !string.IsNullOrEmpty(dedicatedPassword);
		dedicatedForm = dedicatedTab.Query<VisualElement>("DedicatedForm");
		cloudBannerIcon = dedicatedTab.Query<VisualElement>("CloudBannerIcon");
		cloudBannerLabel = dedicatedTab.Query<Label>("CloudBannerLabel");
		cloudPatreonButton = dedicatedTab.Query<Button>("CloudPatreonButton");
		cloudPatreonButton.clicked += OnClickCloudPatreon;
		tabView.activeTabChanged += OnActiveTabChanged;
		selfHostedTab = newServer.Query<Tab>("SelfHostedTab");
		selfHostedNameInput = selfHostedTab.Q("NameTextFieldInput").Q<ValidatedInput>();
		selfHostedNameTextField = selfHostedNameInput.Q<TextField>();
		selfHostedNameTextField.RegisterValueChangedCallback(OnSelfHostedNameChanged);
		selfHostedNameTextField.SetValueWithoutNotify("MY PUCK SERVER");
		selfHostedNameSeed = new FieldSeed<string>(selfHostedNameTextField);
		selfHostedPortInput = selfHostedTab.Q("PortTextFieldInput").Q<ValidatedInput>();
		selfHostedPortTextField = selfHostedPortInput.Q<TextField>();
		selfHostedPortTextField.RegisterValueChangedCallback(OnSelfHostedPortChanged);
		selfHostedPortTextField.SetValueWithoutNotify(((ushort)30609).ToString(CultureInfo.InvariantCulture));
		selfHostedMaxPlayerSlider = selfHostedTab.Q("MaxPlayersSliderInput").Q<Slider>();
		selfHostedMaxPlayerSlider.RegisterValueChangedCallback(OnSelfHostedMaxPlayersChanged);
		selfHostedMaxPlayerSlider.value = selfHostedMaxPlayers;
		selfHostedPasswordTextField = selfHostedTab.Q("PasswordTextFieldInput").Q<TextField>();
		selfHostedPasswordTextField.RegisterValueChangedCallback(OnSelfHostedPasswordChanged);
		selfHostedPasswordTextField.value = selfHostedPassword;
		selfHostedPasswordProtectedToggle = selfHostedTab.Q("PasswordProtectedToggleInput").Q<Toggle>();
		selfHostedPasswordProtectedToggle.RegisterValueChangedCallback(OnSelfHostedPasswordProtectedChanged);
		selfHostedPasswordProtectedToggle.value = !string.IsNullOrEmpty(selfHostedPassword);
		selfHostedVoipToggle = selfHostedTab.Q("VOIPToggleInput").Q<Toggle>();
		selfHostedVoipToggle.RegisterValueChangedCallback(OnSelfHostedVoipChanged);
		selfHostedVoipToggle.value = selfHostedUseVoip;
		AddTabHeaderIcons();
	}

	private void AddTabHeaderIcons()
	{
		List<VisualElement> list = tabView.Query<VisualElement>(null, "unity-tab__header").ToList();
		string[] array = new string[2] { "computer", "cloud" };
		for (int i = 0; i < list.Count && i < array.Length; i++)
		{
			VisualElement visualElement = new VisualElement
			{
				name = "TabHeaderIcon",
				pickingMode = PickingMode.Ignore
			};
			visualElement.AddToClassList("tabHeaderIcon");
			visualElement.AddToClassList(array[i]);
			list[i].Insert(0, visualElement);
		}
	}

	protected override void HandleShown()
	{
		ResetDedicatedProbes();
		EventManager.Trigger<ProbesRequested>();
	}

	private void ResetDedicatedProbes()
	{
		dedicatedProbesLoaded = false;
		dedicatedProbes = new Probe[0];
		chosenDedicatedProbeId = null;
		MarkDirty();
	}

	private void SeedServerNames(string username)
	{
		if (!string.IsNullOrEmpty(username))
		{
			string value = username + "'s server";
			selfHostedNameSeed.Seed(value);
			dedicatedNameSeed.Seed(value);
		}
	}

	private static bool IsPatreon()
	{
		PlayerData playerData = GlobalStateManager.PlayerState.PlayerData;
		if (playerData == null)
		{
			return false;
		}
		return playerData.patreonLevel >= 1;
	}

	private void SetCloudAvailable()
	{
		bool flag = IsPatreon();
		dedicatedForm.SetEnabled(flag);
		UIUtils.SetShown(cloudPatreonButton, !flag);
		cloudBannerIcon.EnableInClassList("patreon", flag);
		cloudBannerLabel.EnableInClassList("patreon", flag);
		cloudBannerLabel.text = (flag ? "Thanks for being a Patreon supporter!" : "Cloud servers are only available to Patreon supporters.\nYou can still self-host a server.");
	}

	private void PaintStartButton(string dedicatedProbeId)
	{
		bool num = tabView.activeTab == dedicatedTab;
		bool flag = num && !IsPatreon();
		bool flag2 = ((!num) ? (selfHostedNameInput.IsValid && selfHostedPortInput.IsValid) : (dedicatedNameInput.IsValid && dedicatedProbeId != null));
		startButton.SetEnabled(dedicatedProbesLoaded && !flag && flag2);
	}

	private void PaintDedicatedProbes(List<string> probeIds, string dedicatedProbeId)
	{
		if (!dedicatedProbeDropdown.choices.SequenceEqual(probeIds))
		{
			dedicatedProbeDropdown.choices = probeIds;
		}
		dedicatedProbeDropdown.SetValueWithoutNotify(dedicatedProbeId);
		dedicatedProbeDropdown.SetEnabled(probeIds.Count > 0);
	}

	private List<string> GetSortedDedicatedProbeIds()
	{
		return (from probeRtt in dedicatedProbes.Select(GlobalStateManager.ProbeRttMeasurement.GetRtt).OrderBy((ProbeRtt probeRtt) => probeRtt, Comparer<ProbeRtt>.Create(ProbeUtils.CompareByRoundTrip))
			select probeRtt.Probe.id).ToList();
	}

	private string GetDedicatedProbeId(List<string> sortedProbeIds)
	{
		if (!sortedProbeIds.Contains(chosenDedicatedProbeId))
		{
			return sortedProbeIds.FirstOrDefault();
		}
		return chosenDedicatedProbeId;
	}

	private void KeepShownDedicatedProbe()
	{
		chosenDedicatedProbeId = dedicatedProbeDropdown.value;
	}

	private string FormatProbeChoice(string probeId)
	{
		Probe probe = Array.Find(dedicatedProbes, (Probe candidate) => candidate.id == probeId);
		if (probe != null)
		{
			return probe.ToLabel() + " (" + UIUtils.FormatRoundTrip(GlobalStateManager.ProbeRttMeasurement.GetRtt(probe)) + ")";
		}
		return string.Empty;
	}

	private void OnClickClose()
	{
		EventManager.Trigger<NewServerClickClose>();
	}

	private void OnClickCloudPatreon()
	{
		EventManager.Trigger<PatreonOpenRequested>();
	}

	private void OnActiveTabChanged(Tab previousTab, Tab currentTab)
	{
		MarkDirty();
	}

	private void OnClickStart()
	{
		if (tabView.activeTab == dedicatedTab)
		{
			string value = dedicatedProbeDropdown.value;
			if (IsPatreon() && value != null)
			{
				DedicatedServerRequested dedicatedServerRequested = new DedicatedServerRequested(dedicatedNameTextField.value, dedicatedMaxPlayers, dedicatedPassword, value);
				if (GlobalStateManager.PlayerState.HasLiveOwnedServer)
				{
					EventManager.Trigger(new NewServerClickReplaceServer(dedicatedServerRequested));
				}
				else
				{
					EventManager.Trigger(dedicatedServerRequested);
				}
			}
		}
		else if (tabView.activeTab == selfHostedTab)
		{
			int? num = StringUtils.ParseDigits(selfHostedPortTextField.value);
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				EventManager.Trigger(new SelfHostedServerRequested(valueOrDefault, selfHostedNameTextField.value, selfHostedMaxPlayers, selfHostedPassword, selfHostedUseVoip));
			}
		}
	}

	private void OnDedicatedNameChanged(ChangeEvent<string> changeEvent)
	{
		MarkDirty();
	}

	private void OnDedicatedProbeChanged(ChangeEvent<string> changeEvent)
	{
		if (changeEvent.newValue != null)
		{
			chosenDedicatedProbeId = changeEvent.newValue;
			MarkDirty();
		}
	}

	private void OnDedicatedProbePointerDown(PointerDownEvent pointerDownEvent)
	{
		KeepShownDedicatedProbe();
	}

	private void OnDedicatedProbeNavigationSubmit(NavigationSubmitEvent navigationSubmitEvent)
	{
		KeepShownDedicatedProbe();
	}

	private void OnDedicatedMaxPlayersChanged(ChangeEvent<float> changeEvent)
	{
		dedicatedMaxPlayers = Mathf.RoundToInt(changeEvent.newValue);
		dedicatedMaxPlayerSlider.value = dedicatedMaxPlayers;
	}

	private void OnDedicatedPasswordProtectedChanged(ChangeEvent<bool> changeEvent)
	{
		if (changeEvent.newValue)
		{
			dedicatedPasswordTextField.SetEnabled(value: true);
			return;
		}
		dedicatedPasswordTextField.SetEnabled(value: false);
		dedicatedPasswordTextField.value = string.Empty;
	}

	private void OnDedicatedPasswordChanged(ChangeEvent<string> changeEvent)
	{
		dedicatedPassword = changeEvent.newValue;
		dedicatedPasswordTextField.value = dedicatedPassword;
	}

	private void OnSelfHostedNameChanged(ChangeEvent<string> changeEvent)
	{
		MarkDirty();
	}

	private void OnSelfHostedPortChanged(ChangeEvent<string> changeEvent)
	{
		MarkDirty();
	}

	private void OnSelfHostedMaxPlayersChanged(ChangeEvent<float> changeEvent)
	{
		selfHostedMaxPlayers = Mathf.RoundToInt(changeEvent.newValue);
		selfHostedMaxPlayerSlider.value = selfHostedMaxPlayers;
	}

	private void OnSelfHostedPasswordProtectedChanged(ChangeEvent<bool> changeEvent)
	{
		if (changeEvent.newValue)
		{
			selfHostedPasswordTextField.SetEnabled(value: true);
			return;
		}
		selfHostedPasswordTextField.SetEnabled(value: false);
		selfHostedPasswordTextField.value = string.Empty;
	}

	private void OnSelfHostedPasswordChanged(ChangeEvent<string> changeEvent)
	{
		selfHostedPassword = changeEvent.newValue;
		selfHostedPasswordTextField.value = selfHostedPassword;
	}

	private void OnSelfHostedVoipChanged(ChangeEvent<bool> changeEvent)
	{
		selfHostedUseVoip = changeEvent.newValue;
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		Subscribe<ProbesReceived>(OnProbesReceived);
		Subscribe<ProbeRttMeasurementChanged>(OnProbeRttMeasurementChanged);
		Subscribe<HideServerIdentityChanged>(OnHideServerIdentityChanged);
	}

	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		MarkDirty();
	}

	private void OnHideServerIdentityChanged(HideServerIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnProbesReceived(ProbesReceived message)
	{
		dedicatedProbes = message.Probes;
		dedicatedProbesLoaded = true;
		MarkDirty();
	}

	private void OnProbeRttMeasurementChanged(ProbeRttMeasurementChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		SeedServerNames(GlobalStateManager.PlayerState.PlayerData?.username);
		SetCloudAvailable();
		dedicatedNameTextField.isPasswordField = SettingsManager.HideServerIdentity;
		selfHostedNameTextField.isPasswordField = SettingsManager.HideServerIdentity;
		dedicatedNameInput.Error = ServerHostingUtils.GetServerNameError(dedicatedNameTextField.value);
		selfHostedNameInput.Error = ServerHostingUtils.GetServerNameError(selfHostedNameTextField.value);
		selfHostedPortInput.Error = ServerHostingUtils.GetPortError(selfHostedPortTextField.value);
		List<string> sortedDedicatedProbeIds = GetSortedDedicatedProbeIds();
		string dedicatedProbeId = GetDedicatedProbeId(sortedDedicatedProbeIds);
		PaintDedicatedProbes(sortedDedicatedProbeIds, dedicatedProbeId);
		PaintStartButton(dedicatedProbeId);
	}
}
