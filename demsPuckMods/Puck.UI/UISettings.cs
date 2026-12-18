using System;
using System.Collections.Generic;
using System.Linq;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UISettings : UIView
{
	private readonly List<ISettingRow> rows = new List<ISettingRow>();

	private readonly ScrollFollower highlightedFollower = new ScrollFollower();

	private Dictionary<UIHighlight, Tab> highlightTabs;

	private TabView tabView;

	private Tab audioTab;

	private VisualElement micTestFill;

	private Slider userInterfaceScaleSlider;

	private VisualElement fpsLimitInput;

	private VisualElement hideMySupporterLevelToggle;

	private VisualElement hideMyAdminLevelToggle;

	private PatreonLinkPanel patreonLinkPanel;

	private Dictionary<string, KeyBindField> actionNameKeyBindFieldMap;

	private DropdownField resolutionDropdown;

	private Table matchmakingRegionTable;

	private TableRows<string> matchmakingRegionRows;

	private VisualElement matchmakingRegionsLoading;

	private Button matchmakingRegionsRefreshButton;

	private readonly Debouncer userInterfaceScaleDebouncer = new Debouncer(1f, Clock.App);

	private bool areKeyBindsDirty;

	private bool isResolutionDirty;

	private bool areMatchmakingRegionsDirty;

	private bool isPatreonLinkDirty;

	private MicTester micTester;

	private bool IsAudioTabActive
	{
		get
		{
			if (tabView != null)
			{
				return tabView.activeTab == audioTab;
			}
			return false;
		}
	}

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Settings;

	protected override UITransition ShowTransition => FadeTransition.Window;

	public override bool DimsScene => true;

	protected override void Initialize()
	{
		Window window = base.View.Q<Window>("Settings");
		tabView = window.Q<TabView>();
		audioTab = window.Q<Tab>("AudioTab");
		tabView.activeTabChanged += OnActiveTabChanged;
		micTestFill = window.Q("MicTestFill");
		highlightTabs = new Dictionary<UIHighlight, Tab>
		{
			{
				UIHighlight.SettingsGameTab,
				window.Q<Tab>("GameTab")
			},
			{
				UIHighlight.SettingsControlsTab,
				window.Q<Tab>("ControlsTab")
			},
			{
				UIHighlight.SettingsVideoTab,
				window.Q<Tab>("VideoTab")
			}
		};
		foreach (KeyValuePair<UIHighlight, Tab> highlightTab in highlightTabs)
		{
			base.Highlights.Add(highlightTab.Key, highlightTab.Value.tabHeader);
		}
		base.Highlights.Add(UIHighlight.SettingsHandedness, window.Q("HandednessDropdown"));
		base.Highlights.Add(UIHighlight.SettingsCameraAngle, window.Q("CameraAngleSlider"));
		base.Highlights.Add(UIHighlight.SettingsFov, window.Q("FOVSlider"));
		base.Highlights.Add(UIHighlight.SettingsStickSensitivity, window.Q("GlobalStickSensitivitySlider"), window.Q("HorizontalStickSensitivitySlider"), window.Q("VerticalStickSensitivitySlider"));
		window.CloseClicked += OnClickClose;
		foreach (ISettingRow row in rows)
		{
			row.Bind(window);
		}
		userInterfaceScaleSlider = window.Q("UserInterfaceScaleSlider").Q<Slider>();
		userInterfaceScaleSlider.RegisterValueChangedCallback(OnUserInterfaceScaleSliderChanged);
		fpsLimitInput = window.Q("FPSLimitSliderInput");
		hideMySupporterLevelToggle = window.Q("HideMySupporterLevelToggle");
		hideMyAdminLevelToggle = window.Q("HideMyAdminLevelToggle");
		patreonLinkPanel = new PatreonLinkPanel(window.Q("PatreonLink"));
		base.Highlights.Add(UIHighlight.SettingsPatreonLink, window.Q("PatreonLink").Q("PatreonLinkPanel"));
		actionNameKeyBindFieldMap = new Dictionary<string, KeyBindField>
		{
			{
				"Move Forward",
				window.Q("MoveForwardKeyBindInput").Q<KeyBindField>()
			},
			{
				"Move Backward",
				window.Q("MoveBackwardKeyBindInput").Q<KeyBindField>()
			},
			{
				"Turn Left",
				window.Q("TurnLeftKeyBindInput").Q<KeyBindField>()
			},
			{
				"Turn Right",
				window.Q("TurnRightKeyBindInput").Q<KeyBindField>()
			},
			{
				"Blade Angle Up",
				window.Q("BladeAngleUpKeyBindInput").Q<KeyBindField>()
			},
			{
				"Blade Angle Down",
				window.Q("BladeAngleDownKeyBindInput").Q<KeyBindField>()
			},
			{
				"Slide",
				window.Q("SlideKeyBindInput").Q<KeyBindField>()
			},
			{
				"Sprint",
				window.Q("SprintKeyBindInput").Q<KeyBindField>()
			},
			{
				"Track",
				window.Q("TrackKeyBindInput").Q<KeyBindField>()
			},
			{
				"Look",
				window.Q("LookKeyBindInput").Q<KeyBindField>()
			},
			{
				"Jump",
				window.Q("JumpKeyBindInput").Q<KeyBindField>()
			},
			{
				"Stop",
				window.Q("StopKeyBindInput").Q<KeyBindField>()
			},
			{
				"Twist Left",
				window.Q("TwistLeftKeyBindInput").Q<KeyBindField>()
			},
			{
				"Twist Right",
				window.Q("TwistRightKeyBindInput").Q<KeyBindField>()
			},
			{
				"Dash Left",
				window.Q("DashLeftKeyBindInput").Q<KeyBindField>()
			},
			{
				"Dash Right",
				window.Q("DashRightKeyBindInput").Q<KeyBindField>()
			},
			{
				"Extend Left",
				window.Q("ExtendLeftKeyBindInput").Q<KeyBindField>()
			},
			{
				"Extend Right",
				window.Q("ExtendRightKeyBindInput").Q<KeyBindField>()
			},
			{
				"Lateral Left",
				window.Q("LateralLeftKeyBindInput").Q<KeyBindField>()
			},
			{
				"Lateral Right",
				window.Q("LateralRightKeyBindInput").Q<KeyBindField>()
			},
			{
				"Talk",
				window.Q("TalkKeyBindInput").Q<KeyBindField>()
			},
			{
				"All Chat",
				window.Q("AllChatKeyBindInput").Q<KeyBindField>()
			},
			{
				"Team Chat",
				window.Q("TeamChatKeyBindInput").Q<KeyBindField>()
			},
			{
				"Position Select",
				window.Q("PositionSelectKeyBindInput").Q<KeyBindField>()
			},
			{
				"Respawn Puck",
				window.Q("RespawnPuckKeyBindInput").Q<KeyBindField>()
			},
			{
				"Use",
				window.Q("UseKeyBindInput").Q<KeyBindField>()
			},
			{
				"Scoreboard",
				window.Q("ScoreboardKeyBindInput").Q<KeyBindField>()
			},
			{
				"Vote Yes",
				window.Q("VoteYesKeyBindInput").Q<KeyBindField>()
			},
			{
				"Vote No",
				window.Q("VoteNoKeyBindInput").Q<KeyBindField>()
			},
			{
				"Debug 1",
				window.Q("DebugOverlayKeyBindInput").Q<KeyBindField>()
			}
		};
		foreach (KeyValuePair<string, KeyBindField> item in actionNameKeyBindFieldMap)
		{
			string actionName = item.Key;
			KeyBindField value = item.Value;
			value.Click = delegate
			{
				OnKeyBindInputClicked(actionName);
			};
			value.InteractionChange = delegate(KeyBindInteraction interaction)
			{
				OnKeyBindInputInteractionChanged(actionName, interaction);
			};
		}
		resolutionDropdown = window.Q("ResolutionDropdown").Q<DropdownField>();
		resolutionDropdown.RegisterValueChangedCallback(OnResolutionDropdownChanged);
		window.Q<Button>("ResetToDefaultButton").clicked += OnClickResetToDefault;
		VisualElement e = window.Q("MatchmakingRegions");
		matchmakingRegionTable = e.Q<Table>("MatchmakingRegionTable");
		matchmakingRegionsLoading = e.Q("MatchmakingRegionsLoading");
		matchmakingRegionsRefreshButton = e.Q("MatchmakingRegionsRefreshUniversalButtonContainer").Q<UniversalButton>();
		matchmakingRegionsRefreshButton.clicked += OnClickMatchmakingRegionsRefresh;
		matchmakingRegionRows = new TableRows<string>(matchmakingRegionTable, UpdateMatchmakingRegionRow);
		matchmakingRegionRows.BindText("Region", GetMatchmakingRegionText);
		matchmakingRegionRows.BindText("Ping", GetMatchmakingRegionPingText);
		areKeyBindsDirty = true;
		isResolutionDirty = true;
		areMatchmakingRegionsDirty = true;
		isPatreonLinkDirty = true;
	}

	protected override void Render()
	{
		foreach (ISettingRow row in rows)
		{
			row.Paint();
		}
		PaintUserInterfaceScale();
		fpsLimitInput.SetEnabled(!SettingsManager.VSync);
		PaintHideMyLevelToggles();
		if (isPatreonLinkDirty)
		{
			isPatreonLinkDirty = false;
			patreonLinkPanel.Paint();
		}
		if (areMatchmakingRegionsDirty)
		{
			areMatchmakingRegionsDirty = false;
			PaintMatchmakingRegions();
		}
		if (areKeyBindsDirty)
		{
			areKeyBindsDirty = false;
			PaintKeyBinds(InputManager.KeyBinds);
		}
		if (isResolutionDirty)
		{
			isResolutionDirty = false;
			PaintResolutionDropdown();
		}
	}

	private void PaintHideMyLevelToggles()
	{
		PlayerData playerData = GlobalStateManager.PlayerState.PlayerData;
		UIUtils.SetShown(hideMySupporterLevelToggle, PlayerUtils.IsSupporter(playerData?.supporterLevel ?? 0));
		UIUtils.SetShown(hideMyAdminLevelToggle, playerData != null && playerData.adminLevel >= 1);
	}

	private void SelectHighlightedTab()
	{
		if (UIHighlightManager.TryGetFirstHighlighted(highlightTabs.Keys, out var first))
		{
			tabView.activeTab = highlightTabs[first];
		}
	}

	private void ScrollToHighlighted()
	{
		ScrollView scrollView = tabView.activeTab.Q<ScrollView>();
		if (base.Highlights.TryGetFirstHighlighted(scrollView, out var first))
		{
			highlightedFollower.Follow(scrollView, first);
		}
	}

	private void BindSlider(string name, Func<float> getValue, Action<float> request)
	{
		rows.Add(new SettingRow<Slider, float>(name, getValue, request));
	}

	private void BindCurvedSlider(string name, Func<int> getValue, Action<int> request)
	{
		rows.Add(new CurvedSliderSettingRow(name, getValue, request));
	}

	private void BindToggle(string name, Func<bool> getValue, Action<bool> request)
	{
		rows.Add(new SettingRow<Toggle, bool>(name, getValue, request));
	}

	private void BindDropdown<TValue>(string name, Func<List<string>> getChoices, Func<TValue, string> toName, Func<string, TValue> fromName, Func<TValue> getValue, Action<TValue> request)
	{
		rows.Add(SettingRow.Dropdown(name, getChoices, toName, fromName, getValue, request));
	}

	private void CreateGameRows()
	{
		BindSlider("CameraAngleSlider", () => SettingsManager.CameraAngle, delegate(float value)
		{
			EventManager.Trigger(new SettingsCameraAngleChangeRequested(value));
		});
		BindDropdown("HandednessDropdown", null, PlayerUtils.GetNameFromHandedness, PlayerUtils.GetHandednessFromName, () => SettingsManager.Handedness, delegate(PlayerHandedness value)
		{
			EventManager.Trigger(new SettingsHandednessChangeRequested(value));
		});
		BindDropdown("PracticePuckSpawnLocationDropdown", null, PuckUtils.GetNameFromSpawnLocation, PuckUtils.GetSpawnLocationFromName, () => SettingsManager.PracticePuckSpawnLocation, delegate(PuckSpawnLocation value)
		{
			EventManager.Trigger(new SettingsPracticePuckSpawnLocationChangeRequested(value));
		});
		BindToggle("ShowPuckSilhouetteToggle", () => SettingsManager.ShowPuckSilhouette, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowPuckSilhouetteChangeRequested(value));
		});
		BindToggle("ShowPuckOutlineToggle", () => SettingsManager.ShowPuckOutline, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowPuckOutlineChangeRequested(value));
		});
		BindToggle("ShowPuckElevationToggle", () => SettingsManager.ShowPuckElevation, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowPuckElevationChangeRequested(value));
		});
		BindToggle("ShowPlayerUsernamesToggle", () => SettingsManager.ShowPlayerUsernames, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowPlayerUsernamesChangeRequested(value));
		});
		BindSlider("PlayerUsernamesFadeThresholdSlider", () => SettingsManager.PlayerUsernamesFadeThreshold, delegate(float value)
		{
			EventManager.Trigger(new SettingsPlayerUsernamesFadeThresholdChangeRequested(value));
		});
		BindCurvedSlider("MaxMatchmakingPingSliderInput", () => SettingsManager.MaxMatchmakingPing, delegate(int value)
		{
			EventManager.Trigger(new SettingsMaxMatchmakingPingChangeRequested(value));
		});
		BindDropdown("NetworkBufferingDropdown", null, SettingsUtils.GetNameFromNetworkBuffering, SettingsUtils.GetNetworkBufferingFromName, () => SettingsManager.NetworkBuffering, delegate(NetworkBuffering value)
		{
			EventManager.Trigger(new SettingsNetworkBufferingChangeRequested(value));
		});
		BindCurvedSlider("PracticeLatencySliderInput", () => SettingsManager.PracticeLatency, delegate(int value)
		{
			EventManager.Trigger(new SettingsPracticeLatencyChangeRequested(value));
		});
	}

	private void CreateInterfaceRows()
	{
		BindDropdown("UnitsDropdown", null, SettingsUtils.GetNameFromUnits, SettingsUtils.GetUnitsFromName, () => SettingsManager.Units, delegate(Units value)
		{
			EventManager.Trigger(new SettingsUnitsChangeRequested(value));
		});
		BindToggle("ShowGameUserInterfaceToggle", () => SettingsManager.ShowGameUserInterface, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowGameUserInterfaceChangeRequested(value));
		});
		BindToggle("ShowTeamColorBarToggle", () => SettingsManager.ShowTeamColorBar, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowTeamColorBarChangeRequested(value));
		});
		BindToggle("FilterChatProfanityToggle", () => SettingsManager.FilterChatProfanity, delegate(bool value)
		{
			EventManager.Trigger(new SettingsFilterChatProfanityChangeRequested(value));
		});
		BindSlider("ChatOpacitySlider", () => SettingsManager.ChatOpacity, delegate(float value)
		{
			EventManager.Trigger(new SettingsChatOpacityChangeRequested(value));
		});
		BindSlider("ChatScaleSlider", () => SettingsManager.ChatScale, delegate(float value)
		{
			EventManager.Trigger(new SettingsChatScaleChangeRequested(value));
		});
		BindSlider("MinimapOpacitySlider", () => SettingsManager.MinimapOpacity, delegate(float value)
		{
			EventManager.Trigger(new SettingsMinimapOpacityChangeRequested(value));
		});
		BindSlider("MinimapBackgroundOpacitySlider", () => SettingsManager.MinimapBackgroundOpacity, delegate(float value)
		{
			EventManager.Trigger(new SettingsMinimapBackgroundOpacityChangeRequested(value));
		});
		BindSlider("MinimapHorizontalPositionSlider", () => SettingsManager.MinimapHorizontalPosition, delegate(float value)
		{
			EventManager.Trigger(new SettingsMinimapHorizontalPositionChangeRequested(value));
		});
		BindSlider("MinimapVerticalPositionSlider", () => SettingsManager.MinimapVerticalPosition, delegate(float value)
		{
			EventManager.Trigger(new SettingsMinimapVerticalPositionChangeRequested(value));
		});
		BindSlider("MinimapScaleSlider", () => SettingsManager.MinimapScale, delegate(float value)
		{
			EventManager.Trigger(new SettingsMinimapScaleChangeRequested(value));
		});
		BindToggle("ShowMinimapSticksToggle", () => SettingsManager.ShowMinimapSticks, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowMinimapSticksChangeRequested(value));
		});
		BindToggle("ShowMinimapPuckElevationToggle", () => SettingsManager.ShowMinimapPuckElevation, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowMinimapPuckElevationChangeRequested(value));
		});
		BindToggle("ShowMinimapFallenIndicatorToggle", () => SettingsManager.ShowMinimapFallenIndicator, delegate(bool value)
		{
			EventManager.Trigger(new SettingsShowMinimapFallenIndicatorChangeRequested(value));
		});
		BindToggle("HideMyIdentityToggle", () => SettingsManager.HideMyIdentity, delegate(bool value)
		{
			EventManager.Trigger(new SettingsHideMyIdentityChangeRequested(value));
		});
		BindToggle("HideMySupporterLevelToggle", () => SettingsManager.HideMySupporterLevel, delegate(bool value)
		{
			EventManager.Trigger(new SettingsHideMySupporterLevelChangeRequested(value));
		});
		BindToggle("HideMyAdminLevelToggle", () => SettingsManager.HideMyAdminLevel, delegate(bool value)
		{
			EventManager.Trigger(new SettingsHideMyAdminLevelChangeRequested(value));
		});
		BindToggle("HideOthersIdentityToggle", () => SettingsManager.HideOthersIdentity, delegate(bool value)
		{
			EventManager.Trigger(new SettingsHideOthersIdentityChangeRequested(value));
		});
		BindToggle("HideServerIdentityToggle", () => SettingsManager.HideServerIdentity, delegate(bool value)
		{
			EventManager.Trigger(new SettingsHideServerIdentityChangeRequested(value));
		});
	}

	private void CreateControlsRows()
	{
		BindSlider("GlobalStickSensitivitySlider", () => SettingsManager.GlobalStickSensitivity, delegate(float value)
		{
			EventManager.Trigger(new SettingsGlobalStickSensitivityChangeRequested(value));
		});
		BindSlider("HorizontalStickSensitivitySlider", () => SettingsManager.HorizontalStickSensitivity, delegate(float value)
		{
			EventManager.Trigger(new SettingsHorizontalStickSensitivityChangeRequested(value));
		});
		BindSlider("VerticalStickSensitivitySlider", () => SettingsManager.VerticalStickSensitivity, delegate(float value)
		{
			EventManager.Trigger(new SettingsVerticalStickSensitivityChangeRequested(value));
		});
		BindSlider("LookSensitivitySlider", () => SettingsManager.LookSensitivity, delegate(float value)
		{
			EventManager.Trigger(new SettingsLookSensitivityChangeRequested(value));
		});
	}

	private void CreateAudioRows()
	{
		BindSlider("GlobalVolumeSlider", () => SettingsManager.GlobalVolume, delegate(float value)
		{
			EventManager.Trigger(new SettingsGlobalVolumeChangeRequested(value));
		});
		BindSlider("AmbientVolumeSlider", () => SettingsManager.AmbientVolume, delegate(float value)
		{
			EventManager.Trigger(new SettingsAmbientVolumeChangeRequested(value));
		});
		BindSlider("GameVolumeSlider", () => SettingsManager.GameVolume, delegate(float value)
		{
			EventManager.Trigger(new SettingsGameVolumeChangeRequested(value));
		});
		BindSlider("VoiceVolumeSlider", () => SettingsManager.VoiceVolume, delegate(float value)
		{
			EventManager.Trigger(new SettingsVoiceVolumeChangeRequested(value));
		});
		BindSlider("UIVolumeSlider", () => SettingsManager.UIVolume, delegate(float value)
		{
			EventManager.Trigger(new SettingsUIVolumeChangeRequested(value));
		});
		BindSlider("MusicVolumeSlider", () => SettingsManager.MusicVolume, delegate(float value)
		{
			EventManager.Trigger(new SettingsMusicVolumeChangeRequested(value));
		});
	}

	private void CreateVideoRows()
	{
		BindDropdown("FullScreenModeDropdown", SettingsUtils.GetFullScreenModeNames, SettingsUtils.GetNameFromFullScreenMode, SettingsUtils.GetFullScreenModeFromName, () => SettingsManager.FullScreenMode, delegate(FullScreenMode value)
		{
			EventManager.Trigger(new SettingsFullScreenModeChangeRequested(value));
		});
		BindDropdown("DisplayDropdown", SettingsUtils.GetDisplayNames, SettingsUtils.GetDisplayNameFromIndex, SettingsUtils.GetDisplayIndexFromName, () => SettingsManager.DisplayIndex, delegate(int value)
		{
			EventManager.Trigger(new SettingsDisplayChangeRequested(value));
		});
		BindToggle("VSyncToggle", () => SettingsManager.VSync, delegate(bool value)
		{
			EventManager.Trigger(new SettingsVSyncChangeRequested(value));
		});
		BindCurvedSlider("FPSLimitSliderInput", () => SettingsManager.FpsLimit, delegate(int value)
		{
			EventManager.Trigger(new SettingsFpsLimitChangeRequested(value));
		});
		BindSlider("FOVSlider", () => SettingsManager.Fov, delegate(float value)
		{
			EventManager.Trigger(new SettingsFovChangeRequested(value));
		});
		BindDropdown("QualityDropdown", SettingsUtils.GetApplicationQualityNames, SettingsUtils.GetNameFromApplicationQuality, SettingsUtils.GetApplicationQualityFromName, () => SettingsManager.Quality, delegate(ApplicationQuality value)
		{
			EventManager.Trigger(new SettingsQualityChangeRequested(value));
		});
		BindDropdown("ShadowQualityDropdown", SettingsUtils.GetShadowQualityNames, SettingsUtils.GetNameFromShadowQuality, SettingsUtils.GetShadowQualityFromName, () => SettingsManager.ShadowQuality, delegate(ShadowQuality value)
		{
			EventManager.Trigger(new SettingsShadowQualityChangeRequested(value));
		});
		BindToggle("MotionBlurToggle", () => SettingsManager.MotionBlur, delegate(bool value)
		{
			EventManager.Trigger(new SettingsMotionBlurChangeRequested(value));
		});
	}

	private void OnClickClose()
	{
		EventManager.Trigger<SettingsClickClose>();
	}

	private void OnClickResetToDefault()
	{
		EventManager.Trigger<SettingsClickResetToDefault>();
	}

	private void OnClickMatchmakingRegionsRefresh()
	{
		EventManager.Trigger<ProbeRttsMeasureRequested>();
	}

	private void RequestUnmeasuredProbeRtts()
	{
		if (GlobalStateManager.ProbeRttMeasurement.IsUnmeasured)
		{
			EventManager.Trigger<ProbeRttsMeasureRequested>();
		}
	}

	private void PaintMatchmakingRegions()
	{
		ProbeRttMeasurement probeRttMeasurement = GlobalStateManager.ProbeRttMeasurement;
		ProbeRtt[] regionRtts = probeRttMeasurement.GetRegionRtts();
		matchmakingRegionRows.Reconcile(regionRtts.Select((ProbeRtt probeRtt) => probeRtt.Probe.id).ToArray());
		matchmakingRegionRows.Sort(CompareMatchmakingRegions);
		bool flag = regionRtts.Length != 0;
		bool flag2 = GlobalStateManager.PlayerState.AuthenticationPhase == AuthenticationPhase.Authenticated;
		matchmakingRegionsRefreshButton.SetEnabled(!probeRttMeasurement.IsInProgress);
		UIUtils.SetShown(matchmakingRegionTable, flag);
		UIUtils.SetShown(matchmakingRegionsLoading, probeRttMeasurement.IsInProgress && !flag && flag2);
	}

	private static ProbeRtt GetProbeRtt(string probeId)
	{
		GlobalStateManager.ProbeRttMeasurement.TryGetRtt(probeId, out var probeRtt);
		return probeRtt;
	}

	private static string GetMatchmakingRegionText(string probeId)
	{
		return GetProbeRtt(probeId).Probe.ToLabel();
	}

	private static string GetMatchmakingRegionPingText(string probeId)
	{
		return UIUtils.FormatRoundTrip(GetProbeRtt(probeId));
	}

	private static void UpdateMatchmakingRegionRow(string probeId, VisualElement row)
	{
		ProbeRtt probeRtt = GetProbeRtt(probeId);
		bool flag = probeRtt.IsWithin(SettingsManager.MaxMatchmakingPing);
		row.EnableInClassList("inRange", probeRtt.IsMeasured && flag);
		row.EnableInClassList("outOfRange", probeRtt.IsMeasured && !flag);
	}

	private static int CompareMatchmakingRegions(string probeIdA, string probeIdB)
	{
		return ProbeUtils.CompareByRoundTrip(GetProbeRtt(probeIdA), GetProbeRtt(probeIdB));
	}

	private void PaintKeyBinds(IReadOnlyDictionary<string, KeyBind> keyBinds)
	{
		foreach (KeyValuePair<string, KeyBind> keyBind in keyBinds)
		{
			string key = keyBind.Key;
			KeyBind value = keyBind.Value;
			if (actionNameKeyBindFieldMap.ContainsKey(key))
			{
				KeyBindField keyBindField = actionNameKeyBindFieldMap[key];
				keyBindField.Path = InputManager.GetKeyBindDisplayString(value);
				KeyBindInteraction keyBindInteractionFromInteraction = InputUtils.GetKeyBindInteractionFromInteraction(value.Interactions, keyBindField.InteractionType);
				keyBindField.Interaction = keyBindInteractionFromInteraction;
			}
		}
	}

	private void OnUserInterfaceScaleSliderChanged(ChangeEvent<float> changeEvent)
	{
		float newValue = changeEvent.newValue;
		userInterfaceScaleDebouncer.Run(delegate
		{
			EventManager.Trigger(new SettingsUserInterfaceScaleChangeRequested(newValue));
		});
	}

	private void PaintUserInterfaceScale()
	{
		if (!userInterfaceScaleDebouncer.IsPending && !UIUtils.IsBeingEdited(userInterfaceScaleSlider))
		{
			userInterfaceScaleSlider.SetValueWithoutNotify(SettingsManager.UserInterfaceScale);
		}
	}

	private void OnKeyBindInputClicked(string actionName)
	{
		EventManager.Trigger(new KeyBindRebindRequested(actionName));
	}

	private void OnKeyBindInputInteractionChanged(string actionName, KeyBindInteraction interaction)
	{
		EventManager.Trigger(new KeyBindInteractionChangeRequested(actionName, interaction));
	}

	private void OnActiveTabChanged(Tab previous, Tab current)
	{
		highlightedFollower.Stop();
		RefreshMicTest();
	}

	private void OnResolutionDropdownChanged(ChangeEvent<string> changeEvent)
	{
		EventManager.Trigger(new SettingsResolutionChangeRequested(SettingsUtils.GetResolutionIndexFromName(changeEvent.newValue)));
	}

	private void PaintResolutionDropdown()
	{
		resolutionDropdown.SetEnabled(!ApplicationManager.IsDisplayChangeInProgress);
		if (!ApplicationManager.IsDisplayChangeInProgress && !UIUtils.IsBeingEdited(resolutionDropdown))
		{
			List<string> resolutionNames = SettingsUtils.GetResolutionNames();
			if (!resolutionDropdown.choices.SequenceEqual(resolutionNames))
			{
				resolutionDropdown.choices = resolutionNames;
			}
			resolutionDropdown.SetValueWithoutNotify(SettingsUtils.GetResolutionNameFromIndex(SettingsManager.ResolutionIndex));
		}
	}

	public override void Awake()
	{
		base.Awake();
		micTester = base.gameObject.AddComponent<MicTester>();
		CreateGameRows();
		CreateInterfaceRows();
		CreateControlsRows();
		CreateAudioRows();
		CreateVideoRows();
		Subscribe<SettingChanged>(OnSettingChanged);
		Subscribe<KeyBindsLoaded>(OnKeyBindsLoaded);
		Subscribe<KeyBindsSaved>(OnKeyBindsSaved);
		Subscribe<IsDisplayChangeInProgressChanged>(OnIsDisplayChangeInProgressChanged);
		Subscribe<ResolutionIndexChanged>(OnResolutionIndexChanged);
		Subscribe<ProbeRttMeasurementChanged>(OnProbeRttMeasurementChanged);
		Subscribe<MaxMatchmakingPingChanged>(OnMaxMatchmakingPingChanged);
		Subscribe<PlayerAuthenticationPhaseChanged>(OnPlayerAuthenticationPhaseChanged);
		Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		Subscribe<PatreonLinkPhaseChanged>(OnPatreonLinkPhaseChanged);
	}

	public override void OnDestroy()
	{
		userInterfaceScaleDebouncer.Cancel();
		base.OnDestroy();
	}

	private void OnSettingChanged(SettingChanged message)
	{
		MarkDirty();
	}

	private void OnKeyBindsLoaded(KeyBindsLoaded message)
	{
		areKeyBindsDirty = true;
		MarkDirty();
	}

	private void OnKeyBindsSaved(KeyBindsSaved message)
	{
		areKeyBindsDirty = true;
		MarkDirty();
	}

	protected override void HandleShown()
	{
		areKeyBindsDirty = true;
		isResolutionDirty = true;
		areMatchmakingRegionsDirty = true;
		isPatreonLinkDirty = true;
		SelectHighlightedTab();
		ScrollToHighlighted();
		RefreshMicTest();
		RequestUnmeasuredProbeRtts();
	}

	protected override void HandleHidden()
	{
		highlightedFollower.Stop();
		RefreshMicTest();
	}

	private void RefreshMicTest()
	{
		micTester.SetActive(base.IsVisible && IsAudioTabActive);
		PaintMicTestLevel(micTester.Level);
	}

	private void Update()
	{
		if (base.IsVisible && micTester.IsActive)
		{
			PaintMicTestLevel(micTester.Level);
		}
	}

	private void PaintMicTestLevel(float level)
	{
		micTestFill.style.width = Length.Percent(Mathf.Clamp01(level) * 100f);
	}

	private void OnIsDisplayChangeInProgressChanged(IsDisplayChangeInProgressChanged message)
	{
		isResolutionDirty = true;
		MarkDirty();
	}

	private void OnResolutionIndexChanged(ResolutionIndexChanged message)
	{
		isResolutionDirty = true;
		MarkDirty();
	}

	private void OnProbeRttMeasurementChanged(ProbeRttMeasurementChanged message)
	{
		areMatchmakingRegionsDirty = true;
		MarkDirty();
	}

	private void OnMaxMatchmakingPingChanged(MaxMatchmakingPingChanged message)
	{
		areMatchmakingRegionsDirty = true;
		MarkDirty();
	}

	private void OnPlayerAuthenticationPhaseChanged(PlayerAuthenticationPhaseChanged message)
	{
		areMatchmakingRegionsDirty = true;
		MarkDirty();
	}

	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		isPatreonLinkDirty = true;
		MarkDirty();
	}

	private void OnPatreonLinkPhaseChanged(PatreonLinkPhaseChanged message)
	{
		isPatreonLinkDirty = true;
		MarkDirty();
	}
}
