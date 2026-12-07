using System;
using UnityEngine.InputSystem;

public static class InputUtils
{
	public static bool IsGameplayInputAllowed()
	{
		if (GlobalStateManager.UIPhase == UIPhase.Playing)
		{
			return !GlobalStateManager.UIState.IsGameInputBlocked;
		}
		return false;
	}

	public static KeyBindInteraction GetKeyBindInteractionFromInteraction(string interaction, KeyBindInteractionType interactionType)
	{
		switch (interaction)
		{
		case "Press(behavior=1)":
			return KeyBindInteraction.Release;
		case "DoublePress":
			return KeyBindInteraction.DoublePress;
		case "Hold":
			return KeyBindInteraction.Hold;
		case "Toggle":
			return KeyBindInteraction.Toggle;
		default:
			if (interactionType != KeyBindInteractionType.Press)
			{
				return KeyBindInteraction.Continuous;
			}
			return KeyBindInteraction.Press;
		}
	}

	public static KeyBind GetKeyBind(string actionName)
	{
		InputAction inputAction = InputSystem.actions?.FindAction(actionName);
		if (inputAction == null || inputAction.bindings.Count <= 0)
		{
			return null;
		}
		return new KeyBind(inputAction);
	}

	public static KeyBindInteraction GetKeyBindInteraction(KeyBind keyBind)
	{
		return GetKeyBindInteractionFromInteraction(keyBind?.Interactions, KeyBindInteractionType.Press);
	}

	public static int GetScrollDirection(KeyBind keyBind)
	{
		if (keyBind == null)
		{
			return 0;
		}
		int pathScrollDirection = GetPathScrollDirection(keyBind.ModifierPath);
		if (pathScrollDirection == 0)
		{
			return GetPathScrollDirection(keyBind.Path);
		}
		return pathScrollDirection;
	}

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

	public static string GetInteractionFromKeyBindInteraction(KeyBindInteraction keyBindInteraction)
	{
		return keyBindInteraction switch
		{
			KeyBindInteraction.Release => "Press(behavior=1)", 
			KeyBindInteraction.DoublePress => "DoublePress", 
			KeyBindInteraction.Hold => "Hold", 
			KeyBindInteraction.Toggle => "Toggle", 
			_ => string.Empty, 
		};
	}
}
