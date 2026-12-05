using System;
using UnityEngine.InputSystem;

// Token: 0x020002A1 RID: 673
public static class InputUtils
{
	// Token: 0x060015B1 RID: 5553 RVA: 0x00034930 File Offset: 0x00032B30
	public static bool IsGameplayInputAllowed()
	{
		return GlobalStateManager.UIPhase == UIPhase.Playing && !GlobalStateManager.UIState.IsGameInputBlocked;
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x00034958 File Offset: 0x00032B58
	public static KeyBindInteraction GetKeyBindInteractionFromInteraction(string interaction, KeyBindInteractionType interactionType)
	{
		if (interaction == "Press(behavior=1)")
		{
			return KeyBindInteraction.Release;
		}
		if (interaction == "DoublePress")
		{
			return KeyBindInteraction.DoublePress;
		}
		if (interaction == "Hold")
		{
			return KeyBindInteraction.Hold;
		}
		if (interaction == "Toggle")
		{
			return KeyBindInteraction.Toggle;
		}
		if (interactionType != KeyBindInteractionType.Press)
		{
			return KeyBindInteraction.Continuous;
		}
		return KeyBindInteraction.Press;
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x000349AC File Offset: 0x00032BAC
	public static KeyBind GetKeyBind(string actionName)
	{
		InputActionAsset actions = InputSystem.actions;
		InputAction inputAction = (actions != null) ? actions.FindAction(actionName, false) : null;
		if (inputAction == null || inputAction.bindings.Count <= 0)
		{
			return null;
		}
		return new KeyBind(inputAction);
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x000349E9 File Offset: 0x00032BE9
	public static KeyBindInteraction GetKeyBindInteraction(KeyBind keyBind)
	{
		return InputUtils.GetKeyBindInteractionFromInteraction((keyBind != null) ? keyBind.Interactions : null, KeyBindInteractionType.Press);
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x00034A00 File Offset: 0x00032C00
	public static int GetScrollDirection(KeyBind keyBind)
	{
		if (keyBind == null)
		{
			return 0;
		}
		int pathScrollDirection = InputUtils.GetPathScrollDirection(keyBind.ModifierPath);
		if (pathScrollDirection == 0)
		{
			return InputUtils.GetPathScrollDirection(keyBind.Path);
		}
		return pathScrollDirection;
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x00034A2E File Offset: 0x00032C2E
	private static int GetPathScrollDirection(string path)
	{
		if (string.Equals(path, "<Mouse>/scroll/up", StringComparison.OrdinalIgnoreCase))
		{
			return 1;
		}
		if (string.Equals(path, "<Mouse>/scroll/down", StringComparison.OrdinalIgnoreCase))
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x00034A51 File Offset: 0x00032C51
	public static string GetInteractionFromKeyBindInteraction(KeyBindInteraction keyBindInteraction)
	{
		switch (keyBindInteraction)
		{
		case KeyBindInteraction.Release:
			return "Press(behavior=1)";
		case KeyBindInteraction.DoublePress:
			return "DoublePress";
		case KeyBindInteraction.Hold:
			return "Hold";
		case KeyBindInteraction.Toggle:
			return "Toggle";
		}
		return string.Empty;
	}
}
