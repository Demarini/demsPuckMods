using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Crossfade : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private int ActiveIndex;

		[SerializeField]
		private int Interval;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ActiveIndex_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Interval_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("ActiveIndex", "active-index", null),
				new UxmlAttributeNames("Interval", "interval", null)
			});
		}

		public override object CreateInstance()
		{
			return new Crossfade();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Crossfade crossfade = (Crossfade)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ActiveIndex_UxmlAttributeFlags))
			{
				crossfade.ActiveIndex = ActiveIndex;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Interval_UxmlAttributeFlags))
			{
				crossfade.Interval = Interval;
			}
		}
	}

	private const float FadeDurationSeconds = 0.2f;

	private int activeIndex;

	private int interval;

	private bool isCycling = true;

	private IVisualElementScheduledItem scheduledShowNext;

	private VisualElement shownChild;

	private Tween fadeTween;

	[UxmlAttribute]
	public int ActiveIndex
	{
		get
		{
			return activeIndex;
		}
		set
		{
			if (activeIndex != value)
			{
				activeIndex = value;
				FadeToActiveChild();
			}
		}
	}

	[UxmlAttribute]
	public int Interval
	{
		get
		{
			return interval;
		}
		set
		{
			if (interval != value)
			{
				interval = value;
				RestartCycling();
			}
		}
	}

	public Crossfade()
	{
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
	}

	public void SetCycling(bool value)
	{
		if (isCycling != value)
		{
			isCycling = value;
			RestartCycling();
		}
	}

	public void Show(int index)
	{
		ActiveIndex = index;
		RestartCycling();
	}

	private void ShowNext()
	{
		if (base.childCount != 0)
		{
			ActiveIndex = (ActiveIndex + 1) % base.childCount;
		}
	}

	private void OnAttachToPanel(AttachToPanelEvent e)
	{
		ShowActiveChild();
		RestartCycling();
	}

	private void OnDetachFromPanel(DetachFromPanelEvent e)
	{
		fadeTween?.Kill();
		StopCycling();
	}

	private void RestartCycling()
	{
		StopCycling();
		if (base.panel != null && isCycling && Interval > 0)
		{
			scheduledShowNext = base.schedule.Execute(ShowNext).Every(Interval).StartingIn(Interval);
		}
	}

	private void StopCycling()
	{
		scheduledShowNext?.Pause();
		scheduledShowNext = null;
	}

	private void ShowActiveChild()
	{
		for (int i = 0; i < base.childCount; i++)
		{
			bool flag = i == ActiveIndex;
			SetChildActive(base[i], flag);
			base[i].style.opacity = (flag ? 1f : 0f);
		}
		shownChild = ChildAt(ActiveIndex);
	}

	private void FadeToActiveChild()
	{
		fadeTween?.Kill();
		VisualElement activeChild = ChildAt(ActiveIndex);
		if (base.panel == null || activeChild == null || shownChild == null)
		{
			ShowActiveChild();
			return;
		}
		fadeTween = FadeChild(shownChild, 0f).OnComplete(delegate
		{
			FadeInChild(activeChild);
		});
	}

	private void FadeInChild(VisualElement child)
	{
		SetChildActive(shownChild, isActive: false);
		SetChildActive(child, isActive: true);
		child.style.opacity = 0f;
		shownChild = child;
		fadeTween = FadeChild(child, 1f);
	}

	private Tween FadeChild(VisualElement child, float opacity)
	{
		return DOVirtual.Float(child.style.opacity.value, opacity, 0.2f, delegate(float value)
		{
			child.style.opacity = value;
		}).SetClock(Clock.App);
	}

	private void SetChildActive(VisualElement child, bool isActive)
	{
		child.style.position = ((!isActive) ? Position.Absolute : Position.Relative);
		child.style.visibility = ((!isActive) ? Visibility.Hidden : Visibility.Visible);
		child.SetEnabled(isActive);
	}

	private VisualElement ChildAt(int index)
	{
		if (index < 0 || index >= base.childCount)
		{
			return null;
		}
		return base[index];
	}
}
