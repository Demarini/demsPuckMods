using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIMinimap : UIView
{
	private readonly record struct PlayerRow(VisualElement Root, VisualElement Body, VisualElement PlayerElement, Label NumberLabel);

	private const float StickMaxHeight = 3f;

	private const float StickMinScale = 0.5f;

	private const float PuckMaxHeight = 8f;

	private const float PuckMinScale = 0.6f;

	private const float FallenOpacity = 0.4f;

	[Header("Settings")]
	[SerializeField]
	private int updateRate = 120;

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset playerAsset;

	[SerializeField]
	private VisualTreeAsset puckAsset;

	[SerializeField]
	private VisualTreeAsset stickAsset;

	[HideInInspector]
	public Bounds Bounds;

	private VisualElement minimap;

	private VisualElement background;

	private VisualElement foreground;

	private VisualElement markers;

	private VisualElement content;

	private KeyedElementList<PlayerBody, PlayerRow> playerRows;

	private KeyedElementList<Stick, VisualElement> stickRows;

	private KeyedElementList<Puck> puckRows;

	private KeyedElementList<MinimapMarker, MinimapMarkerRow> markerRows;

	private float updateAccumulator;

	protected override bool ShouldBeVisible
	{
		get
		{
			bool flag = GlobalStateManager.UIPhase == UIPhase.Playing && SettingsManager.ShowGameUserInterface && !TutorialManager.IsGameUIHidden(TutorialGameUI.Minimap);
			if (flag)
			{
				PlayerPhase localPlayerPhase = UIView.LocalPlayerPhase;
				bool flag2 = (uint)(localPlayerPhase - 3) <= 2u;
				flag = flag2;
			}
			return flag;
		}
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
		updateAccumulator = Mathf.Min(updateAccumulator - 1f / (float)updateRate, 1f / (float)updateRate);
		PlayerTeam localTeam = UIView.LocalTeam;
		foreach (KeyValuePair<MinimapMarker, MinimapMarkerRow> markerRow in markerRows)
		{
			if ((bool)markerRow.Key)
			{
				markerRow.Value.Follow(localTeam);
			}
		}
		foreach (KeyValuePair<PlayerBody, PlayerRow> playerRow in playerRows)
		{
			PlayerBody key = playerRow.Key;
			VisualElement root = playerRow.Value.Root;
			VisualElement body = playerRow.Value.Body;
			if ((bool)key)
			{
				float num = ((localTeam == PlayerTeam.Blue) ? key.transform.rotation.eulerAngles.y : (key.transform.rotation.eulerAngles.y + 180f));
				ApplyMinimapTranslate(root, key.transform.position, localTeam);
				body.style.rotate = new Rotate(num);
				bool flag = SettingsManager.ShowMinimapFallenIndicator && key.HasFallen;
				root.style.opacity = (flag ? 0.4f : 1f);
			}
		}
		foreach (KeyValuePair<Stick, VisualElement> stickRow in stickRows)
		{
			Stick key2 = stickRow.Key;
			VisualElement value = stickRow.Value;
			if (!key2 || !key2.Player)
			{
				continue;
			}
			if (!SettingsManager.ShowMinimapSticks)
			{
				value.parent.style.display = DisplayStyle.None;
				continue;
			}
			value.parent.style.display = DisplayStyle.Flex;
			Vector3 bladeHandlePosition = key2.BladeHandlePosition;
			float num2 = key2.BladeHandleRotation.eulerAngles.y;
			if (localTeam == PlayerTeam.Red)
			{
				num2 += 180f;
			}
			num2 -= key2.BladeAngle;
			ApplyMinimapTranslate(value.parent, bladeHandlePosition, localTeam);
			value.style.rotate = new Rotate(num2);
			float num3 = HeightToScale(bladeHandlePosition.y, 3f, 0.5f);
			float num4 = num3;
			if (SettingsManager.ShowMinimapFallenIndicator && (bool)key2.Player.PlayerBody && key2.Player.PlayerBody.HasFallen)
			{
				num4 *= 0.4f;
			}
			value.style.scale = new StyleScale(new Scale(new Vector2(num3, 1f)));
			value.style.opacity = num4;
		}
		foreach (KeyValuePair<Puck, VisualElement> puckRow in puckRows)
		{
			Puck key3 = puckRow.Key;
			VisualElement value2 = puckRow.Value;
			if ((bool)key3)
			{
				ApplyMinimapTranslate(value2, key3.transform.position, localTeam);
				if (SettingsManager.ShowMinimapPuckElevation)
				{
					float num5 = HeightToScale(key3.transform.position.y, 8f, 0.6f);
					value2.style.opacity = num5;
					value2.style.scale = new StyleScale(new Scale(new Vector2(num5, num5)));
				}
				else
				{
					value2.style.opacity = 1f;
					value2.style.scale = new StyleScale(new Scale(Vector2.one));
				}
			}
		}
	}

	private void ApplyMinimapTranslate(VisualElement element, Vector3 worldPosition, PlayerTeam localTeam)
	{
		Vector2 minimapOffset = GetMinimapOffset(worldPosition, localTeam);
		element.style.translate = new Translate(minimapOffset.x, minimapOffset.y);
	}

	private Vector2 GetMinimapOffset(Vector3 worldPosition, PlayerTeam localTeam)
	{
		Vector3 position = ((localTeam == PlayerTeam.Blue) ? worldPosition : (-worldPosition));
		Vector2 vector = WorldPositionToMinimapPosition(position, Bounds);
		return new Vector2(0f - vector.x, vector.y);
	}

	private static float HeightToScale(float worldY, float maxHeight, float minScale)
	{
		return Mathf.Lerp(1f, minScale, Mathf.Clamp01(Mathf.Abs(worldY) / maxHeight));
	}

	protected override void Initialize()
	{
		minimap = base.View.Query<VisualElement>("Minimap");
		background = minimap.Query<VisualElement>("Background");
		foreground = minimap.Query<VisualElement>("Foreground");
		markers = minimap.Query<VisualElement>("Markers");
		content = minimap.Query<VisualElement>("Content");
		playerRows = new KeyedElementList<PlayerBody, PlayerRow>(content, CreatePlayer, (PlayerRow row) => row.Root, UpdatePlayer, null, insertAtBack: true);
		stickRows = new KeyedElementList<Stick, VisualElement>(content, CreateStick, (VisualElement row) => row.parent, UpdateStick, null, insertAtBack: true);
		puckRows = new KeyedElementList<Puck>(content, CreatePuck);
		markerRows = new KeyedElementList<MinimapMarker, MinimapMarkerRow>(markers, (MinimapMarker marker) => new MinimapMarkerRow(marker, GetMinimapOffset), (MinimapMarkerRow row) => row.Root, delegate(MinimapMarker marker, MinimapMarkerRow row)
		{
			row.Paint();
		});
	}

	private PlayerRow CreatePlayer(PlayerBody playerBody)
	{
		TemplateContainer templateContainer = playerAsset.Instantiate();
		VisualElement visualElement = templateContainer.Q("Player");
		return new PlayerRow(templateContainer, templateContainer.Q("Body"), visualElement, visualElement.Q<Label>("NumberLabel"));
	}

	private void UpdatePlayer(PlayerBody playerBody, PlayerRow row)
	{
		Player player = playerBody.Player;
		if ((bool)player)
		{
			VisualElement playerElement = row.PlayerElement;
			Label numberLabel = row.NumberLabel;
			UIUtils.SetTeamClass(playerElement, player.Team);
			playerElement.EnableInClassList("isLocalPlayer", player.IsLocalPlayer);
			numberLabel.text = PlayerUtils.GetDisplayNumber(player).ToString();
		}
	}

	private VisualElement CreatePuck(Puck puck)
	{
		TemplateContainer templateContainer = puckAsset.Instantiate();
		VisualElement visualElement = templateContainer.Q(null, "minimapPuck");
		if (visualElement != null)
		{
			visualElement.generateVisualContent = DrawPuckDot;
		}
		return templateContainer;
	}

	private static void DrawPuckDot(MeshGenerationContext context)
	{
		Rect contentRect = context.visualElement.contentRect;
		if (!(contentRect.width <= 0f) && !(contentRect.height <= 0f))
		{
			UIUtils.FillCircle(context.painter2D, contentRect.center, Mathf.Min(contentRect.width, contentRect.height) / 2f, Color.black);
		}
	}

	private VisualElement CreateStick(Stick stick)
	{
		return stickAsset.Instantiate().Q(null, "minimapStick");
	}

	private void UpdateStick(Stick stick, VisualElement stickElement)
	{
		UIUtils.SetTeamClass(stickElement, stick.Player ? stick.Player.Team : PlayerTeam.None);
	}

	private Vector2 WorldPositionToMinimapPosition(Vector3 position, Bounds bounds)
	{
		Vector2 vector = new Vector2((position.x + bounds.center.x) / bounds.size.x, (position.z + bounds.center.z) / bounds.size.z);
		Vector2 vector2 = new Vector2(content.resolvedStyle.width, content.resolvedStyle.height);
		return new Vector2(vector2.x * vector.x, vector2.y * vector.y);
	}

	public void SetOpacity(float opacity)
	{
		minimap.style.opacity = opacity;
	}

	public void SetPosition(Vector2 position)
	{
		Length x = new Length(VectorMath.Map(position.x, 0f, 100f, 0f, -100f), LengthUnit.Percent);
		Length y = new Length(VectorMath.Map(position.y, 0f, 100f, 0f, -100f), LengthUnit.Percent);
		Length x2 = new Length(0f - x.value, LengthUnit.Percent);
		Length y2 = new Length(0f - y.value, LengthUnit.Percent);
		minimap.style.left = new Length(position.x, LengthUnit.Percent);
		minimap.style.top = new Length(position.y, LengthUnit.Percent);
		minimap.style.translate = new Translate(x, y);
		minimap.style.transformOrigin = new TransformOrigin(x2, y2);
	}

	private void SetBackgroundOpacity(float opacity)
	{
		background.style.opacity = opacity;
	}

	public void SetScale(float scale)
	{
		minimap.style.scale = new Vector2(scale, scale);
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<LevelSpawned>(OnLevelSpawned);
		Subscribe<PlayerBodySpawned>(OnPlayerBodySpawned);
		Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		Subscribe<PlayerNumberChanged>(OnPlayerNumberChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
		Subscribe<PlayerBodyDespawned>(OnPlayerBodyDespawned);
		Subscribe<PuckSpawned>(OnPuckSpawned);
		Subscribe<PuckDespawned>(OnPuckDespawned);
		Subscribe<StickSpawned>(OnStickSpawned);
		Subscribe<StickDespawned>(OnStickDespawned);
		Subscribe<MinimapMarkerAdded>(OnMinimapMarkerAdded);
		Subscribe<MinimapMarkerRemoved>(OnMinimapMarkerRemoved);
		Subscribe<MinimapOpacityChanged>(OnMinimapOpacityChanged);
		Subscribe<MinimapHorizontalPositionChanged>(OnMinimapHorizontalPositionChanged);
		Subscribe<MinimapVerticalPositionChanged>(OnMinimapVerticalPositionChanged);
		Subscribe<MinimapBackgroundOpacityChanged>(OnMinimapBackgroundOpacityChanged);
		Subscribe<MinimapScaleChanged>(OnMinimapScaleChanged);
	}

	private void OnLevelSpawned(LevelSpawned message)
	{
		Bounds = message.Level.Bounds;
	}

	private void OnPlayerBodySpawned(PlayerBodySpawned message)
	{
		MarkDirty();
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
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

	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		MarkDirty();
	}

	private void OnPuckSpawned(PuckSpawned message)
	{
		MarkDirty();
	}

	private void OnPuckDespawned(PuckDespawned message)
	{
		MarkDirty();
	}

	private void OnStickSpawned(StickSpawned message)
	{
		MarkDirty();
	}

	private void OnStickDespawned(StickDespawned message)
	{
		MarkDirty();
	}

	private void OnMinimapMarkerAdded(MinimapMarkerAdded message)
	{
		MarkDirty();
	}

	private void OnMinimapMarkerRemoved(MinimapMarkerRemoved message)
	{
		MarkDirty();
	}

	private void OnMinimapOpacityChanged(MinimapOpacityChanged message)
	{
		MarkDirty();
	}

	private void OnMinimapHorizontalPositionChanged(MinimapHorizontalPositionChanged message)
	{
		MarkDirty();
	}

	private void OnMinimapVerticalPositionChanged(MinimapVerticalPositionChanged message)
	{
		MarkDirty();
	}

	private void OnMinimapBackgroundOpacityChanged(MinimapBackgroundOpacityChanged message)
	{
		MarkDirty();
	}

	private void OnMinimapScaleChanged(MinimapScaleChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		SetOpacity(SettingsManager.MinimapOpacity);
		SetBackgroundOpacity(SettingsManager.MinimapBackgroundOpacity);
		SetPosition(new Vector2(SettingsManager.MinimapHorizontalPosition, SettingsManager.MinimapVerticalPosition));
		SetScale(SettingsManager.MinimapScale);
		playerRows.Reconcile(PlayerRegistry.GetPlayerBodies());
		stickRows.Reconcile(PlayerRegistry.GetSticks());
		puckRows.Reconcile(PuckRegistry.GetPucks(includeReplay: true));
		markerRows.Reconcile(MinimapMarkerRegistry.GetMarkers());
	}
}
