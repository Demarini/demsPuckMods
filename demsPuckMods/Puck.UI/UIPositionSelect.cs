using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIPositionSelect : UIView
{
	[Header("Settings")]
	[SerializeField]
	private int updateRate = 30;

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset positionAsset;

	private KeyedElementList<PlayerPosition> positionRows;

	private float updateAccumulator;

	private VisualElement positions;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.Playing)
			{
				return UIView.LocalPlayerPhase == PlayerPhase.PositionSelect;
			}
			return false;
		}
	}

	protected override string ViewName => "PositionsView";

	protected override void Initialize()
	{
		positions = base.View.Query<VisualElement>("Positions");
		positionRows = new KeyedElementList<PlayerPosition>(positions, CreatePosition, UpdatePosition, DisposePosition);
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		updateAccumulator += TimeManager.AppDeltaTime;
		if (updateAccumulator < 1f / (float)updateRate)
		{
			return;
		}
		updateAccumulator = 0f;
		Camera main = Camera.main;
		if (main == null)
		{
			return;
		}
		foreach (KeyValuePair<PlayerPosition, VisualElement> positionRow in positionRows)
		{
			PlayerPosition key = positionRow.Key;
			VisualElement value = positionRow.Value;
			if (!(key == null))
			{
				PositionWorldToScreen(value, key, main);
			}
		}
	}

	private VisualElement CreatePosition(PlayerPosition playerPosition)
	{
		TemplateContainer templateContainer = positionAsset.Instantiate();
		templateContainer.Q<Button>().RegisterCallback<ClickEvent, PlayerPosition>(OnPositionClicked, playerPosition);
		return templateContainer;
	}

	private void DisposePosition(PlayerPosition playerPosition, VisualElement visualElement)
	{
		visualElement.Q<Button>().UnregisterCallback<ClickEvent, PlayerPosition>(OnPositionClicked);
	}

	private void UpdatePosition(PlayerPosition playerPosition, VisualElement visualElement)
	{
		VisualElement visualElement2 = visualElement.Query<VisualElement>("Position");
		Button button = visualElement.Query<Button>();
		Label label = visualElement.Query<Label>("UsernameLabel");
		UIUtils.SetTeamClass(visualElement2, playerPosition.Team);
		visualElement2.EnableInClassList("claimed", playerPosition.IsClaimed);
		button.text = playerPosition.Name.ToString();
		if (playerPosition.IsClaimed)
		{
			label.text = PlayerUtils.GetDisplayName(playerPosition.ClaimedByPlayer);
		}
		else
		{
			label.text = null;
		}
		UIUtils.SetShown(visualElement, UIView.LocalTeam == playerPosition.Team);
	}

	private void PositionWorldToScreen(VisualElement positionVisualElement, PlayerPosition playerPosition, Camera camera)
	{
		bool isBehindCamera;
		Vector2 vector = UIUtils.WorldToPanel(base.View.panel, camera, playerPosition.transform.position, out isBehindCamera);
		if (isBehindCamera)
		{
			positionVisualElement.style.visibility = Visibility.Hidden;
			return;
		}
		positionVisualElement.style.visibility = Visibility.Visible;
		positionVisualElement.style.left = vector.x;
		positionVisualElement.style.top = vector.y;
	}

	private void OnPositionClicked(ClickEvent clickEvent, PlayerPosition playerPosition)
	{
		EventManager.Trigger(new PositionClaimRequested(playerPosition));
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerPositionSpawned>(OnPlayerPositionSpawned);
		Subscribe<PlayerPositionDespawned>(OnPlayerPositionDespawned);
		Subscribe<PlayerPositionClaimedByPlayerChanged>(OnPlayerPositionClaimedByPlayerChanged);
		Subscribe<PlayerSpawned>(OnPlayerSpawned);
		Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
	}

	private void OnPlayerPositionSpawned(PlayerPositionSpawned message)
	{
		MarkDirty();
	}

	private void OnPlayerPositionDespawned(PlayerPositionDespawned message)
	{
		MarkDirty();
	}

	private void OnPlayerPositionClaimedByPlayerChanged(PlayerPositionClaimedByPlayerChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		MarkDirty();
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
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
		positionRows.Reconcile(PlayerRegistry.GetPlayerPositions());
	}
}
