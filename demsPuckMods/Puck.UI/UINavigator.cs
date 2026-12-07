using System.Collections.Generic;
using UnityEngine.InputSystem;

public class UINavigator
{
	private readonly EventListener eventListener = new EventListener();

	private readonly IReadOnlyList<UIView> views;

	public UINavigator(IReadOnlyList<UIView> views)
	{
		this.views = views;
		GlobalStateManager.UINavigation = new UINavigation();
	}

	public void Initialize()
	{
		eventListener.Subscribe<UIPhaseChanged>(OnUIPhaseChanged);
		eventListener.Subscribe<MainMenuClickPlay>(OnMainMenuClickPlay);
		eventListener.Subscribe<MainMenuClickPlayer>(OnMainMenuClickPlayer);
		eventListener.Subscribe<MainMenuClickSettings>(OnMainMenuClickSettings);
		eventListener.Subscribe<MainMenuClickMods>(OnMainMenuClickMods);
		eventListener.Subscribe<PlayerMenuClickBack>(OnPlayerMenuClickBack);
		eventListener.Subscribe<PlayerMenuClickIdentity>(OnPlayerMenuClickIdentity);
		eventListener.Subscribe<PlayerMenuClickAppearance>(OnPlayerMenuClickAppearance);
		eventListener.Subscribe<PlayerMenuClickStatistics>(OnPlayerMenuClickStatistics);
		eventListener.Subscribe<PlayerMenuClickMatchHistory>(OnPlayerMenuClickMatchHistory);
		eventListener.Subscribe<IdentityClickClose>(OnIdentityClickClose);
		eventListener.Subscribe<AppearanceClickClose>(OnAppearanceClickClose);
		eventListener.Subscribe<StatisticsClickClose>(OnStatisticsClickClose);
		eventListener.Subscribe<MatchHistoryClickClose>(OnMatchHistoryClickClose);
		eventListener.Subscribe<MatchHistoryClickMatch>(OnMatchHistoryClickMatch);
		eventListener.Subscribe<MatchHistoryClickShownMatch>(OnMatchHistoryClickShownMatch);
		eventListener.Subscribe<AppearanceTabChangeRequested>(OnAppearanceTabChangeRequested);
		eventListener.Subscribe<PauseMenuClickReturnToGame>(OnPauseMenuClickReturnToGame);
		eventListener.Subscribe<PauseMenuClickSettings>(OnPauseMenuClickSettings);
		eventListener.Subscribe<PauseMenuClickServerBrowser>(OnPauseMenuClickServerBrowser);
		eventListener.Subscribe<TeamSelectRequested>(OnTeamSelectRequested);
		eventListener.Subscribe<PositionSelectRequested>(OnPositionSelectRequested);
		eventListener.Subscribe<ServerBrowserClickClose>(OnServerBrowserClickClose);
		eventListener.Subscribe<ServerBrowserClickNewServer>(OnServerBrowserClickNewServer);
		eventListener.Subscribe<ServerBrowserClickDirectConnect>(OnServerBrowserClickDirectConnect);
		eventListener.Subscribe<DirectConnectClickClose>(OnDirectConnectClickClose);
		eventListener.Subscribe<SettingsClickClose>(OnSettingsClickClose);
		eventListener.Subscribe<PatreonLinkShowRequested>(OnPatreonLinkShowRequested);
		eventListener.Subscribe<DedicatedServerRequested>(OnDedicatedServerRequested);
		eventListener.Subscribe<SelfHostedServerRequested>(OnSelfHostedServerRequested);
		eventListener.Subscribe<NewServerClickClose>(OnNewServerClickClose);
		eventListener.Subscribe<ModsClickClose>(OnModsClickClose);
		eventListener.Subscribe<FooterClickInvite>(OnFooterClickInvite);
		eventListener.Subscribe<FriendsClickClose>(OnFriendsClickClose);
		eventListener.Subscribe<PlayClickCompetitive>(OnPlayClickCompetitive);
		eventListener.Subscribe<PlayClickTraining>(OnPlayClickTraining);
		eventListener.Subscribe<PlayClickServerBrowser>(OnPlayClickServerBrowser);
		eventListener.Subscribe<PlayClickClose>(OnPlayClickClose);
		eventListener.Subscribe<TrainingClickClose>(OnTrainingClickClose);
		eventListener.Subscribe<CompetitiveClickClose>(OnCompetitiveClickClose);
		eventListener.Subscribe<TutorialRunCompleted>(OnTutorialRunCompleted);
		eventListener.Subscribe<TutorialCompleteClickClose>(OnTutorialCompleteClickClose);
		InputManager.PauseAction.performed += OnPauseActionPerformed;
		InputManager.AllChatAction.performed += OnAllChatActionPerformed;
		InputManager.TeamChatAction.performed += OnTeamChatActionPerformed;
		InputManager.ScoreboardAction.started += OnScoreboardActionStarted;
		InputManager.ScoreboardAction.canceled += OnScoreboardActionCanceled;
	}

	public void Dispose()
	{
		eventListener.Dispose();
		InputManager.PauseAction.performed -= OnPauseActionPerformed;
		InputManager.AllChatAction.performed -= OnAllChatActionPerformed;
		InputManager.TeamChatAction.performed -= OnTeamChatActionPerformed;
		InputManager.ScoreboardAction.started -= OnScoreboardActionStarted;
		InputManager.ScoreboardAction.canceled -= OnScoreboardActionCanceled;
	}

	private void Navigate(UIScreen screen, UIScreen settingsBackTarget = UIScreen.None)
	{
		UINavigation uINavigation = GlobalStateManager.UINavigation;
		bool flag = screen == UIScreen.Settings && uINavigation.Screen == UIScreen.Settings;
		GlobalStateManager.UINavigation = uINavigation with
		{
			Screen = screen,
			SettingsBackTarget = (flag ? uINavigation.SettingsBackTarget : settingsBackTarget)
		};
	}

	private void SetFriendsOpen(bool isOpen)
	{
		GlobalStateManager.UINavigation = GlobalStateManager.UINavigation with
		{
			IsFriendsOpen = isOpen
		};
	}

	private void SetScoreboardOpen(bool isOpen)
	{
		GlobalStateManager.UINavigation = GlobalStateManager.UINavigation with
		{
			IsScoreboardOpen = isOpen
		};
	}

	private bool IsGameInputBlocked()
	{
		UINavigation uINavigation = GlobalStateManager.UINavigation;
		if (GlobalStateManager.UIPhase == UIPhase.Playing && uINavigation.Screen == UIScreen.None && !uINavigation.IsScoreboardOpen)
		{
			return IsAnyViewBlockingGameInput();
		}
		return true;
	}

	private bool IsAnyViewBlockingGameInput()
	{
		for (int i = 0; i < views.Count; i++)
		{
			if (views[i].BlocksGameInput)
			{
				return true;
			}
		}
		return false;
	}

	private bool OfferCancelToViews()
	{
		for (int i = 0; i < views.Count; i++)
		{
			if (views[i].HandleCancel())
			{
				return true;
			}
		}
		return false;
	}

	private void OnPauseActionPerformed(InputAction.CallbackContext context)
	{
		if (OfferCancelToViews())
		{
			return;
		}
		UINavigation uINavigation = GlobalStateManager.UINavigation;
		if (uINavigation.IsFriendsOpen)
		{
			EventManager.Trigger<FriendsClickClose>();
			return;
		}
		UIScreen backTarget = GetBackTarget(uINavigation.Screen);
		if (backTarget != uINavigation.Screen)
		{
			Navigate(backTarget);
		}
		else if (GlobalStateManager.UIPhase == UIPhase.Playing)
		{
			Navigate(UIScreen.PauseMenu);
		}
	}

	private static UIScreen GetBackTarget(UIScreen screen)
	{
		switch (screen)
		{
		case UIScreen.Play:
		case UIScreen.PlayerMenu:
		case UIScreen.Mods:
			return UIScreen.MainMenu;
		case UIScreen.Identity:
		case UIScreen.Appearance:
		case UIScreen.Statistics:
		case UIScreen.MatchHistory:
			return UIScreen.PlayerMenu;
		case UIScreen.MatchDetails:
			return UIScreen.MatchHistory;
		case UIScreen.Training:
		case UIScreen.Competitive:
			return UIScreen.Play;
		case UIScreen.NewServer:
		case UIScreen.DirectConnect:
			return UIScreen.ServerBrowser;
		case UIScreen.Settings:
		{
			UIScreen settingsBackTarget = GlobalStateManager.UINavigation.SettingsBackTarget;
			if (settingsBackTarget == UIScreen.None)
			{
				return GetMenuScreenForPhase(UIScreen.MainMenu);
			}
			return settingsBackTarget;
		}
		case UIScreen.ServerBrowser:
			return GetMenuScreenForPhase(UIScreen.Play);
		case UIScreen.PauseMenu:
		case UIScreen.TutorialComplete:
			return UIScreen.None;
		default:
			return screen;
		}
	}

	private static UIScreen GetMenuScreenForPhase(UIScreen lockerRoomScreen)
	{
		return GlobalStateManager.UIPhase switch
		{
			UIPhase.LockerRoom => lockerRoomScreen, 
			UIPhase.Playing => UIScreen.PauseMenu, 
			_ => UIScreen.None, 
		};
	}

	private void OnAllChatActionPerformed(InputAction.CallbackContext context)
	{
		RequestChatInput(context, isTeamChat: false);
	}

	private void OnTeamChatActionPerformed(InputAction.CallbackContext context)
	{
		RequestChatInput(context, isTeamChat: true);
	}

	private void RequestChatInput(InputAction.CallbackContext context, bool isTeamChat)
	{
		if (!IsGameInputBlocked())
		{
			EventManager.Trigger(new ChatInputRequested(isTeamChat, GetChatOpenCharacter(context)));
		}
	}

	private static string GetChatOpenCharacter(InputAction.CallbackContext context)
	{
		if (context.control == null || !context.ReadValueAsButton())
		{
			return null;
		}
		return context.control.displayName;
	}

	private void OnScoreboardActionStarted(InputAction.CallbackContext context)
	{
		if (!IsGameInputBlocked())
		{
			SetScoreboardOpen(isOpen: true);
		}
	}

	private void OnScoreboardActionCanceled(InputAction.CallbackContext context)
	{
		SetScoreboardOpen(isOpen: false);
	}

	private void OnMainMenuClickPlay(MainMenuClickPlay message)
	{
		Navigate(UIScreen.Play);
	}

	private void OnMainMenuClickPlayer(MainMenuClickPlayer message)
	{
		Navigate(UIScreen.PlayerMenu);
	}

	private void OnMainMenuClickSettings(MainMenuClickSettings message)
	{
		Navigate(UIScreen.Settings);
	}

	private void OnMainMenuClickMods(MainMenuClickMods message)
	{
		Navigate(UIScreen.Mods);
	}

	private void OnPlayerMenuClickBack(PlayerMenuClickBack message)
	{
		Navigate(GetBackTarget(UIScreen.PlayerMenu));
	}

	private void OnPlayerMenuClickIdentity(PlayerMenuClickIdentity message)
	{
		Navigate(UIScreen.Identity);
	}

	private void OnTutorialRunCompleted(TutorialRunCompleted message)
	{
		Navigate(UIScreen.TutorialComplete);
	}

	private void OnTutorialCompleteClickClose(TutorialCompleteClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.TutorialComplete));
	}

	private void OnPlayerMenuClickAppearance(PlayerMenuClickAppearance message)
	{
		Navigate(UIScreen.Appearance);
	}

	private void OnPlayerMenuClickStatistics(PlayerMenuClickStatistics message)
	{
		Navigate(UIScreen.Statistics);
	}

	private void OnPlayerMenuClickMatchHistory(PlayerMenuClickMatchHistory message)
	{
		Navigate(UIScreen.MatchHistory);
	}

	private void OnIdentityClickClose(IdentityClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.Identity));
	}

	private void OnAppearanceClickClose(AppearanceClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.Appearance));
	}

	private void OnStatisticsClickClose(StatisticsClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.Statistics));
	}

	private void OnMatchHistoryClickClose(MatchHistoryClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.MatchHistory));
	}

	private void OnMatchHistoryClickMatch(MatchHistoryClickMatch message)
	{
		Navigate(UIScreen.MatchDetails);
	}

	private void OnMatchHistoryClickShownMatch(MatchHistoryClickShownMatch message)
	{
		Navigate(GetBackTarget(UIScreen.MatchDetails));
	}

	private void OnAppearanceTabChangeRequested(AppearanceTabChangeRequested message)
	{
		GlobalStateManager.UINavigation = GlobalStateManager.UINavigation with
		{
			AppearanceCategory = message.Category,
			AppearanceSubcategory = message.Subcategory
		};
		EventManager.Trigger(new AppearanceCategoryChanged(message.Category, message.Subcategory));
	}

	private void OnPauseMenuClickReturnToGame(PauseMenuClickReturnToGame message)
	{
		Navigate(GetBackTarget(UIScreen.PauseMenu));
	}

	private void OnPauseMenuClickSettings(PauseMenuClickSettings message)
	{
		Navigate(UIScreen.Settings);
	}

	private void OnPauseMenuClickServerBrowser(PauseMenuClickServerBrowser message)
	{
		Navigate(UIScreen.ServerBrowser);
	}

	private void OnTeamSelectRequested(TeamSelectRequested message)
	{
		ClosePauseMenu();
	}

	private void OnPositionSelectRequested(PositionSelectRequested message)
	{
		ClosePauseMenu();
	}

	private void ClosePauseMenu()
	{
		if (GlobalStateManager.UINavigation.Screen == UIScreen.PauseMenu)
		{
			Navigate(UIScreen.None);
		}
	}

	private void OnServerBrowserClickClose(ServerBrowserClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.ServerBrowser));
	}

	private void OnSettingsClickClose(SettingsClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.Settings));
	}

	private void OnPatreonLinkShowRequested(PatreonLinkShowRequested message)
	{
		Navigate(UIScreen.Settings, GlobalStateManager.UINavigation.Screen);
	}

	private void OnServerBrowserClickNewServer(ServerBrowserClickNewServer message)
	{
		Navigate(UIScreen.NewServer);
	}

	private void OnServerBrowserClickDirectConnect(ServerBrowserClickDirectConnect message)
	{
		Navigate(UIScreen.DirectConnect);
	}

	private void OnDirectConnectClickClose(DirectConnectClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.DirectConnect));
	}

	private void OnDedicatedServerRequested(DedicatedServerRequested message)
	{
		Navigate(UIScreen.ServerBrowser);
	}

	private void OnSelfHostedServerRequested(SelfHostedServerRequested message)
	{
		Navigate(UIScreen.ServerBrowser);
	}

	private void OnNewServerClickClose(NewServerClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.NewServer));
	}

	private void OnModsClickClose(ModsClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.Mods));
	}

	private void OnFooterClickInvite(FooterClickInvite message)
	{
		SetFriendsOpen(isOpen: true);
	}

	private void OnFriendsClickClose(FriendsClickClose message)
	{
		SetFriendsOpen(isOpen: false);
	}

	private void OnPlayClickCompetitive(PlayClickCompetitive message)
	{
		if (TutorialManager.IsCompetitiveUnlocked)
		{
			Navigate(UIScreen.Competitive);
		}
	}

	private void OnPlayClickTraining(PlayClickTraining message)
	{
		Navigate(UIScreen.Training);
	}

	private void OnPlayClickServerBrowser(PlayClickServerBrowser message)
	{
		Navigate(UIScreen.ServerBrowser);
	}

	private void OnPlayClickClose(PlayClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.Play));
	}

	private void OnTrainingClickClose(TrainingClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.Training));
	}

	private void OnCompetitiveClickClose(CompetitiveClickClose message)
	{
		Navigate(GetBackTarget(UIScreen.Competitive));
	}

	private void OnUIPhaseChanged(UIPhaseChanged message)
	{
		UIScreen screen = ((message.NewUIPhase == UIPhase.LockerRoom) ? UIScreen.MainMenu : UIScreen.None);
		GlobalStateManager.UINavigation = new UINavigation
		{
			Screen = screen
		};
	}
}
