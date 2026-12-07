using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UI;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

[DefaultExecutionOrder(-100)]
public class UIManager : MonoBehaviourSingleton<UIManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("UIManager");

	private readonly EventListener eventListener = new EventListener();

	[HideInInspector]
	public PanelRenderer PanelRenderer;

	[NonSerialized]
	public VisualElement RootVisualElement;

	private static readonly int UIPixelsPerPointId = Shader.PropertyToID("_UIPixelsPerPoint");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<UIView> views = new List<UIView>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<UIView> viewsAwaitingAttach = new List<UIView>();

	private UINavigator navigator;

	private Vector2 lastPointerPosition = Vector2.zero;

	private float publishedPixelsPerPoint;

	private int initializedUIVersion = -1;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		views.Clear();
		viewsAwaitingAttach.Clear();
	}, "UIManager");

	[HideInInspector]
	public PanelSettings PanelSettings => PanelRenderer.panelSettings;

	public override void Awake()
	{
		base.Awake();
		PanelRenderer = GetComponent<PanelRenderer>();
		UIView[] components = GetComponents<UIView>();
		for (int i = 0; i < components.Length; i++)
		{
			RegisterView(components[i]);
		}
		GlobalStateManager.IsMouseOverUI = false;
		navigator = new UINavigator(views);
		navigator.Initialize();
		eventListener.Subscribe<UserInterfaceScaleChanged>(OnUserInterfaceScaleChanged);
		eventListener.Subscribe<KeyBindsLoaded>(OnKeyBindsLoaded);
		eventListener.Subscribe<KeyBindsSaved>(OnKeyBindsSaved);
	}

	private void Start()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		PanelRenderer.RegisterUIReloadCallback(new VersionedUIReloadCallback(OnUIReload));
	}

	private void OnDestroy()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		PanelRenderer.UnregisterUIReloadCallback(new VersionedUIReloadCallback(OnUIReload));
		eventListener.Dispose();
		navigator.Dispose();
		UIView[] components = GetComponents<UIView>();
		for (int i = 0; i < components.Length; i++)
		{
			UnregisterView(components[i]);
		}
	}

	public static void RegisterView(UIView view)
	{
		if (!(view == null) && !views.Contains(view))
		{
			views.Add(view);
			viewsAwaitingAttach.Add(view);
		}
	}

	public static void UnregisterView(UIView view)
	{
		if (views.Remove(view))
		{
			viewsAwaitingAttach.Remove(view);
			view.Detach();
		}
	}

	private void Update()
	{
		if (RootVisualElement != null)
		{
			PublishPanelScaleToShaders();
			AttachViewsAwaitingAttach();
			ApplyViewVisibility();
			if (GlobalStateManager.UIState.IsMouseRequired)
			{
				CheckMouseOverUI();
			}
		}
	}

	private void PublishPanelScaleToShaders()
	{
		float scaledPixelsPerPoint = RootVisualElement.scaledPixelsPerPoint;
		if (!Mathf.Approximately(scaledPixelsPerPoint, publishedPixelsPerPoint))
		{
			publishedPixelsPerPoint = scaledPixelsPerPoint;
			Shader.SetGlobalFloat(UIPixelsPerPointId, scaledPixelsPerPoint);
		}
	}

	private void LateUpdate()
	{
		if (RootVisualElement != null)
		{
			RenderViews();
		}
	}

	private void AttachViews()
	{
		viewsAwaitingAttach.Clear();
		foreach (UIView view in views)
		{
			AttachView(view);
		}
	}

	private void AttachViewsAwaitingAttach()
	{
		for (int i = 0; i < viewsAwaitingAttach.Count; i++)
		{
			AttachView(viewsAwaitingAttach[i]);
		}
		viewsAwaitingAttach.Clear();
	}

	private void AttachView(UIView view)
	{
		try
		{
			view.Attach(RootVisualElement);
		}
		catch (Exception exception)
		{
			LogViewFailure(view, "attach", exception);
		}
	}

	private void ApplyViewVisibility()
	{
		foreach (UIView view in views)
		{
			try
			{
				view.ApplyVisibility();
			}
			catch (Exception exception)
			{
				LogViewFailure(view, "apply visibility", exception);
			}
		}
		RefreshUIState();
	}

	private void RenderViews()
	{
		foreach (UIView view in views)
		{
			RenderView(view);
		}
	}

	private void RenderView(UIView view)
	{
		try
		{
			view.RenderIfDirty();
		}
		catch (Exception exception)
		{
			LogViewFailure(view, "render", exception);
		}
	}

	private static void LogViewFailure(UIView view, string stage, Exception exception)
	{
		Logger.Exception(view.GetType().Name + " failed to " + stage, exception);
	}

	private void SetUIScale(float value)
	{
		PanelSettings.scale = value;
	}

	private void RebuildControlTexts()
	{
		RootVisualElement?.Query<ControlText>().ForEach(delegate(ControlText controlText)
		{
			controlText.Rebuild();
		});
	}

	private void RefreshUIState()
	{
		bool isMouseRequired = views.Exists((UIView view) => view.CapturesInput);
		GlobalStateManager.UIState = new UIState
		{
			IsMouseRequired = isMouseRequired,
			IsGameInputBlocked = views.Exists((UIView view) => view.BlocksGameInput || (view.CapturesInput && !view.AllowsGameInputWhileCapturing)),
			IsClickClaimed = (InputManager.ClickAction.IsPressed() && (GlobalStateManager.UIState.IsClickClaimed || views.Exists((UIView view) => view.ClaimsClick)))
		};
	}

	private void CheckMouseOverUI()
	{
		if (RootVisualElement == null)
		{
			return;
		}
		IPanel panel = RootVisualElement.panel;
		if (panel != null)
		{
			Vector2 vector = InputManager.PointAction.ReadValue<Vector2>();
			if (!(vector == lastPointerPosition))
			{
				lastPointerPosition = vector;
				Vector2 point = UIUtils.ScreenToPanel(panel, vector);
				GlobalStateManager.IsMouseOverUI = panel.Pick(point) != null;
			}
		}
	}

	private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootVisualElement, int version)
	{
		if (version != initializedUIVersion)
		{
			initializedUIVersion = version;
			RootVisualElement = rootVisualElement;
			SetUIScale(SettingsManager.UserInterfaceScale);
			AttachViews();
			EventManager.Trigger<UIReady>();
			ApplyViewVisibility();
			RenderViews();
		}
	}

	private void OnUserInterfaceScaleChanged(UserInterfaceScaleChanged message)
	{
		SetUIScale(message.NewValue);
	}

	private void OnKeyBindsLoaded(KeyBindsLoaded message)
	{
		RebuildControlTexts();
	}

	private void OnKeyBindsSaved(KeyBindsSaved message)
	{
		RebuildControlTexts();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		views.Clear();
		viewsAwaitingAttach.Clear();
	}
}
