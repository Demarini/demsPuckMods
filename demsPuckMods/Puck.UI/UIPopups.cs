using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIPopups : UIView
{
	[Header("References")]
	[SerializeField]
	private VisualTreeAsset popupAsset;

	[SerializeField]
	private VisualTreeAsset notificationContentAsset;

	[SerializeField]
	private VisualTreeAsset missingPasswordContentAsset;

	[SerializeField]
	private VisualTreeAsset missingModsContentAsset;

	[SerializeField]
	private VisualTreeAsset keyBindRebindContentAsset;

	[SerializeField]
	private VisualTreeAsset modPreviewAsset;

	[SerializeField]
	private VisualTreeAsset overlayAsset;

	private VisualElement popups;

	private Dictionary<string, Popup> namePopupMap = new Dictionary<string, Popup>();

	private Dictionary<string, Overlay> nameBackdropMap = new Dictionary<string, Overlay>();

	private readonly List<Popup> closingPopups = new List<Popup>();

	protected override bool ShouldBeVisible
	{
		get
		{
			if (namePopupMap.Count <= 0 && nameBackdropMap.Count <= 0)
			{
				return closingPopups.Count > 0;
			}
			return true;
		}
	}

	public override bool BlocksGameInput => namePopupMap.Count > 0;

	protected internal override bool HandleCancel()
	{
		return namePopupMap.Count > 0;
	}

	protected override void Initialize()
	{
		popups = base.View.Query<VisualElement>("Popups");
		ClearPopups();
		popups.Clear();
		UpdateMousePollingRateWarning(GlobalStateManager.MousePollingRateWarningPhase);
	}

	public override void OnDestroy()
	{
		ClearPopups();
		base.OnDestroy();
	}

	private void ClearPopups()
	{
		foreach (Popup value in namePopupMap.Values)
		{
			value.Dispose();
		}
		foreach (Popup closingPopup in closingPopups)
		{
			closingPopup.Dispose();
		}
		foreach (Overlay value2 in nameBackdropMap.Values)
		{
			value2.Dispose();
		}
		namePopupMap.Clear();
		closingPopups.Clear();
		nameBackdropMap.Clear();
	}

	private void ShowPopup(string name, string title, BasePopupContent content, bool showOkButton, bool showCloseButton, object data = null, bool showBackdrop = false, bool showSpinner = false, bool showDontShowAgain = false)
	{
		if (GetPopupByName(name) == null)
		{
			Popup popup = new Popup(popupAsset.Instantiate(), name, title, content, showOkButton, showCloseButton, data, showBackdrop, showSpinner, showDontShowAgain);
			if (popup.ShowBackdrop)
			{
				ShowBackdrop(popup);
			}
			popups.Add(popup.VisualElement);
			namePopupMap.Add(name, popup);
			popup.Initialize();
			popup.VisualElement.BringToFront();
			EventManager.Trigger(new PopupShow(name));
		}
	}

	private void HidePopup(string name)
	{
		Popup popup = GetPopupByName(name);
		if (popup != null)
		{
			namePopupMap.Remove(name);
			closingPopups.Add(popup);
			popup.Close(delegate
			{
				RemoveClosedPopup(popup);
			});
			HideBackdrop(name);
			EventManager.Trigger(new PopupHide(name));
		}
	}

	private void RemoveClosedPopup(Popup popup)
	{
		closingPopups.Remove(popup);
		popups.Remove(popup.VisualElement);
		popup.Dispose();
	}

	private void ShowBackdrop(Popup popup)
	{
		if (!nameBackdropMap.TryGetValue(popup.Name, out var value))
		{
			value = CreateBackdrop(popup);
		}
		value.VisualElement.BringToFront();
		value.Show();
	}

	private Overlay CreateBackdrop(Popup popup)
	{
		string name = popup.Name;
		Overlay backdrop = new Overlay(overlayAsset.Instantiate().Q("Overlay"), name, FadeTransition.Window, FadeTransition.Window, popup.ShowSpinner);
		Overlay overlay = backdrop;
		overlay.Hidden = (Action)Delegate.Combine(overlay.Hidden, (Action)delegate
		{
			backdrop.Dispose();
			nameBackdropMap.Remove(name);
			backdrop.VisualElement.RemoveFromHierarchy();
		});
		nameBackdropMap.Add(name, backdrop);
		popups.Add(backdrop.VisualElement);
		return backdrop;
	}

	private void HideBackdrop(string name)
	{
		if (nameBackdropMap.TryGetValue(name, out var value))
		{
			value.Hide();
		}
	}

	private Popup GetPopupByName(string name)
	{
		if (!namePopupMap.TryGetValue(name, out var value))
		{
			return null;
		}
		return value;
	}

	private PopupNotificationContent CreateNotificationContent(string text)
	{
		return new PopupNotificationContent(notificationContentAsset, text);
	}

	private PopupMissingPasswordContent CreateMissingPasswordContent()
	{
		return new PopupMissingPasswordContent(missingPasswordContentAsset);
	}

	private void UpdateMousePollingRateWarning(MousePollingRateWarningPhase warningPhase)
	{
		if (warningPhase != MousePollingRateWarningPhase.Pending)
		{
			HidePopup("mousePollingRate");
			return;
		}
		PopupNotificationContent content = CreateNotificationContent(string.Format("<align=center>Mouse polling rates over {0}{1}Hz aren't supported yet.<br>Lower yours in your mouse software to avoid stutters.", 1000, "\u00a0"));
		ShowPopup("mousePollingRate", "POLLING RATE TOO HIGH", content, showOkButton: true, showCloseButton: true, null, showBackdrop: false, showSpinner: false, showDontShowAgain: true);
	}

	private static void CloseMousePollingRateWarning(PopupResult popup)
	{
		if (popup.DontShowAgain)
		{
			EventManager.Trigger<MousePollingRateWarningDismissRequested>();
		}
		else
		{
			EventManager.Trigger<MousePollingRateWarningCloseRequested>();
		}
	}

	private PopupMissingModsPopupContent CreateMissingModsContent(string text, string notice, string[] missingModIds)
	{
		return new PopupMissingModsPopupContent(missingModsContentAsset, modPreviewAsset, text, notice, missingModIds);
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<ReconnectionPasswordRequired>(OnReconnectionPasswordRequired);
		Subscribe<ReconnectionModsRequired>(OnReconnectionModsRequired);
		Subscribe<ReconnectionModsInstalling>(OnReconnectionModsInstalling);
		Subscribe<ReconnectionEnded>(OnReconnectionEnded);
		Subscribe<IdentityClickConfirm>(OnIdentityClickConfirm);
		Subscribe<MainMenuClickExitGame>(OnMainMenuClickExitGame);
		Subscribe<PauseMenuClickExitGame>(OnPauseMenuClickExitGame);
		Subscribe<PlayerAuthenticationPhaseChanged>(OnPlayerAuthenticationPhaseChanged);
		Subscribe<PlayerBanned>(OnPlayerBanned);
		Subscribe<PlayerMuted>(OnPlayerMuted);
		Subscribe<PlayerCooldownStarted>(OnPlayerCooldownStarted);
		Subscribe<SettingsClickResetToDefault>(OnSettingsClickResetToDefault);
		Subscribe<PatreonLinkPanelClickUnlink>(OnPatreonLinkPanelClickUnlink);
		Subscribe<NewServerClickReplaceServer>(OnNewServerClickReplaceServer);
		Subscribe<ModEnableBlocked>(OnModEnableBlocked);
		Subscribe<PluginEnableBlocked>(OnPluginEnableBlocked);
		Subscribe<PopupClickOk>(OnPopupClickOk);
		Subscribe<PopupClickClose>(OnPopupClickClose);
		Subscribe<MousePollingRateWarningPhaseChanged>(OnMousePollingRateWarningPhaseChanged);
		Subscribe<KeyBindRebindStart>(OnKeyBindRebindStart);
		Subscribe<KeyBindRebindComplete>(OnKeyBindRebindComplete);
		Subscribe<KeyBindRebindCancel>(OnKeyBindRebindCancel);
	}

	private PopupNotificationContent CreateIncompatibleModContent(BasePlugin<BasePluginState> plugin)
	{
		string text = plugin.Title + " may not be compatible with this version of Puck.";
		string text2 = "\ud83d\udd27 Compatibility Notice<br>";
		text2 += "Incompatible mods can break the user interface, break game mechanics or even crash the game. Enable it at your own risk.";
		return CreateNotificationContent(text + "<br><br>" + text2);
	}

	private void OnReconnectionPasswordRequired(ReconnectionPasswordRequired message)
	{
		PopupMissingPasswordContent content = CreateMissingPasswordContent();
		ShowPopup("missingPassword", "PASSWORD REQUIRED", content, showOkButton: true, showCloseButton: true, null, showBackdrop: true);
	}

	private void OnReconnectionModsRequired(ReconnectionModsRequired message)
	{
		string text = "This server requires the following mods to be installed and enabled in order to join:";
		string text2 = "\ud83d\udccc Safety Notice<br>";
		text2 += "This server requires mods with executable code (.dll files) that run directly on your computer. Steam does not audit mod code, and neither do we. Only proceed if you trust this server's host and its required mods.";
		PopupMissingModsPopupContent content = CreateMissingModsContent(text, text2, message.ModIds);
		ShowPopup("missingMods", "MODS REQUIRED", content, showOkButton: true, showCloseButton: true, null, showBackdrop: true);
	}

	private void OnReconnectionModsInstalling(ReconnectionModsInstalling message)
	{
		string text = $"<align=center>Downloading & installing {message.PendingModCount} mods...";
		PopupNotificationContent content = CreateNotificationContent(text);
		ShowPopup("downloadingMods", "MODS REQUIRED", content, showOkButton: false, showCloseButton: false, null, showBackdrop: true, showSpinner: true);
	}

	private void OnReconnectionEnded(ReconnectionEnded message)
	{
		HidePopup("missingPassword");
		HidePopup("missingMods");
		HidePopup("downloadingMods");
	}

	private void OnIdentityClickConfirm(IdentityClickConfirm message)
	{
		string username = message.Username;
		int number = message.Number;
		PopupNotificationContent content = CreateNotificationContent("<align=center>Identity can be changed once every 24 hours.<br>Are you sure you want to continue?");
		ShowPopup("identity", "IDENTITY", content, showOkButton: true, showCloseButton: true, new IdentityChangeRequested(username, number));
	}

	private void OnMainMenuClickExitGame(MainMenuClickExitGame message)
	{
		PopupNotificationContent content = CreateNotificationContent("<align=center>Are you sure you want to exit the game?");
		ShowPopup("mainMenuExitGame", "EXIT TO DESKTOP", content, showOkButton: true, showCloseButton: true);
	}

	private void OnPauseMenuClickExitGame(PauseMenuClickExitGame message)
	{
		PopupNotificationContent content = CreateNotificationContent("<align=center>Are you sure you want to exit the game?");
		ShowPopup("pauseMenuExitGame", "EXIT TO DESKTOP", content, showOkButton: true, showCloseButton: true);
	}

	private void OnPlayerAuthenticationPhaseChanged(PlayerAuthenticationPhaseChanged message)
	{
		if (message.NewAuthenticationPhase == AuthenticationPhase.Outdated)
		{
			PopupNotificationContent content = CreateNotificationContent("<align=center>Your game version is out of date.<br>Please update your game.");
			ShowPopup("gameOutdated", "UPDATE REQUIRED", content, showOkButton: true, showCloseButton: false, null, showBackdrop: true);
		}
	}

	private void OnPlayerBanned(PlayerBanned message)
	{
		string reason = message.Reason;
		string text = TimeUtils.HumanizeDuration(TimeUtils.GetTimeUntil(message.ExpiresAt));
		string text2 = "<align=center>Your account has been banned<br>Banned for " + text;
		if (!string.IsNullOrEmpty(reason))
		{
			text2 = text2 + "<br><br><align=left>" + reason;
		}
		PopupNotificationContent content = CreateNotificationContent(text2);
		ShowPopup("banned", "BANNED", content, showOkButton: true, showCloseButton: true);
	}

	private void OnPlayerMuted(PlayerMuted message)
	{
		string reason = message.Reason;
		string text = TimeUtils.HumanizeDuration(TimeUtils.GetTimeUntil(message.ExpiresAt));
		string text2 = "<align=center>Your account has been muted<br>Muted for " + text;
		if (!string.IsNullOrEmpty(reason))
		{
			text2 = text2 + "<br><br><align=left>" + reason;
		}
		PopupNotificationContent content = CreateNotificationContent(text2);
		ShowPopup("muted", "MUTED", content, showOkButton: true, showCloseButton: true);
	}

	private void OnPlayerCooldownStarted(PlayerCooldownStarted message)
	{
		string text = TimeUtils.HumanizeDuration(TimeUtils.GetTimeUntil(message.ExpiresAt));
		string text2 = "<align=center>Your account has received a matchmaking cooldown<br>Expires in " + text;
		PopupNotificationContent content = CreateNotificationContent(text2);
		ShowPopup("cooldown", "COOLDOWN", content, showOkButton: true, showCloseButton: true);
	}

	private void OnSettingsClickResetToDefault(SettingsClickResetToDefault message)
	{
		PopupNotificationContent content = CreateNotificationContent("<align=center>This will reset all settings to their default values, including key binds.<br>Are you sure you want to continue?");
		ShowPopup("settingsResetToDefault", "RESET SETTINGS", content, showOkButton: true, showCloseButton: true);
	}

	private void OnPatreonLinkPanelClickUnlink(PatreonLinkPanelClickUnlink message)
	{
		PopupNotificationContent content = CreateNotificationContent("<align=center>You'll lose your Patreon supporter perks right away.<br>Are you sure you want to continue?");
		ShowPopup("unlinkPatreon", "UNLINK PATREON", content, showOkButton: true, showCloseButton: true);
	}

	private void OnNewServerClickReplaceServer(NewServerClickReplaceServer message)
	{
		PopupNotificationContent content = CreateNotificationContent("<align=center>Starting a new server shuts down the one you already have.<br>Are you sure you want to continue?");
		ShowPopup("replaceServer", "REPLACE SERVER", content, showOkButton: true, showCloseButton: true, message.Request);
	}

	private void OnModEnableBlocked(ModEnableBlocked message)
	{
		Mod mod = message.Mod;
		PopupNotificationContent content = CreateIncompatibleModContent(mod);
		ShowPopup("incompatibleMod", "MOD COMPATIBILITY", content, showOkButton: true, showCloseButton: true, mod.Id);
	}

	private void OnPluginEnableBlocked(PluginEnableBlocked message)
	{
		Plugin plugin = message.Plugin;
		PopupNotificationContent content = CreateIncompatibleModContent(plugin);
		ShowPopup("incompatibleMod", "MOD COMPATIBILITY", content, showOkButton: true, showCloseButton: true, plugin.Id);
	}

	private void OnPopupClickOk(PopupClickOk message)
	{
		PopupResult popup = message.Popup;
		HidePopup(popup.Name);
		string text = popup.Name;
		if (text == null)
		{
			return;
		}
		switch (text.Length)
		{
		case 16:
			switch (text[1])
			{
			default:
				return;
			case 'a':
				break;
			case 'o':
				if (text == "mousePollingRate")
				{
					CloseMousePollingRateWarning(popup);
				}
				return;
			}
			if (!(text == "mainMenuExitGame"))
			{
				break;
			}
			goto IL_0149;
		case 15:
			switch (text[0])
			{
			case 'i':
				if (text == "incompatibleMod")
				{
					EventManager.Trigger(new ModForceEnableRequested((string)popup.Data));
				}
				break;
			case 'm':
				if (text == "missingPassword")
				{
					EventManager.Trigger(new ReconnectWithPasswordRequested(popup.Text));
				}
				break;
			}
			break;
		case 13:
			switch (text[0])
			{
			case 'r':
				if (text == "replaceServer")
				{
					EventManager.Trigger((DedicatedServerRequested)popup.Data);
				}
				break;
			case 'u':
				if (text == "unlinkPatreon")
				{
					EventManager.Trigger<PatreonUnlinkRequested>();
				}
				break;
			}
			break;
		case 17:
			if (!(text == "pauseMenuExitGame"))
			{
				break;
			}
			goto IL_0149;
		case 12:
			if (!(text == "gameOutdated"))
			{
				break;
			}
			goto IL_0149;
		case 22:
			if (text == "settingsResetToDefault")
			{
				EventManager.Trigger<SettingsResetRequested>();
			}
			break;
		case 8:
			if (text == "identity")
			{
				EventManager.Trigger((IdentityChangeRequested)popup.Data);
			}
			break;
		case 11:
			if (text == "missingMods")
			{
				EventManager.Trigger<MissingModsInstallRequested>();
			}
			break;
		case 9:
		case 10:
		case 14:
		case 18:
		case 19:
		case 20:
		case 21:
			break;
			IL_0149:
			EventManager.Trigger<GameExitRequested>();
			break;
		}
	}

	private void OnPopupClickClose(PopupClickClose message)
	{
		PopupResult popup = message.Popup;
		HidePopup(popup.Name);
		if (popup.Name == "missingPassword" || popup.Name == "missingMods")
		{
			EventManager.Trigger<ReconnectionCancelRequested>();
		}
		if (popup.Name == "mousePollingRate")
		{
			CloseMousePollingRateWarning(popup);
		}
	}

	private void OnKeyBindRebindStart(KeyBindRebindStart message)
	{
		PopupKeyBindRebindContent content = new PopupKeyBindRebindContent(keyBindRebindContentAsset);
		ShowPopup("keyBindRebind", message.ActionName.ToUpperInvariant(), content, showOkButton: false, showCloseButton: false);
	}

	private void OnKeyBindRebindComplete(KeyBindRebindComplete message)
	{
		HidePopup("keyBindRebind");
	}

	private void OnKeyBindRebindCancel(KeyBindRebindCancel message)
	{
		HidePopup("keyBindRebind");
	}

	private void OnMousePollingRateWarningPhaseChanged(MousePollingRateWarningPhaseChanged message)
	{
		UpdateMousePollingRateWarning(message.NewMousePollingRateWarningPhase);
	}
}
