using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

// Token: 0x020002A4 RID: 676
public class KeyBindRebinder
{
	// Token: 0x14000020 RID: 32
	// (add) Token: 0x060015D7 RID: 5591 RVA: 0x00034EE0 File Offset: 0x000330E0
	// (remove) Token: 0x060015D8 RID: 5592 RVA: 0x00034F18 File Offset: 0x00033118
	public event Action<KeyBindRebindState> Confirmed;

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x060015D9 RID: 5593 RVA: 0x00034F50 File Offset: 0x00033150
	// (remove) Token: 0x060015DA RID: 5594 RVA: 0x00034F88 File Offset: 0x00033188
	public event Action<KeyBindRebindState> Cancelled;

	// Token: 0x1700037F RID: 895
	// (get) Token: 0x060015DB RID: 5595 RVA: 0x00034FC0 File Offset: 0x000331C0
	private static bool IsRebinding
	{
		get
		{
			return GlobalStateManager.KeyBindRebindState.Phase > KeyBindRebindPhase.None;
		}
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x00034FDD File Offset: 0x000331DD
	public void Start(string actionName, bool isComposite)
	{
		this.Cancel();
		GlobalStateManager.KeyBindRebindState = new KeyBindRebindState(KeyBindRebindPhase.Listening, actionName, isComposite, null, null, 0f);
		InputSystem.onAfterUpdate += this.OnAfterUpdate;
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x0003500A File Offset: 0x0003320A
	public void Dispose()
	{
		this.Cancel();
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x00035014 File Offset: 0x00033214
	private void Cancel()
	{
		if (!KeyBindRebinder.IsRebinding)
		{
			return;
		}
		KeyBindRebindState keyBindRebindState = GlobalStateManager.KeyBindRebindState;
		this.Stop();
		Action<KeyBindRebindState> cancelled = this.Cancelled;
		if (cancelled == null)
		{
			return;
		}
		cancelled(keyBindRebindState);
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x00035048 File Offset: 0x00033248
	private void Stop()
	{
		InputSystem.onAfterUpdate -= this.OnAfterUpdate;
		GlobalStateManager.KeyBindRebindState = default(KeyBindRebindState);
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x00035074 File Offset: 0x00033274
	private void Tick()
	{
		KeyBindRebindState keyBindRebindState = GlobalStateManager.KeyBindRebindState;
		if (KeyBindRebinder.IsEscapePressed())
		{
			this.Cancel();
			return;
		}
		keyBindRebindState = KeyBindRebinder.CapturePressedControls(keyBindRebindState);
		bool flag = keyBindRebindState.Path != null && !KeyBindRebinder.IsHeld(keyBindRebindState.ModifierPath) && !KeyBindRebinder.IsHeld(keyBindRebindState.Path);
		if (flag && keyBindRebindState.Phase == KeyBindRebindPhase.Listening)
		{
			KeyBindRebindState keyBindRebindState2 = keyBindRebindState;
			keyBindRebindState2.Phase = KeyBindRebindPhase.Confirming;
			keyBindRebindState2.ConfirmsAt = Time.unscaledTime + 1f;
			keyBindRebindState = keyBindRebindState2;
		}
		else if (flag && Time.unscaledTime >= keyBindRebindState.ConfirmsAt)
		{
			this.Stop();
			Action<KeyBindRebindState> confirmed = this.Confirmed;
			if (confirmed == null)
			{
				return;
			}
			confirmed(keyBindRebindState);
			return;
		}
		GlobalStateManager.KeyBindRebindState = keyBindRebindState;
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x00035124 File Offset: 0x00033324
	private static KeyBindRebindState CapturePressedControls(KeyBindRebindState state)
	{
		foreach (InputDevice inputDevice in InputSystem.devices)
		{
			Keyboard keyboard = inputDevice as Keyboard;
			if (keyboard != null)
			{
				state = KeyBindRebinder.CapturePressedKeys(state, keyboard, true);
				state = KeyBindRebinder.CapturePressedKeys(state, keyboard, false);
			}
			else
			{
				Mouse mouse = inputDevice as Mouse;
				if (mouse != null)
				{
					state = KeyBindRebinder.CaptureIfPressed(state, mouse.leftButton);
					state = KeyBindRebinder.CaptureIfPressed(state, mouse.rightButton);
					state = KeyBindRebinder.CaptureIfPressed(state, mouse.middleButton);
					state = KeyBindRebinder.CaptureIfPressed(state, mouse.backButton);
					state = KeyBindRebinder.CaptureIfPressed(state, mouse.forwardButton);
					state = KeyBindRebinder.CaptureScroll(state, mouse.scroll.ReadValue().y);
				}
			}
		}
		return state;
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x0003520C File Offset: 0x0003340C
	private static KeyBindRebindState CapturePressedKeys(KeyBindRebindState state, Keyboard keyboard, bool areModifiers)
	{
		foreach (KeyControl keyControl in keyboard.allKeys)
		{
			if (keyControl != null && keyControl.wasPressedThisFrame && keyControl != keyboard.escapeKey && KeyBindRebinder.IsModifier(keyControl) == areModifiers)
			{
				state = KeyBindRebinder.Capture(state, "<Keyboard>/" + keyControl.name);
			}
		}
		return state;
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x00035294 File Offset: 0x00033494
	private static KeyBindRebindState CaptureIfPressed(KeyBindRebindState state, ButtonControl button)
	{
		if (!button.wasPressedThisFrame)
		{
			return state;
		}
		return KeyBindRebinder.Capture(state, "<Mouse>/" + button.name);
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x000352B6 File Offset: 0x000334B6
	private static KeyBindRebindState CaptureScroll(KeyBindRebindState state, float scroll)
	{
		if (scroll > 0f)
		{
			return KeyBindRebinder.Capture(state, "<Mouse>/scroll/up");
		}
		if (scroll < 0f)
		{
			return KeyBindRebinder.Capture(state, "<Mouse>/scroll/down");
		}
		return state;
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x000352E4 File Offset: 0x000334E4
	private static KeyBindRebindState Capture(KeyBindRebindState state, string path)
	{
		string text = KeyBindRebinder.IsHeld(state.ModifierPath) ? state.ModifierPath : (KeyBindRebinder.IsHeld(state.Path) ? state.Path : null);
		bool flag = state.IsComposite && text != null && text != path;
		KeyBindRebindState result = state;
		result.Phase = KeyBindRebindPhase.Listening;
		result.ModifierPath = (flag ? text : null);
		result.Path = path;
		return result;
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x0003535C File Offset: 0x0003355C
	private static bool IsModifier(KeyControl key)
	{
		Key keyCode = key.keyCode;
		return keyCode - Key.LeftShift <= 7;
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x00035380 File Offset: 0x00033580
	private static bool IsEscapePressed()
	{
		foreach (InputDevice inputDevice in InputSystem.devices)
		{
			Keyboard keyboard = inputDevice as Keyboard;
			if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x000353EC File Offset: 0x000335EC
	private static bool IsHeld(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		foreach (InputDevice control in InputSystem.devices)
		{
			ButtonControl buttonControl = InputControlPath.TryFindControl(control, path, 0) as ButtonControl;
			if (buttonControl != null && buttonControl.isPressed)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x00035464 File Offset: 0x00033664
	private void OnAfterUpdate()
	{
		InputUpdateType currentUpdateType = InputState.currentUpdateType;
		bool flag = currentUpdateType == InputUpdateType.BeforeRender || currentUpdateType == InputUpdateType.Editor;
		if (flag)
		{
			return;
		}
		this.Tick();
	}
}
