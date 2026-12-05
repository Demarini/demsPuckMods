using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

public class UIHUD : UIView
{
	private ProgressBar staminaProgressBar;

	private VisualElement speed;

	private Label speedLabel;

	private Label unitsLabel;

	private VisualElement teamColorBar;

	private VisualElement teamIndicator;

	private Label teamIndicatorLabel;

	private Label teamIndicatorPosition;

	private VisualElement voiceTransmitIndicator;

	private VisualElement voiceTransmitFill;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.Playing && UIView.LocalPlayerPhase == PlayerPhase.Play)
			{
				return !TutorialManager.IsGameUIHidden(TutorialGameUI.Hud);
			}
			return false;
		}
	}

	protected override void Initialize()
	{
		staminaProgressBar = base.View.Query<ProgressBar>("StaminaProgressBar");
		teamColorBar = base.View.Query<VisualElement>("TeamColorBar");
		teamIndicator = base.View.Query<VisualElement>("TeamIndicator");
		teamIndicatorLabel = teamIndicator.Query<Label>("TeamIndicatorLabel");
		teamIndicatorPosition = teamIndicator.Query<Label>("TeamIndicatorPosition");
		speed = base.View.Query<VisualElement>("Speed");
		speedLabel = speed.Query<Label>("SpeedLabel");
		unitsLabel = speed.Query<Label>("UnitsLabel");
		voiceTransmitIndicator = base.View.Query<VisualElement>("VoiceTransmitIndicator");
		voiceTransmitFill = voiceTransmitIndicator.Query<VisualElement>("VoiceTransmitFill");
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			Player localPlayer = PlayerRegistry.LocalPlayer;
			if (IsLocalPlayerRecording(localPlayer))
			{
				SetVoiceLevel(localPlayer.PlayerVoiceRecorder.TransmitLevel);
			}
		}
	}

	private void SetVoiceTransmitting(bool value)
	{
		UIUtils.SetShown(voiceTransmitIndicator, value);
	}

	private void SetVoiceLevel(float level)
	{
		voiceTransmitFill.style.height = Length.Percent(Mathf.Clamp01(level) * 100f);
	}

	private void SetStamina(float value)
	{
		staminaProgressBar.EnableInClassList("warning", value < 0.25f);
		staminaProgressBar.value = value;
	}

	private void SetSpeed(float value)
	{
		float num = (float)Math.Round((SettingsManager.Units == Units.Metric) ? SettingsUtils.GameUnitsToMetric(value) : SettingsUtils.GameUnitsToImperial(value), 1);
		speedLabel.text = num.ToString("F1", CultureInfo.InvariantCulture);
	}

	private void SetTeam(PlayerTeam team)
	{
		UIUtils.SetTeamClass(teamColorBar, team);
		UIUtils.SetTeamClass(teamIndicator, (!GlobalStateManager.Server.IsTutorial) ? team : PlayerTeam.None);
		Label label = teamIndicatorLabel;
		label.text = team switch
		{
			PlayerTeam.Blue => "BLUE", 
			PlayerTeam.Red => "RED", 
			_ => string.Empty, 
		};
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerBodySpawned>(OnPlayerBodySpawned);
		Subscribe<PlayerBodyStaminaChanged>(OnPlayerBodyStaminaChanged);
		Subscribe<PlayerBodySpeedChanged>(OnPlayerBodySpeedChanged);
		Subscribe<PlayerVoiceStarted>(OnPlayerVoiceStarted);
		Subscribe<PlayerVoiceStopped>(OnPlayerVoiceStopped);
		Subscribe<UnitsChanged>(OnUnitsChanged);
		Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		Subscribe<PlayerPositionChanged>(OnPlayerPositionChanged);
		Subscribe<ShowTeamColorBarChanged>(OnShowTeamColorBarChanged);
		Subscribe<ShowGameUserInterfaceChanged>(OnShowGameUserInterfaceChanged);
		Subscribe<ServerChanged>(OnServerChanged);
	}

	private static bool IsLocalPlayerBody(PlayerBody playerBody)
	{
		if ((bool)playerBody.Player)
		{
			return playerBody.Player.IsLocalPlayer;
		}
		return false;
	}

	private void RefreshTeamColorBar()
	{
		bool flag = SettingsManager.ShowTeamColorBar && SettingsManager.ShowGameUserInterface;
		SetTeam(flag ? UIView.LocalTeam : PlayerTeam.None);
	}

	private void OnPlayerBodySpawned(PlayerBodySpawned message)
	{
		if (IsLocalPlayerBody(message.PlayerBody))
		{
			MarkDirty();
		}
	}

	private void OnPlayerBodyStaminaChanged(PlayerBodyStaminaChanged message)
	{
		if (IsLocalPlayerBody(message.PlayerBody))
		{
			MarkDirty();
		}
	}

	private void OnPlayerVoiceStarted(PlayerVoiceStarted message)
	{
		if (message.Player.IsLocalPlayer)
		{
			MarkDirty();
		}
	}

	private void OnPlayerVoiceStopped(PlayerVoiceStopped message)
	{
		if (message.Player.IsLocalPlayer)
		{
			MarkDirty();
		}
	}

	private void OnPlayerBodySpeedChanged(PlayerBodySpeedChanged message)
	{
		if (IsLocalPlayerBody(message.PlayerBody))
		{
			MarkDirty();
		}
	}

	private void OnUnitsChanged(UnitsChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		if (message.Player.IsLocalPlayer)
		{
			MarkDirty();
		}
	}

	private void OnPlayerPositionChanged(PlayerPositionChanged message)
	{
		if (message.Player.IsLocalPlayer)
		{
			MarkDirty();
		}
	}

	private void OnShowTeamColorBarChanged(ShowTeamColorBarChanged message)
	{
		MarkDirty();
	}

	private void OnShowGameUserInterfaceChanged(ShowGameUserInterfaceChanged message)
	{
		MarkDirty();
	}

	private void OnServerChanged(ServerChanged message)
	{
		MarkDirty();
	}

	private static bool IsLocalPlayerRecording(Player localPlayer)
	{
		if ((bool)localPlayer && (bool)localPlayer.PlayerVoiceRecorder)
		{
			return localPlayer.PlayerVoiceRecorder.IsRecording;
		}
		return false;
	}

	protected override void Render()
	{
		unitsLabel.text = ((SettingsManager.Units == Units.Metric) ? "KPH" : "MPH");
		RefreshTeamColorBar();
		Player localPlayer = PlayerRegistry.LocalPlayer;
		SetVoiceTransmitting(IsLocalPlayerRecording(localPlayer));
		PlayerPosition playerPosition = (localPlayer ? localPlayer.PlayerPosition : null);
		teamIndicatorPosition.text = (playerPosition ? playerPosition.Name : string.Empty);
		if ((bool)localPlayer && (bool)localPlayer.PlayerBody)
		{
			SetStamina(localPlayer.PlayerBody.Stamina);
			SetSpeed(localPlayer.PlayerBody.Speed);
		}
	}
}
