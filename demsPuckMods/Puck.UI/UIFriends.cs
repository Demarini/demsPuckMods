using System;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIFriends : UIView
{
	[Header("References")]
	public VisualTreeAsset friendAsset;

	private Window friends;

	private VisualElement friendsList;

	private KeyedElementList<string> friendRows;

	private readonly Comparison<string> compareFriendUsernames = CompareFriendUsernames;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.LockerRoom)
			{
				return GlobalStateManager.UINavigation.IsFriendsOpen;
			}
			return false;
		}
	}

	protected override UITransition ShowTransition => FadeTransition.Window;

	protected override void Initialize()
	{
		friends = base.View.Q<Window>("Friends");
		friendsList = friends.Query<VisualElement>("FriendsList");
		friends.CloseClicked += OnClickClose;
		friendRows = new KeyedElementList<string>(friendsList, CreateFriend, UpdateFriend);
	}

	protected override void Render()
	{
		if (SteamManager.IsConnected)
		{
			friendRows.Reconcile(SteamIntegrationManager.GetFriendSteamIds());
			friendRows.Sort(compareFriendUsernames);
		}
	}

	private VisualElement CreateFriend(string steamId)
	{
		TemplateContainer templateContainer = friendAsset.Instantiate();
		templateContainer.Q<Friend>("Friend").InviteButtonClicked = delegate
		{
			OnFriendInviteButtonClicked(steamId);
		};
		return templateContainer;
	}

	private void UpdateFriend(string steamId, VisualElement row)
	{
		Friend friend = row.Q<Friend>("Friend");
		friend.Texture = SteamIntegrationManager.GetAvatar(steamId, AvatarSize.Medium);
		friend.Username = SteamIntegrationManager.GetUsername(steamId);
		friend.CanInvite = !SteamPresenceAndLobbySync.IsFriendInviteCoolingDown(steamId);
	}

	private static int CompareFriendUsernames(string steamIdA, string steamIdB)
	{
		return string.Compare(SteamIntegrationManager.GetUsername(steamIdA), SteamIntegrationManager.GetUsername(steamIdB));
	}

	private void OnClickClose()
	{
		EventManager.Trigger<FriendsClickClose>();
	}

	private void OnFriendInviteButtonClicked(string steamId)
	{
		EventManager.Trigger(new FriendInviteRequested(steamId));
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<SteamConnected>(OnSteamConnected);
		Subscribe<PersonaStateChange>(OnPersonaStateChange);
		Subscribe<FriendInviteCooldownChanged>(OnFriendInviteCooldownChanged);
	}

	private void OnFriendInviteCooldownChanged(FriendInviteCooldownChanged message)
	{
		MarkDirty();
	}

	private void OnSteamConnected(SteamConnected message)
	{
		MarkDirty();
	}

	private void OnPersonaStateChange(PersonaStateChange message)
	{
		MarkDirty();
	}
}
