using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public class UIOverlays : UIView
{
	private const float GoalFlashPeakOpacity = 0.4f;

	private const float VignetteInnerRadius = 0.5f;

	private const float VignetteOuterRadius = 1.2f;

	private const string LoadingOverlay = "loading";

	private const string ConnectingOverlay = "connecting";

	private const string OnboardingOverlay = "onboarding";

	private const string CameraOverlay = "camera";

	[Header("References")]
	public VisualTreeAsset overlayAsset;

	private VisualElement overlays;

	private VisualElement flashElement;

	private Sequence flashSequence;

	private Texture2D vignetteTexture;

	private Dictionary<string, Overlay> identifierOverlaysMap = new Dictionary<string, Overlay>();

	protected override void Initialize()
	{
		overlays = base.View.Query<VisualElement>("Overlays");
		ClearOverlays();
		if (GlobalStateManager.PlayerState.PlayerData == null)
		{
			ShowOverlay("loading", requiresSpinner: true, fadeIn: false, fadeOut: true);
		}
	}

	protected override void Render()
	{
		RenderStatusOverlay("connecting", GlobalStateManager.ConnectionState.IsConnecting);
		RenderStatusOverlay("onboarding", TutorialManager.IsOnboarding);
	}

	private void RenderStatusOverlay(string identifier, bool shouldShow)
	{
		Overlay value;
		bool flag = identifierOverlaysMap.TryGetValue(identifier, out value) && value.IsShown;
		if (shouldShow != flag)
		{
			if (shouldShow)
			{
				ShowOverlay(identifier, requiresSpinner: true, fadeIn: false, fadeOut: true);
			}
			else
			{
				HideOverlay(identifier);
			}
		}
	}

	public override void OnDestroy()
	{
		flashSequence?.Kill();
		if (vignetteTexture != null)
		{
			UnityEngine.Object.Destroy(vignetteTexture);
		}
		foreach (Overlay value in identifierOverlaysMap.Values)
		{
			value.Dispose();
		}
		base.OnDestroy();
	}

	private void FlashScreen(Color color, float peakOpacity, float rampInSeconds, float holdSeconds, float rampOutSeconds)
	{
		if (vignetteTexture == null)
		{
			vignetteTexture = CreateVignetteTexture();
		}
		if (flashElement == null)
		{
			flashElement = new VisualElement();
			flashElement.style.position = Position.Absolute;
			flashElement.style.left = 0f;
			flashElement.style.right = 0f;
			flashElement.style.top = 0f;
			flashElement.style.bottom = 0f;
			flashElement.style.opacity = 0f;
			flashElement.style.backgroundImage = new StyleBackground(vignetteTexture);
			flashElement.style.backgroundSize = new BackgroundSize(Length.Percent(100f), Length.Percent(100f));
			flashElement.pickingMode = PickingMode.Ignore;
			overlays.Add(flashElement);
		}
		flashElement.BringToFront();
		flashElement.style.unityBackgroundImageTintColor = color;
		flashSequence?.Kill();
		flashSequence = TweenUtils.RampHoldRamp(0f, peakOpacity, rampInSeconds, holdSeconds, rampOutSeconds, Ease.OutQuad, Ease.OutQuad, delegate(float value)
		{
			flashElement.style.opacity = value;
		}).SetClock(Clock.App);
		flashSequence.OnKill(delegate
		{
			flashSequence = null;
		});
	}

	private Texture2D CreateVignetteTexture(int size = 256)
	{
		Texture2D texture2D = new Texture2D(size, size, TextureFormat.RGBA32, mipChain: false)
		{
			wrapMode = TextureWrapMode.Clamp
		};
		Color[] array = new Color[size * size];
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				float num = (float)j / (float)(size - 1) * 2f - 1f;
				float num2 = (float)i / (float)(size - 1) * 2f - 1f;
				float value = Mathf.Sqrt(num * num + num2 * num2);
				float a = EdgeSmoothStep(0.5f, 1.2f, value);
				array[i * size + j] = new Color(1f, 1f, 1f, a);
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	private static float EdgeSmoothStep(float lowerEdge, float upperEdge, float value)
	{
		float num = Mathf.Clamp01((value - lowerEdge) / (upperEdge - lowerEdge));
		return num * num * (3f - 2f * num);
	}

	private void ShowOverlay(string identifier, bool requiresSpinner = false, bool fadeIn = false, bool fadeOut = false, float fadeTime = 0.25f, bool autoHide = false, float hideTimeout = 0.25f)
	{
		Overlay overlay;
		if (!identifierOverlaysMap.ContainsKey(identifier))
		{
			overlay = new Overlay(overlayAsset.Instantiate(), identifier, requiresSpinner);
			Overlay overlay2 = overlay;
			overlay2.Hidden = (Action)Delegate.Combine(overlay2.Hidden, (Action)delegate
			{
				overlay.Dispose();
				identifierOverlaysMap.Remove(identifier);
				overlays.Remove(overlay.VisualElement);
			});
			identifierOverlaysMap.Add(identifier, overlay);
			overlays.Add(overlay.VisualElement);
		}
		else
		{
			overlay = identifierOverlaysMap[identifier];
		}
		overlay.FadeIn = fadeIn;
		overlay.FadeOut = fadeOut;
		overlay.FadeTime = fadeTime;
		overlay.AutoHide = autoHide;
		overlay.HideTimeout = hideTimeout;
		overlay.Show();
	}

	private void HideOverlay(string identifier)
	{
		if (identifierOverlaysMap.ContainsKey(identifier))
		{
			identifierOverlaysMap[identifier].Hide();
		}
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<GoalScored>(OnGoalScored);
		Subscribe<BaseCameraEnabled>(OnBaseCameraEnabled);
		Subscribe<BaseCameraDisabled>(OnBaseCameraDisabled);
		Subscribe<ConnectionStateChanged>(OnConnectionStateChanged);
		Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		Subscribe<TutorialOnboardingChanged>(OnTutorialOnboardingChanged);
	}

	private void OnTutorialOnboardingChanged(TutorialOnboardingChanged message)
	{
		MarkDirty();
	}

	private void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		MarkDirty();
	}

	private void OnGoalScored(GoalScored message)
	{
		FlashScreen(PlayerUtils.GetTeamColor(message.ByTeam), 0.4f, 0.08f, 0.28f, 0.42f);
	}

	private void OnBaseCameraEnabled(BaseCameraEnabled message)
	{
		HideOverlay("camera");
	}

	private void OnBaseCameraDisabled(BaseCameraDisabled message)
	{
		ShowOverlay("camera", requiresSpinner: false, fadeIn: false, fadeOut: true);
	}

	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		if (message.NewPlayerData != null)
		{
			HideOverlay("loading");
		}
	}

	private void ClearOverlays()
	{
		flashSequence?.Kill();
		flashElement = null;
		foreach (Overlay value in identifierOverlaysMap.Values)
		{
			value.Dispose();
		}
		identifierOverlaysMap.Clear();
		overlays.Clear();
	}
}
