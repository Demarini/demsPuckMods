using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(AudioSource), typeof(UIManager))]
public class UISoundPlayer : MonoBehaviour
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("UISoundPlayer");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<string> HoverSoundProperty = new CustomStyleProperty<string>("--hover-sound");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<string> PressSoundProperty = new CustomStyleProperty<string>("--press-sound");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<string> ClickSoundProperty = new CustomStyleProperty<string>("--click-sound");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<string> ReleaseSoundProperty = new CustomStyleProperty<string>("--release-sound");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<string> OpenSoundProperty = new CustomStyleProperty<string>("--open-sound");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly CustomStyleProperty<string> ChangeSoundProperty = new CustomStyleProperty<string>("--change-sound");

	private const float ChangeSoundIntervalSeconds = 0.05f;

	private const string NoSound = "none";

	private readonly EventListener eventListener = new EventListener();

	private readonly Dictionary<UISound, AudioSource> voices = new Dictionary<UISound, AudioSource>();

	[Header("References")]
	[SerializeField]
	private AudioClip selectAudioClip;

	[SerializeField]
	private AudioClip clickAudioClip;

	[SerializeField]
	private AudioClip notificationAudioClip;

	[SerializeField]
	private AudioClip whooshAudioClip;

	[SerializeField]
	private AudioClip tickAudioClip;

	[SerializeField]
	private AudioClip successAudioClip;

	private AudioSource voiceTemplate;

	private UIManager uiManager;

	private VisualElement panelRoot;

	private VisualElement pressedElement;

	private VisualElement clickWatchedControl;

	private VisualElement hoverHeldByCapture;

	private double lastChangeSoundTime = double.NegativeInfinity;

	private void Awake()
	{
		voiceTemplate = GetComponent<AudioSource>();
		uiManager = GetComponent<UIManager>();
		eventListener.Subscribe<UIReady>(OnUIReady);
		eventListener.Subscribe<UISoundPlayRequested>(OnUISoundPlayRequested);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
		UnregisterControlSounds();
	}

	private void RegisterControlSounds(VisualElement newPanelRoot)
	{
		panelRoot = newPanelRoot;
		panelRoot.RegisterCallback<PointerEnterEvent>(OnPointerEnter, TrickleDown.TrickleDown);
		panelRoot.RegisterCallback<PointerLeaveEvent>(OnPointerLeave, TrickleDown.TrickleDown);
		panelRoot.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
		panelRoot.RegisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
		panelRoot.RegisterCallback<PointerCancelEvent>(OnPointerCancel, TrickleDown.TrickleDown);
		panelRoot.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut, TrickleDown.TrickleDown);
		panelRoot.RegisterCallback<FocusInEvent>(OnFocusIn, TrickleDown.TrickleDown);
		panelRoot.RegisterCallback<ChangeEvent<float>>(OnFloatChanged, TrickleDown.TrickleDown);
		panelRoot.RegisterCallback<ChangeEvent<int>>(OnIntChanged, TrickleDown.TrickleDown);
	}

	private void UnregisterControlSounds()
	{
		if (panelRoot != null)
		{
			panelRoot.UnregisterCallback<PointerEnterEvent>(OnPointerEnter, TrickleDown.TrickleDown);
			panelRoot.UnregisterCallback<PointerLeaveEvent>(OnPointerLeave, TrickleDown.TrickleDown);
			panelRoot.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
			panelRoot.UnregisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
			panelRoot.UnregisterCallback<PointerCancelEvent>(OnPointerCancel, TrickleDown.TrickleDown);
			panelRoot.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut, TrickleDown.TrickleDown);
			panelRoot.UnregisterCallback<FocusInEvent>(OnFocusIn, TrickleDown.TrickleDown);
			panelRoot.UnregisterCallback<ChangeEvent<float>>(OnFloatChanged, TrickleDown.TrickleDown);
			panelRoot.UnregisterCallback<ChangeEvent<int>>(OnIntChanged, TrickleDown.TrickleDown);
			panelRoot = null;
			pressedElement = null;
			hoverHeldByCapture = null;
			StopWatchingForClick();
		}
	}

	private void Play(UISound sound, float pitch)
	{
		AudioClip clip = GetClip(sound);
		if (clip == null)
		{
			Logger.Error($"No audio clip assigned for UI sound {sound}");
			return;
		}
		AudioSource orAddVoice = GetOrAddVoice(sound);
		orAddVoice.clip = clip;
		orAddVoice.pitch = pitch;
		orAddVoice.Play();
	}

	private AudioSource GetOrAddVoice(UISound sound)
	{
		if (voices.TryGetValue(sound, out var value))
		{
			return value;
		}
		value = base.gameObject.AddComponent<AudioSource>();
		value.outputAudioMixerGroup = voiceTemplate.outputAudioMixerGroup;
		value.volume = voiceTemplate.volume;
		value.priority = voiceTemplate.priority;
		value.spatialBlend = voiceTemplate.spatialBlend;
		value.bypassEffects = voiceTemplate.bypassEffects;
		value.bypassListenerEffects = voiceTemplate.bypassListenerEffects;
		value.bypassReverbZones = voiceTemplate.bypassReverbZones;
		value.ignoreListenerPause = voiceTemplate.ignoreListenerPause;
		value.playOnAwake = false;
		voices.Add(sound, value);
		return value;
	}

	private AudioClip GetClip(UISound sound)
	{
		return sound switch
		{
			UISound.Select => selectAudioClip, 
			UISound.Click => clickAudioClip, 
			UISound.Notification => notificationAudioClip, 
			UISound.Whoosh => whooshAudioClip, 
			UISound.Tick => tickAudioClip, 
			UISound.Success => successAudioClip, 
			_ => null, 
		};
	}

	private void PlayDeclared(VisualElement control, CustomStyleProperty<string> property)
	{
		if (TryGetDeclaredSound(control, property, out var sound))
		{
			Play(sound, 1f);
		}
	}

	private void PlayNearestDeclared(VisualElement element, CustomStyleProperty<string> property)
	{
		PlayDeclared(FindDeclaringControl(element, property), property);
	}

	private void PlayChangeSound(VisualElement control)
	{
		if (UIUtils.IsWithin(pressedElement, control) && TryGetDeclaredSound(control, ChangeSoundProperty, out var sound) && !(TimeManager.AppTime - lastChangeSoundTime < 0.05000000074505806))
		{
			lastChangeSoundTime = TimeManager.AppTime;
			Play(sound, 1f);
		}
	}

	private void WatchForClick(VisualElement control)
	{
		StopWatchingForClick();
		if (control != null)
		{
			clickWatchedControl = control;
			clickWatchedControl.RegisterCallback<PointerUpEvent>(OnWatchedControlPointerUp, TrickleDown.TrickleDown);
		}
	}

	private void StopWatchingForClick()
	{
		if (clickWatchedControl != null)
		{
			clickWatchedControl.UnregisterCallback<PointerUpEvent>(OnWatchedControlPointerUp, TrickleDown.TrickleDown);
			clickWatchedControl = null;
		}
	}

	private static bool TryGetDeclaredSound(VisualElement control, CustomStyleProperty<string> property, out UISound sound)
	{
		sound = UISound.Select;
		if (control == null || !control.enabledInHierarchy)
		{
			return false;
		}
		if (!control.customStyle.TryGetValue(property, out var value))
		{
			return false;
		}
		if (string.Equals(value, "none", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (Enum.TryParse<UISound>(value, ignoreCase: true, out sound))
		{
			return true;
		}
		Logger.Error("Unknown UI sound in " + property.name + " on " + control.name + ": " + value);
		return false;
	}

	private static bool IsHoverableUnderCapture(VisualElement element, int pointerId)
	{
		IEventHandler eventHandler = element?.panel?.GetCapturingElement(pointerId);
		if (eventHandler != null)
		{
			return eventHandler == element;
		}
		return true;
	}

	private static VisualElement FindDeclaringControl(VisualElement element, CustomStyleProperty<string> property)
	{
		for (VisualElement visualElement = element; visualElement != null; visualElement = visualElement.parent)
		{
			if (visualElement.customStyle.TryGetValue(property, out var _))
			{
				return visualElement;
			}
		}
		return null;
	}

	private void OnPointerEnter(PointerEnterEvent e)
	{
		VisualElement visualElement = e.target as VisualElement;
		string value;
		if (IsHoverableUnderCapture(visualElement, e.pointerId))
		{
			PlayDeclared(visualElement, HoverSoundProperty);
		}
		else if (visualElement != null && visualElement.customStyle.TryGetValue(HoverSoundProperty, out value))
		{
			hoverHeldByCapture = visualElement;
		}
	}

	private void OnPointerLeave(PointerLeaveEvent e)
	{
		if (e.target == hoverHeldByCapture)
		{
			hoverHeldByCapture = null;
		}
	}

	private void OnPointerDown(PointerDownEvent e)
	{
		if (e.button == 0)
		{
			pressedElement = e.target as VisualElement;
			WatchForClick(FindDeclaringControl(pressedElement, ClickSoundProperty));
			PlayNearestDeclared(pressedElement, PressSoundProperty);
		}
	}

	private void OnPointerUp(PointerUpEvent e)
	{
		if (e.button == 0)
		{
			pressedElement = null;
			PlayNearestDeclared(e.target as VisualElement, ReleaseSoundProperty);
		}
	}

	private void OnPointerCancel(PointerCancelEvent e)
	{
		pressedElement = null;
		StopWatchingForClick();
	}

	private void OnPointerCaptureOut(PointerCaptureOutEvent e)
	{
		VisualElement control = hoverHeldByCapture;
		pressedElement = null;
		hoverHeldByCapture = null;
		PlayDeclared(control, HoverSoundProperty);
	}

	private void OnWatchedControlPointerUp(PointerUpEvent e)
	{
		VisualElement visualElement = clickWatchedControl;
		StopWatchingForClick();
		if (e.button == 0 && visualElement.ContainsPoint(visualElement.WorldToLocal(e.position)))
		{
			PlayDeclared(visualElement, ClickSoundProperty);
		}
	}

	private void OnFocusIn(FocusInEvent e)
	{
		VisualElement visualElement = FindDeclaringControl(e.target as VisualElement, OpenSoundProperty);
		if (visualElement != null && !UIUtils.IsWithin(e.relatedTarget as VisualElement, visualElement))
		{
			PlayDeclared(visualElement, OpenSoundProperty);
		}
	}

	private void OnFloatChanged(ChangeEvent<float> e)
	{
		PlayChangeSound(e.target as VisualElement);
	}

	private void OnIntChanged(ChangeEvent<int> e)
	{
		PlayChangeSound(e.target as VisualElement);
	}

	private void OnUIReady(UIReady message)
	{
		VisualElement visualTree = uiManager.RootVisualElement.panel.visualTree;
		if (panelRoot != visualTree)
		{
			UnregisterControlSounds();
			RegisterControlSounds(visualTree);
		}
	}

	private void OnUISoundPlayRequested(UISoundPlayRequested message)
	{
		Play(message.Sound, message.Pitch);
	}
}
