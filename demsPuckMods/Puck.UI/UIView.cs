using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

public class UIView : MonoBehaviour
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("UIView");

	private readonly EventListener eventListener = new EventListener();

	[Header("UI Settings")]
	public UIInputCapture InputCapture;

	public bool AlwaysVisible;

	private bool isDirty;

	private Tween transitionTween;

	private readonly List<VisualElement> elementsUnpickedWhileHiding = new List<VisualElement>();

	public bool IsVisible { get; private set; }

	public bool IsFocused { get; protected set; }

	public bool CapturesInput
	{
		get
		{
			if (InputCapture != UIInputCapture.WhileVisible || !IsVisible)
			{
				if (InputCapture == UIInputCapture.WhileFocused)
				{
					return IsFocused;
				}
				return false;
			}
			return true;
		}
	}

	public virtual bool BlocksGameInput => IsFocused;

	public virtual bool AllowsGameInputWhileCapturing => false;

	public virtual bool ClaimsClick => false;

	public VisualElement View { get; private set; }

	public bool IsInitialized => View != null;

	protected UIHighlightMap Highlights { get; private set; }

	protected virtual bool ShouldBeVisible => AlwaysVisible;

	protected virtual UIViewTransition ShowTransition => null;

	protected virtual UIViewTransition HideTransition => ShowTransition;

	protected virtual string ViewName => GetType().Name.Substring(2) + "View";

	protected static PlayerPhase LocalPlayerPhase
	{
		get
		{
			if (!PlayerRegistry.LocalPlayer)
			{
				return PlayerPhase.None;
			}
			return PlayerRegistry.LocalPlayer.GameState.Phase;
		}
	}

	protected static PlayerTeam LocalTeam
	{
		get
		{
			if (!PlayerRegistry.LocalPlayer)
			{
				return PlayerTeam.None;
			}
			return PlayerRegistry.LocalPlayer.Team;
		}
	}

	public virtual void Awake()
	{
		Subscribe<UIHighlightsChanged>(OnUIHighlightsChanged);
	}

	public virtual void OnDestroy()
	{
		transitionTween?.Kill();
		eventListener.Dispose();
	}

	protected void Subscribe<T>(Action<T> handler)
	{
		eventListener.Subscribe(delegate(T message)
		{
			if (IsInitialized)
			{
				handler(message);
			}
		});
	}

	protected virtual void Initialize()
	{
	}

	protected virtual void Render()
	{
	}

	protected void MarkDirty()
	{
		isDirty = true;
	}

	protected virtual void ShowView()
	{
		bool flag = View.style.display.value == DisplayStyle.None;
		transitionTween?.Kill();
		RestorePicking();
		View.style.display = DisplayStyle.Flex;
		if (HideTransition != null && HideTransition != ShowTransition)
		{
			HideTransition.PoseShown(View);
		}
		if (ShowTransition != null)
		{
			if (flag)
			{
				ShowTransition.PoseHidden(View);
			}
			transitionTween = ShowTransition.TweenToShown(View);
		}
	}

	protected virtual void HideView()
	{
		transitionTween?.Kill();
		if (HideTransition == null)
		{
			View.style.display = DisplayStyle.None;
			return;
		}
		StopPicking();
		transitionTween = HideTransition.TweenToHidden(View).OnComplete(HideTransitionedOutView);
	}

	protected virtual void HandleShown()
	{
	}

	protected virtual void HandleHidden()
	{
	}

	protected internal virtual bool HandleCancel()
	{
		return false;
	}

	protected virtual VisualElement ResolveView(VisualElement root)
	{
		return root.Q(ViewName);
	}

	internal void Attach(VisualElement root)
	{
		View = ResolveView(root);
		if (View == null)
		{
			Logger.Error(GetType().Name + " found no " + ViewName + " element");
			return;
		}
		IsVisible = false;
		if (!AlwaysVisible)
		{
			View.style.display = DisplayStyle.None;
		}
		transitionTween?.Kill();
		elementsUnpickedWhileHiding.Clear();
		Highlights = new UIHighlightMap();
		Initialize();
		MarkDirty();
	}

	internal void Detach()
	{
		View?.RemoveFromHierarchy();
		View = null;
		IsVisible = false;
	}

	internal void ApplyVisibility()
	{
		if (!IsInitialized)
		{
			return;
		}
		bool shouldBeVisible = ShouldBeVisible;
		if (IsVisible == shouldBeVisible)
		{
			return;
		}
		IsVisible = shouldBeVisible;
		if (IsVisible)
		{
			MarkDirty();
			if (!AlwaysVisible)
			{
				ShowView();
			}
			HandleShown();
			return;
		}
		if (!AlwaysVisible)
		{
			HideView();
		}
		Highlights.Clear();
		HandleHidden();
		EventManager.Trigger(new ViewHidden(this));
	}

	internal void RenderIfDirty()
	{
		if (isDirty && IsVisible && IsInitialized)
		{
			isDirty = false;
			Highlights.Paint();
			Render();
		}
	}

	private void HideTransitionedOutView()
	{
		View.style.display = DisplayStyle.None;
		RestorePicking();
	}

	private void StopPicking()
	{
		(from element in View.Query<VisualElement>()
			where element.pickingMode == PickingMode.Position
			select element).ForEach(delegate(VisualElement element)
		{
			element.pickingMode = PickingMode.Ignore;
			elementsUnpickedWhileHiding.Add(element);
		});
	}

	private void RestorePicking()
	{
		foreach (VisualElement item in elementsUnpickedWhileHiding)
		{
			item.pickingMode = PickingMode.Position;
		}
		elementsUnpickedWhileHiding.Clear();
	}

	private void OnUIHighlightsChanged(UIHighlightsChanged message)
	{
		MarkDirty();
	}
}
