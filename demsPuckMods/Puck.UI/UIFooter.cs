using System;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIFooter : UIView
{
	[Header("References")]
	public VisualTreeAsset userAsset;

	private VisualElement footer;

	private VisualElement left;

	private VisualElement center;

	private VisualElement right;

	private VisualElement localUserContainer;

	private TemplateContainer localUserInstance;

	private User localUser;

	private Mmr mmr;

	private VisualElement party;

	private VisualElement partyUsers;

	private TemplateContainer createPartyIconButtonInstance;

	private IconButton createPartyIconButton;

	private TemplateContainer inviteIconButtonInstance;

	private IconButton inviteIconButton;

	private TemplateContainer leavePartyIconButtonInstance;

	private IconButton leavePartyIconButton;

	private TemplateContainer disbandPartyIconButtonInstance;

	private IconButton disbandPartyIconButton;

	private KeyedElementList<string> partyUserRows;

	private UniversalButton matchmakingButton;

	protected override bool ShouldBeVisible => IsShownInPhase(GlobalStateManager.UIPhase);

	public static bool IsShownInPhase(UIPhase phase)
	{
		return phase == UIPhase.LockerRoom;
	}

	protected override void Initialize()
	{
		footer = base.View.Query<VisualElement>("Footer");
		left = footer.Query<VisualElement>("Left");
		center = footer.Query<VisualElement>("Center");
		right = footer.Query<VisualElement>("Right");
		localUserContainer = left.Query<VisualElement>("LocalUserContainer");
		localUserInstance = localUserContainer.Query<TemplateContainer>("LocalUser");
		localUser = localUserInstance.Q<User>();
		mmr = left.Q("LocalUserMmr").Q<Mmr>();
		party = right.Query<VisualElement>("Party");
		partyUsers = party.Query<VisualElement>("Users");
		createPartyIconButtonInstance = party.Query<TemplateContainer>("CreatePartyIconButtonContainer");
		createPartyIconButton = createPartyIconButtonInstance.Query<IconButton>();
		createPartyIconButton.clicked += OnClickCreateParty;
		inviteIconButtonInstance = party.Query<TemplateContainer>("InviteIconButtonContainer");
		inviteIconButton = inviteIconButtonInstance.Query<IconButton>();
		inviteIconButton.clicked += OnClickInvite;
		leavePartyIconButtonInstance = party.Query<TemplateContainer>("LeavePartyIconButtonContainer");
		leavePartyIconButton = leavePartyIconButtonInstance.Query<IconButton>();
		leavePartyIconButton.clicked += OnClickLeaveParty;
		disbandPartyIconButtonInstance = party.Query<TemplateContainer>("DisbandPartyIconButtonContainer");
		disbandPartyIconButton = disbandPartyIconButtonInstance.Query<IconButton>();
		disbandPartyIconButton.clicked += OnClickDisbandParty;
		partyUserRows = new KeyedElementList<string>(partyUsers, CreatePartyUser, UpdatePartyUser);
		matchmakingButton = center.Q("MatchmakingUniversalButtonContainer").Q<UniversalButton>();
		matchmakingButton.clicked += OnClickMatchmaking;
	}

	protected override void Render()
	{
		RenderLocalUser();
		RenderParty();
		RenderMatchmaking();
	}

	private void RenderLocalUser()
	{
		PlayerData playerData = GlobalStateManager.PlayerState.PlayerData;
		mmr.Value = playerData?.mmr;
		string steamId = SteamIntegrationManager.GetSteamId();
		bool flag = !string.IsNullOrEmpty(steamId);
		UIUtils.SetShown(localUserInstance, flag);
		if (flag)
		{
			localUser.Username = ((playerData != null && !string.IsNullOrEmpty(playerData.username)) ? PlayerUtils.GetDisplayName(steamId, playerData.number, playerData.username) : GetSteamUsername(steamId));
			localUser.AvatarTexture = SteamIntegrationManager.GetAvatar(steamId, AvatarSize.Medium);
			UIUtils.SetStatusClasses(localUser, PlayerUtils.GetDisplaySupporterLevel(playerData?.supporterLevel ?? 0, SettingsManager.HideMySupporterLevel), PlayerUtils.GetDisplayAdminLevel(playerData?.adminLevel ?? 0, SettingsManager.HideMyAdminLevel));
		}
	}

	private static string GetSteamUsername(string steamId)
	{
		if (!SettingsManager.HideMyIdentity)
		{
			return SteamIntegrationManager.GetUsername(steamId);
		}
		return "PLAYER";
	}

	private void RenderParty()
	{
		PlayerPartyData partyData = GlobalStateManager.PlayerState.PartyData;
		bool flag = partyData != null;
		bool isPartyOwner = GlobalStateManager.PlayerState.IsPartyOwner;
		partyUserRows.Reconcile(partyData?.memberSteamIds ?? Array.Empty<string>());
		UIUtils.SetShown(partyUsers, partyUserRows.Count > 0);
		SetCreatePartyButtonVisibility(!flag && SteamManager.IsConnected);
		SetInviteButtonVisibility(flag);
		SetLeavePartyButtonVisibility(flag && !isPartyOwner);
		SetDisbandPartyButtonVisibility(flag && isPartyOwner);
	}

	private void RenderMatchmaking()
	{
		MatchmakingStatus current = MatchmakingStatus.GetCurrent();
		bool flag = GlobalStateManager.UINavigation.Screen == UIScreen.Competitive;
		bool flag2 = current.IsActionOfferedOutsideCompetitive || (flag && current.Action != MatchmakingAction.None);
		UIUtils.SetShown(matchmakingButton, flag2);
		if (flag2)
		{
			current.PaintAction(matchmakingButton);
		}
	}

	private VisualElement CreatePartyUser(string steamId)
	{
		TemplateContainer templateContainer = userAsset.Instantiate();
		templateContainer.AddToClassList("small");
		templateContainer.AddToClassList("hideUsername");
		return templateContainer;
	}

	private void UpdatePartyUser(string steamId, VisualElement row)
	{
		User user = row.Q<User>();
		user.Username = SteamIntegrationManager.GetUsername(steamId);
		user.AvatarTexture = SteamIntegrationManager.GetAvatar(steamId, AvatarSize.Medium);
	}

	private void SetCreatePartyButtonVisibility(bool show)
	{
		UIUtils.SetShown(createPartyIconButtonInstance, show);
	}

	private void SetInviteButtonVisibility(bool show)
	{
		UIUtils.SetShown(inviteIconButtonInstance, show);
	}

	private void SetLeavePartyButtonVisibility(bool show)
	{
		UIUtils.SetShown(leavePartyIconButtonInstance, show);
	}

	private void SetDisbandPartyButtonVisibility(bool show)
	{
		UIUtils.SetShown(disbandPartyIconButtonInstance, show);
	}

	private void OnClickCreateParty()
	{
		EventManager.Trigger<PartyCreateRequested>();
	}

	private void OnClickInvite()
	{
		EventManager.Trigger<FooterClickInvite>();
	}

	private void OnClickLeaveParty()
	{
		EventManager.Trigger<PartyLeaveRequested>();
	}

	private void OnClickDisbandParty()
	{
		EventManager.Trigger<PartyDisbandRequested>();
	}

	private void OnClickMatchmaking()
	{
		MatchmakingStatus.GetCurrent().RequestAction();
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<SteamConnected>(OnSteamConnected);
		Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		Subscribe<PlayerPartyDataChanged>(OnPlayerPartyDataChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideMySupporterLevelChanged>(OnHideMySupporterLevelChanged);
		Subscribe<HideMyAdminLevelChanged>(OnHideMyAdminLevelChanged);
		Subscribe<UINavigationChanged>(OnUINavigationChanged);
		Subscribe<MatchmakingStateChanged>(OnMatchmakingStateChanged);
	}

	private void OnSteamConnected(SteamConnected message)
	{
		MarkDirty();
	}

	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		MarkDirty();
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnHideMySupporterLevelChanged(HideMySupporterLevelChanged message)
	{
		MarkDirty();
	}

	private void OnHideMyAdminLevelChanged(HideMyAdminLevelChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerPartyDataChanged(PlayerPartyDataChanged message)
	{
		MarkDirty();
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		MarkDirty();
	}

	private void OnMatchmakingStateChanged(MatchmakingStateChanged message)
	{
		MarkDirty();
	}
}
