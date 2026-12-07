using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

public class KeyBindRebinder
{
	private static bool IsRebinding => GlobalStateManager.KeyBindRebindState.Phase != KeyBindRebindPhase.None;

	public event Action<KeyBindRebindState> Confirmed;

	public event Action<KeyBindRebindState> Cancelled;

	public void Start(string actionName, bool isComposite)
	{
		Cancel();
		GlobalStateManager.KeyBindRebindState = new KeyBindRebindState(KeyBindRebindPhase.Listening, actionName, isComposite);
		InputSystem.onAfterUpdate += OnAfterUpdate;
	}

	public void Dispose()
	{
		Cancel();
	}

	private void Cancel()
	{
		if (IsRebinding)
		{
			KeyBindRebindState keyBindRebindState = GlobalStateManager.KeyBindRebindState;
			Stop();
			this.Cancelled?.Invoke(keyBindRebindState);
		}
	}

	private void Stop()
	{
		InputSystem.onAfterUpdate -= OnAfterUpdate;
		GlobalStateManager.KeyBindRebindState = default(KeyBindRebindState);
	}

	private void Tick()
	{
		KeyBindRebindState keyBindRebindState = GlobalStateManager.KeyBindRebindState;
		if (IsEscapePressed())
		{
			Cancel();
			return;
		}
		keyBindRebindState = CapturePressedControls(keyBindRebindState);
		bool flag = keyBindRebindState.Path != null && !IsHeld(keyBindRebindState.ModifierPath) && !IsHeld(keyBindRebindState.Path);
		if (flag && keyBindRebindState.Phase == KeyBindRebindPhase.Listening)
		{
			keyBindRebindState = keyBindRebindState with
			{
				Phase = KeyBindRebindPhase.Confirming,
				ConfirmsAt = TimeManager.AppTime + 1.0
			};
		}
		else if (flag && TimeManager.AppTime >= keyBindRebindState.ConfirmsAt)
		{
			Stop();
			this.Confirmed?.Invoke(keyBindRebindState);
			return;
		}
		GlobalStateManager.KeyBindRebindState = keyBindRebindState;
	}

	private static KeyBindRebindState CapturePressedControls(KeyBindRebindState state)
	{
		foreach (InputDevice device in InputSystem.devices)
		{
			if (device is Keyboard keyboard)
			{
				state = CapturePressedKeys(state, keyboard, areModifiers: true);
				state = CapturePressedKeys(state, keyboard, areModifiers: false);
			}
			else if (device is Mouse mouse)
			{
				state = CaptureIfPressed(state, mouse.leftButton);
				state = CaptureIfPressed(state, mouse.rightButton);
				state = CaptureIfPressed(state, mouse.middleButton);
				state = CaptureIfPressed(state, mouse.backButton);
				state = CaptureIfPressed(state, mouse.forwardButton);
				state = CaptureScroll(state, mouse.scroll.ReadValue().y);
			}
		}
		return state;
	}

	private static KeyBindRebindState CapturePressedKeys(KeyBindRebindState state, Keyboard keyboard, bool areModifiers)
	{
		foreach (KeyControl allKey in keyboard.allKeys)
		{
			if (allKey != null && allKey.wasPressedThisFrame && allKey != keyboard.escapeKey && IsModifier(allKey) == areModifiers)
			{
				state = Capture(state, "<Keyboard>/" + allKey.name);
			}
		}
		return state;
	}

	private static KeyBindRebindState CaptureIfPressed(KeyBindRebindState state, ButtonControl button)
	{
		if (!button.wasPressedThisFrame)
		{
			return state;
		}
		return Capture(state, "<Mouse>/" + button.name);
	}

	private static KeyBindRebindState CaptureScroll(KeyBindRebindState state, float scroll)
	{
		if (scroll > 0f)
		{
			return Capture(state, "<Mouse>/scroll/up");
		}
		if (scroll < 0f)
		{
			return Capture(state, "<Mouse>/scroll/down");
		}
		return state;
	}

	private static KeyBindRebindState Capture(KeyBindRebindState state, string path)
	{
		string text = (IsHeld(state.ModifierPath) ? state.ModifierPath : (IsHeld(state.Path) ? state.Path : null));
		bool flag = state.IsComposite && text != null && text != path;
		return state with
		{
			Phase = KeyBindRebindPhase.Listening,
			ModifierPath = (flag ? text : null),
			Path = path
		};
	}

	private static bool IsModifier(KeyControl key)
	{
		Key keyCode = key.keyCode;
		if ((uint)(keyCode - 51) <= 7u)
		{
			return true;
		}
		return false;
	}

	private static bool IsEscapePressed()
	{
		foreach (InputDevice device in InputSystem.devices)
		{
			if (device is Keyboard keyboard && keyboard.escapeKey.wasPressedThisFrame)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsHeld(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		foreach (InputDevice device in InputSystem.devices)
		{
			if (InputControlPath.TryFindControl(device, path) is ButtonControl { isPressed: not false })
			{
				return true;
			}
		}
		return false;
	}

	private void OnAfterUpdate()
	{
		InputUpdateType currentUpdateType = InputState.currentUpdateType;
		if ((currentUpdateType != InputUpdateType.BeforeRender && currentUpdateType != InputUpdateType.Editor) || 1 == 0)
		{
			Tick();
		}
	}
}
