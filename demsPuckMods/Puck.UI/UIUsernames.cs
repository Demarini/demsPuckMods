using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIUsernames : UIView
{
	[Header("Settings")]
	[SerializeField]
	private float yOffset = 2.5f;

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset playerUsernameAsset;

	[HideInInspector]
	public Bounds Bounds;

	private KeyedElementList<PlayerBody> usernameRows;

	private readonly List<PlayerBody> otherPlayerBodies = new List<PlayerBody>();

	private VisualElement usernames;

	[HideInInspector]
	public float MaximumDistance => Mathf.Max(Bounds.size.x, Bounds.size.z);

	[HideInInspector]
	public float FadeRange => MaximumDistance / 4f;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.Playing)
			{
				return SettingsManager.ShowPlayerUsernames;
			}
			return false;
		}
	}

	protected override void Initialize()
	{
		usernames = base.View.Query<VisualElement>("Usernames");
		usernameRows = new KeyedElementList<PlayerBody>(usernames, CreateUsername, UpdateUsername);
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			return;
		}
		Vector3 position = main.transform.position;
		IPanel panel = base.View.panel;
		float num = MaximumDistance * SettingsManager.PlayerUsernamesFadeThreshold;
		float fadeEndDistance = num + FadeRange;
		foreach (KeyValuePair<PlayerBody, VisualElement> usernameRow in usernameRows)
		{
			PlayerBody key = usernameRow.Key;
			VisualElement value = usernameRow.Value;
			if (!(key == null))
			{
				UsernameWorldToScreen(value, key, main, position, panel, num, fadeEndDistance);
			}
		}
	}

	private VisualElement CreateUsername(PlayerBody playerBody)
	{
		return playerUsernameAsset.Instantiate();
	}

	private void UpdateUsername(PlayerBody playerBody, VisualElement visualElement)
	{
		Player player = playerBody.Player;
		if ((bool)player)
		{
			visualElement.Q<Label>("UsernameLabel").text = PlayerUtils.GetDisplayName(player);
		}
	}

	private void UsernameWorldToScreen(VisualElement playerVisualElement, PlayerBody playerBody, Camera camera, Vector3 cameraPosition, IPanel panel, float fadeStartDistance, float fadeEndDistance)
	{
		Vector3 position = playerBody.transform.position;
		float value = Vector3.Distance(cameraPosition, position);
		bool isBehindCamera;
		Vector2 vector = UIUtils.WorldToPanel(panel, camera, position + Vector3.up * yOffset, out isBehindCamera);
		if (isBehindCamera)
		{
			playerVisualElement.style.display = DisplayStyle.None;
			return;
		}
		float value2 = VectorMath.Map(value, fadeStartDistance, fadeEndDistance, 1f, 0f);
		value2 = Mathf.Clamp01(value2);
		playerVisualElement.style.display = DisplayStyle.Flex;
		playerVisualElement.style.left = vector.x;
		playerVisualElement.style.top = vector.y;
		playerVisualElement.style.opacity = new StyleFloat(value2);
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<LevelSpawned>(OnLevelSpawned);
		Subscribe<PlayerBodySpawned>(OnPlayerBodySpawned);
		Subscribe<PlayerBodyDespawned>(OnPlayerBodyDespawned);
		Subscribe<PlayerUsernameChanged>(OnPlayerUsernameChanged);
		Subscribe<PlayerNumberChanged>(OnPlayerNumberChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
	}

	private void OnLevelSpawned(LevelSpawned message)
	{
		Bounds = message.Level.Bounds;
	}

	private void OnPlayerBodySpawned(PlayerBodySpawned message)
	{
		MarkDirty();
	}

	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		MarkDirty();
	}

	private void OnPlayerUsernameChanged(PlayerUsernameChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerNumberChanged(PlayerNumberChanged message)
	{
		MarkDirty();
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnHideOthersIdentityChanged(HideOthersIdentityChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		otherPlayerBodies.Clear();
		foreach (PlayerBody playerBody in PlayerRegistry.GetPlayerBodies())
		{
			if (!playerBody.Player || !playerBody.Player.IsLocalPlayer)
			{
				otherPlayerBodies.Add(playerBody);
			}
		}
		usernameRows.Reconcile(otherPlayerBodies);
	}
}
