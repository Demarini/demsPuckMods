using System;
using System.Collections.Generic;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.InputSystem;

// Token: 0x0200029E RID: 670
public static class InputManager
{
	// Token: 0x17000374 RID: 884
	// (get) Token: 0x06001593 RID: 5523 RVA: 0x000337D6 File Offset: 0x000319D6
	public static IReadOnlyDictionary<string, KeyBind> KeyBinds
	{
		get
		{
			return InputManager.keyBinds;
		}
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x000337E0 File Offset: 0x000319E0
	public static void Initialize()
	{
		InputSystem.RegisterInteraction<DoublePressInteraction>(null);
		InputSystem.RegisterInteraction<ToggleInteraction>(null);
		InputManager.DisableControllers();
		InputSystem.onDeviceChange += InputManager.OnInputDeviceChange;
		InputActionAsset actions = InputSystem.actions;
		InputManager.MoveForwardAction = actions.FindAction("Move Forward", false);
		InputManager.MoveBackwardAction = actions.FindAction("Move Backward", false);
		InputManager.TurnLeftAction = actions.FindAction("Turn Left", false);
		InputManager.TurnRightAction = actions.FindAction("Turn Right", false);
		InputManager.StickAction = actions.FindAction("Stick", false);
		InputManager.BladeAngleUpAction = actions.FindAction("Blade Angle Up", false);
		InputManager.BladeAngleDownAction = actions.FindAction("Blade Angle Down", false);
		InputManager.SlideAction = actions.FindAction("Slide", false);
		InputManager.SprintAction = actions.FindAction("Sprint", false);
		InputManager.TrackAction = actions.FindAction("Track", false);
		InputManager.LookAction = actions.FindAction("Look", false);
		InputManager.JumpAction = actions.FindAction("Jump", false);
		InputManager.StopAction = actions.FindAction("Stop", false);
		InputManager.TwistLeftAction = actions.FindAction("Twist Left", false);
		InputManager.TwistRightAction = actions.FindAction("Twist Right", false);
		InputManager.DashLeftAction = actions.FindAction("Dash Left", false);
		InputManager.DashRightAction = actions.FindAction("Dash Right", false);
		InputManager.ExtendLeftAction = actions.FindAction("Extend Left", false);
		InputManager.ExtendRightAction = actions.FindAction("Extend Right", false);
		InputManager.LateralLeftAction = actions.FindAction("Lateral Left", false);
		InputManager.LateralRightAction = actions.FindAction("Lateral Right", false);
		InputManager.TalkAction = actions.FindAction("Talk", false);
		InputManager.AllChatAction = actions.FindAction("All Chat", false);
		InputManager.TeamChatAction = actions.FindAction("Team Chat", false);
		InputManager.PauseAction = actions.FindAction("Pause", false);
		InputManager.PositionSelectAction = actions.FindAction("Position Select", false);
		InputManager.RespawnPuckAction = actions.FindAction("Respawn Puck", false);
		InputManager.UseAction = actions.FindAction("Use", false);
		InputManager.ScoreboardAction = actions.FindAction("Scoreboard", false);
		InputManager.VoteYesAction = actions.FindAction("Vote Yes", false);
		InputManager.VoteNoAction = actions.FindAction("Vote No", false);
		InputManager.QuickChat1Action = actions.FindAction("Quick Chat 1", false);
		InputManager.QuickChat2Action = actions.FindAction("Quick Chat 2", false);
		InputManager.QuickChat3Action = actions.FindAction("Quick Chat 3", false);
		InputManager.QuickChat4Action = actions.FindAction("Quick Chat 4", false);
		InputManager.QuickChat5Action = actions.FindAction("Quick Chat 5", false);
		InputManager.Debug1Action = actions.FindAction("Debug 1", false);
		InputManager.Debug2Action = actions.FindAction("Debug 2", false);
		InputManager.Debug3Action = actions.FindAction("Debug 3", false);
		InputManager.Debug4Action = actions.FindAction("Debug 4", false);
		InputManager.ArrowUpAction = actions.FindAction("Arrow Up", false);
		InputManager.ArrowDownAction = actions.FindAction("Arrow Down", false);
		InputManager.ArrowLeftAction = actions.FindAction("Arrow Left", false);
		InputManager.ArrowRightAction = actions.FindAction("Arrow Right", false);
		InputManager.PointAction = actions.FindAction("Point", false);
		InputManager.ClickAction = actions.FindAction("Click", false);
		InputManager.RightClickAction = actions.FindAction("RightClick", false);
		InputManager.inputActions = new List<InputAction>
		{
			InputManager.MoveForwardAction,
			InputManager.MoveBackwardAction,
			InputManager.TurnLeftAction,
			InputManager.TurnRightAction,
			InputManager.StickAction,
			InputManager.BladeAngleUpAction,
			InputManager.BladeAngleDownAction,
			InputManager.SlideAction,
			InputManager.SprintAction,
			InputManager.TrackAction,
			InputManager.LookAction,
			InputManager.JumpAction,
			InputManager.StopAction,
			InputManager.TwistLeftAction,
			InputManager.TwistRightAction,
			InputManager.DashLeftAction,
			InputManager.DashRightAction,
			InputManager.ExtendLeftAction,
			InputManager.ExtendRightAction,
			InputManager.LateralLeftAction,
			InputManager.LateralRightAction,
			InputManager.TalkAction,
			InputManager.AllChatAction,
			InputManager.TeamChatAction,
			InputManager.PauseAction,
			InputManager.PositionSelectAction,
			InputManager.RespawnPuckAction,
			InputManager.UseAction,
			InputManager.ScoreboardAction,
			InputManager.VoteYesAction,
			InputManager.VoteNoAction,
			InputManager.QuickChat1Action,
			InputManager.QuickChat2Action,
			InputManager.QuickChat3Action,
			InputManager.QuickChat4Action,
			InputManager.QuickChat5Action,
			InputManager.Debug1Action,
			InputManager.Debug2Action,
			InputManager.Debug3Action,
			InputManager.Debug4Action,
			InputManager.ArrowUpAction,
			InputManager.ArrowDownAction,
			InputManager.ArrowLeftAction,
			InputManager.ArrowRightAction,
			InputManager.PointAction,
			InputManager.ClickAction,
			InputManager.RightClickAction
		};
		InputManager.rebindableInputActions = new List<InputAction>
		{
			InputManager.MoveForwardAction,
			InputManager.MoveBackwardAction,
			InputManager.TurnLeftAction,
			InputManager.TurnRightAction,
			InputManager.BladeAngleUpAction,
			InputManager.BladeAngleDownAction,
			InputManager.SlideAction,
			InputManager.SprintAction,
			InputManager.TrackAction,
			InputManager.LookAction,
			InputManager.JumpAction,
			InputManager.StopAction,
			InputManager.TwistLeftAction,
			InputManager.TwistRightAction,
			InputManager.DashLeftAction,
			InputManager.DashRightAction,
			InputManager.ExtendLeftAction,
			InputManager.ExtendRightAction,
			InputManager.LateralLeftAction,
			InputManager.LateralRightAction,
			InputManager.TalkAction,
			InputManager.AllChatAction,
			InputManager.TeamChatAction,
			InputManager.PositionSelectAction,
			InputManager.RespawnPuckAction,
			InputManager.UseAction,
			InputManager.ScoreboardAction,
			InputManager.VoteYesAction,
			InputManager.VoteNoAction,
			InputManager.Debug1Action
		};
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			InputManager.LoadKeyBinds();
		}
		InputManager.AddSettingsEventListeners();
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x00033EA8 File Offset: 0x000320A8
	public static void Dispose()
	{
		InputSystem.onDeviceChange -= InputManager.OnInputDeviceChange;
		InputManager.eventListener.Dispose();
		InputManager.keyBindRebinder.Dispose();
		InputManager.keyBindRebinder.Confirmed -= InputManager.OnKeyBindRebindConfirmed;
		InputManager.keyBindRebinder.Cancelled -= InputManager.OnKeyBindRebindCancelled;
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			InputManager.SaveKeyBinds();
		}
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x00033F14 File Offset: 0x00032114
	private static void AddSettingsEventListeners()
	{
		InputManager.keyBindRebinder.Confirmed += InputManager.OnKeyBindRebindConfirmed;
		InputManager.keyBindRebinder.Cancelled += InputManager.OnKeyBindRebindCancelled;
		InputManager.eventListener.Subscribe<KeyBindRebindRequested>(new Action<KeyBindRebindRequested>(InputManager.OnKeyBindRebindRequested));
		InputManager.eventListener.Subscribe<KeyBindInteractionChangeRequested>(new Action<KeyBindInteractionChangeRequested>(InputManager.OnKeyBindInteractionChangeRequested));
		InputManager.eventListener.Subscribe<SettingsResetRequested>(new Action<SettingsResetRequested>(InputManager.OnSettingsResetRequested));
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x00033F8F File Offset: 0x0003218F
	private static void OnKeyBindRebindRequested(KeyBindRebindRequested message)
	{
		InputManager.RebindButtonInteractively(message.ActionName);
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x00033F9D File Offset: 0x0003219D
	private static void OnKeyBindInteractionChangeRequested(KeyBindInteractionChangeRequested message)
	{
		InputManager.SetActionInteractions(message.ActionName, InputUtils.GetInteractionFromKeyBindInteraction(message.Interaction));
		InputManager.SaveKeyBinds();
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x00033FBC File Offset: 0x000321BC
	private static void OnSettingsResetRequested(SettingsResetRequested message)
	{
		InputManager.ResetToDefault();
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x00033FC3 File Offset: 0x000321C3
	private static void OnInputDeviceChange(InputDevice device, InputDeviceChange change)
	{
		if (change == InputDeviceChange.Added || change == InputDeviceChange.Reconnected || change == InputDeviceChange.Enabled)
		{
			InputManager.TryDisableController(device);
		}
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x00033FD8 File Offset: 0x000321D8
	private static void DisableControllers()
	{
		foreach (InputDevice device in InputSystem.devices)
		{
			InputManager.TryDisableController(device);
		}
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x0003402C File Offset: 0x0003222C
	private static bool IsController(InputDevice device)
	{
		return device is Gamepad || device is Joystick;
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x00034041 File Offset: 0x00032241
	private static void TryDisableController(InputDevice device)
	{
		if (!InputManager.IsController(device))
		{
			return;
		}
		if (device.enabled)
		{
			InputSystem.DisableDevice(device, false);
		}
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x0003405C File Offset: 0x0003225C
	private static void LoadKeyBinds()
	{
		try
		{
			string @string = SaveManager.GetString("keyBinds", null);
			if (string.IsNullOrEmpty(@string))
			{
				throw new Exception("No saved key binds found");
			}
			Dictionary<string, KeyBind> dictionary = JsonSerializer.Deserialize<Dictionary<string, KeyBind>>(@string, null);
			List<string> list = new List<string>();
			foreach (InputAction inputAction in InputManager.rebindableInputActions)
			{
				if (!dictionary.ContainsKey(inputAction.name))
				{
					list.Add(inputAction.name);
				}
			}
			InputManager.keyBinds.Clear();
			foreach (KeyValuePair<string, KeyBind> keyValuePair in dictionary)
			{
				string key = keyValuePair.Key;
				KeyBind value = keyValuePair.Value;
				InputAction inputAction2 = InputManager.FindRebindableAction(key);
				value.InputAction = inputAction2;
				if (value.InputAction == null)
				{
					InputManager.Logger.Warning("Cannot load key bind for " + key + " because it is not rebindable");
				}
				else
				{
					InputManager.keyBinds.Add(key, value);
					InputManager.ApplyKeyBind(value);
				}
			}
			if (list.Count > 0)
			{
				InputManager.Logger.Info("Adding default key binds for " + string.Join(", ", list));
				InputManager.SaveKeyBinds();
			}
			InputManager.Logger.Info(string.Format("Loaded {0} key binds: {1}", InputManager.keyBinds.Count, @string));
			EventManager.Trigger<KeyBindsLoaded>(new KeyBindsLoaded(InputManager.keyBinds));
		}
		catch (Exception ex)
		{
			InputManager.Logger.Warning("Failed to load key binds: " + ex.Message);
			InputManager.SaveKeyBinds();
			InputManager.LoadKeyBinds();
		}
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x00034250 File Offset: 0x00032450
	private static void ApplyKeyBind(KeyBind keyBind)
	{
		string name = keyBind.InputAction.name;
		InputManager.RebindAction(name, keyBind.ModifierPath, keyBind.Path);
		InputManager.SetActionInteractions(name, keyBind.Interactions);
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x0003427C File Offset: 0x0003247C
	public static string GetKeyBindDisplayString(InputAction action)
	{
		KeyBind keyBind;
		return InputManager.GetKeyBindDisplayString(InputManager.keyBinds.TryGetValue(action.name, out keyBind) ? keyBind : new KeyBind(action));
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x000342AC File Offset: 0x000324AC
	public static string GetKeyBindDisplayString(KeyBind keyBind)
	{
		if (keyBind.IsComposite)
		{
			string str = null;
			if (!string.IsNullOrEmpty(keyBind.ModifierPath))
			{
				str = str + InputManager.GetBindingDisplayString(keyBind.InputAction, 1) + "+";
			}
			return str + InputManager.GetBindingDisplayString(keyBind.InputAction, 2);
		}
		return InputManager.GetBindingDisplayString(keyBind.InputAction, 0);
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x0003430C File Offset: 0x0003250C
	private static string GetBindingDisplayString(InputAction action, int bindingIndex)
	{
		string text = action.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions);
		if (string.IsNullOrWhiteSpace(text) || StringUtils.HasControlCharacter(text))
		{
			string effectivePath = action.bindings[bindingIndex].effectivePath;
			text = effectivePath.Substring(effectivePath.LastIndexOf('/') + 1);
		}
		return text.ToUpper();
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x00034360 File Offset: 0x00032560
	private static void SaveKeyBinds()
	{
		try
		{
			foreach (InputAction inputAction in InputManager.rebindableInputActions)
			{
				if (!InputManager.keyBinds.ContainsKey(inputAction.name))
				{
					KeyBind value = new KeyBind(inputAction);
					InputManager.keyBinds.Add(inputAction.name, value);
				}
				else
				{
					InputManager.keyBinds[inputAction.name].Update(inputAction);
				}
			}
			string text = JsonSerializer.Serialize<Dictionary<string, KeyBind>>(InputManager.keyBinds, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			SaveManager.SetString("keyBinds", text);
			InputManager.Logger.Info(string.Format("Saved {0} key binds: {1}", InputManager.keyBinds.Count, text));
			EventManager.Trigger<KeyBindsSaved>(new KeyBindsSaved(InputManager.keyBinds));
		}
		catch (Exception ex)
		{
			InputManager.Logger.Error("Failed to save key binds: " + ex.Message);
		}
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x00034470 File Offset: 0x00032670
	public static void ResetToDefault()
	{
		InputManager.Logger.Info("Resetting key binds to default");
		foreach (InputAction action in InputManager.rebindableInputActions)
		{
			action.RemoveAllBindingOverrides();
		}
		InputManager.SaveKeyBinds();
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x000344D4 File Offset: 0x000326D4
	private static void RebindButtonInteractively(string actionName)
	{
		InputAction inputAction = InputManager.FindRebindableAction(actionName);
		if (inputAction == null)
		{
			InputManager.Logger.Warning("Cannot rebind action " + actionName + " because it is not rebindable");
			return;
		}
		bool isComposite = inputAction.bindings[0].isComposite;
		InputManager.keyBindRebinder.Start(actionName, isComposite);
		inputAction.Disable();
		InputManager.Logger.Info("Rebinding " + actionName);
		EventManager.Trigger<KeyBindRebindStart>(new KeyBindRebindStart(actionName, isComposite));
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x00034554 File Offset: 0x00032754
	private static void OnKeyBindRebindConfirmed(KeyBindRebindState rebind)
	{
		InputAction inputAction = InputManager.FindRebindableAction(rebind.ActionName);
		string effectiveInteractions = inputAction.bindings[0].effectiveInteractions;
		inputAction.Enable();
		InputManager.RebindAction(rebind.ActionName, rebind.ModifierPath, rebind.Path);
		InputManager.SetActionInteractions(rebind.ActionName, effectiveInteractions);
		string text = string.IsNullOrEmpty(rebind.ModifierPath) ? string.Empty : (rebind.ModifierPath + " + ");
		InputManager.Logger.Info(string.Concat(new string[]
		{
			"Rebound ",
			rebind.ActionName,
			" to ",
			text,
			rebind.Path
		}));
		EventManager.Trigger<KeyBindRebindComplete>(new KeyBindRebindComplete(rebind.ActionName));
		InputManager.SaveKeyBinds();
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x0003462C File Offset: 0x0003282C
	private static void OnKeyBindRebindCancelled(KeyBindRebindState rebind)
	{
		InputAction inputAction = InputManager.FindRebindableAction(rebind.ActionName);
		if (inputAction != null)
		{
			inputAction.Enable();
		}
		InputManager.Logger.Info("Rebinding " + rebind.ActionName + " was cancelled");
		EventManager.Trigger<KeyBindRebindCancel>(new KeyBindRebindCancel(rebind.ActionName));
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x00034684 File Offset: 0x00032884
	private static void RebindAction(string actionName, string modifierPath = null, string path = null)
	{
		InputAction inputAction = InputManager.FindRebindableAction(actionName);
		if (inputAction == null)
		{
			InputManager.Logger.Warning("Cannot rebind action " + actionName + " because it is not rebindable");
			return;
		}
		if (inputAction.bindings[0].isComposite)
		{
			inputAction.ApplyBindingOverride(1, new InputBinding
			{
				overridePath = modifierPath
			});
			inputAction.ApplyBindingOverride(2, new InputBinding
			{
				overridePath = path
			});
			return;
		}
		inputAction.ApplyBindingOverride(0, new InputBinding
		{
			overridePath = path
		});
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x00034718 File Offset: 0x00032918
	private static InputAction FindRebindableAction(string actionName)
	{
		return InputManager.rebindableInputActions.Find((InputAction action) => action.name == actionName);
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x00034748 File Offset: 0x00032948
	private static void SetActionInteractions(string actionName, string interactions)
	{
		InputAction inputAction = InputManager.FindRebindableAction(actionName);
		if (inputAction == null)
		{
			InputManager.Logger.Warning("Cannot set interactions for action " + actionName + " because it is not rebindable");
			return;
		}
		InputBinding inputBinding = inputAction.bindings[0];
		inputAction.ApplyBindingOverride(0, new InputBinding
		{
			overridePath = inputBinding.overridePath,
			overrideProcessors = inputBinding.overrideProcessors,
			overrideInteractions = interactions
		});
	}

	// Token: 0x040007CF RID: 1999
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x040007D0 RID: 2000
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("InputManager");

	// Token: 0x040007D1 RID: 2001
	[NoAutoStaticsCleanup]
	public static InputAction MoveForwardAction;

	// Token: 0x040007D2 RID: 2002
	[NoAutoStaticsCleanup]
	public static InputAction MoveBackwardAction;

	// Token: 0x040007D3 RID: 2003
	[NoAutoStaticsCleanup]
	public static InputAction TurnLeftAction;

	// Token: 0x040007D4 RID: 2004
	[NoAutoStaticsCleanup]
	public static InputAction TurnRightAction;

	// Token: 0x040007D5 RID: 2005
	[NoAutoStaticsCleanup]
	public static InputAction StickAction;

	// Token: 0x040007D6 RID: 2006
	[NoAutoStaticsCleanup]
	public static InputAction BladeAngleUpAction;

	// Token: 0x040007D7 RID: 2007
	[NoAutoStaticsCleanup]
	public static InputAction BladeAngleDownAction;

	// Token: 0x040007D8 RID: 2008
	[NoAutoStaticsCleanup]
	public static InputAction SlideAction;

	// Token: 0x040007D9 RID: 2009
	[NoAutoStaticsCleanup]
	public static InputAction SprintAction;

	// Token: 0x040007DA RID: 2010
	[NoAutoStaticsCleanup]
	public static InputAction TrackAction;

	// Token: 0x040007DB RID: 2011
	[NoAutoStaticsCleanup]
	public static InputAction LookAction;

	// Token: 0x040007DC RID: 2012
	[NoAutoStaticsCleanup]
	public static InputAction JumpAction;

	// Token: 0x040007DD RID: 2013
	[NoAutoStaticsCleanup]
	public static InputAction StopAction;

	// Token: 0x040007DE RID: 2014
	[NoAutoStaticsCleanup]
	public static InputAction TwistLeftAction;

	// Token: 0x040007DF RID: 2015
	[NoAutoStaticsCleanup]
	public static InputAction TwistRightAction;

	// Token: 0x040007E0 RID: 2016
	[NoAutoStaticsCleanup]
	public static InputAction DashLeftAction;

	// Token: 0x040007E1 RID: 2017
	[NoAutoStaticsCleanup]
	public static InputAction DashRightAction;

	// Token: 0x040007E2 RID: 2018
	[NoAutoStaticsCleanup]
	public static InputAction ExtendLeftAction;

	// Token: 0x040007E3 RID: 2019
	[NoAutoStaticsCleanup]
	public static InputAction ExtendRightAction;

	// Token: 0x040007E4 RID: 2020
	[NoAutoStaticsCleanup]
	public static InputAction LateralLeftAction;

	// Token: 0x040007E5 RID: 2021
	[NoAutoStaticsCleanup]
	public static InputAction LateralRightAction;

	// Token: 0x040007E6 RID: 2022
	[NoAutoStaticsCleanup]
	public static InputAction TalkAction;

	// Token: 0x040007E7 RID: 2023
	[NoAutoStaticsCleanup]
	public static InputAction AllChatAction;

	// Token: 0x040007E8 RID: 2024
	[NoAutoStaticsCleanup]
	public static InputAction TeamChatAction;

	// Token: 0x040007E9 RID: 2025
	[NoAutoStaticsCleanup]
	public static InputAction PauseAction;

	// Token: 0x040007EA RID: 2026
	[NoAutoStaticsCleanup]
	public static InputAction PositionSelectAction;

	// Token: 0x040007EB RID: 2027
	[NoAutoStaticsCleanup]
	public static InputAction RespawnPuckAction;

	// Token: 0x040007EC RID: 2028
	[NoAutoStaticsCleanup]
	public static InputAction UseAction;

	// Token: 0x040007ED RID: 2029
	[NoAutoStaticsCleanup]
	public static InputAction ScoreboardAction;

	// Token: 0x040007EE RID: 2030
	[NoAutoStaticsCleanup]
	public static InputAction VoteYesAction;

	// Token: 0x040007EF RID: 2031
	[NoAutoStaticsCleanup]
	public static InputAction VoteNoAction;

	// Token: 0x040007F0 RID: 2032
	[NoAutoStaticsCleanup]
	public static InputAction QuickChat1Action;

	// Token: 0x040007F1 RID: 2033
	[NoAutoStaticsCleanup]
	public static InputAction QuickChat2Action;

	// Token: 0x040007F2 RID: 2034
	[NoAutoStaticsCleanup]
	public static InputAction QuickChat3Action;

	// Token: 0x040007F3 RID: 2035
	[NoAutoStaticsCleanup]
	public static InputAction QuickChat4Action;

	// Token: 0x040007F4 RID: 2036
	[NoAutoStaticsCleanup]
	public static InputAction QuickChat5Action;

	// Token: 0x040007F5 RID: 2037
	[NoAutoStaticsCleanup]
	public static InputAction Debug1Action;

	// Token: 0x040007F6 RID: 2038
	[NoAutoStaticsCleanup]
	public static InputAction Debug2Action;

	// Token: 0x040007F7 RID: 2039
	[NoAutoStaticsCleanup]
	public static InputAction Debug3Action;

	// Token: 0x040007F8 RID: 2040
	[NoAutoStaticsCleanup]
	public static InputAction Debug4Action;

	// Token: 0x040007F9 RID: 2041
	[NoAutoStaticsCleanup]
	public static InputAction ArrowUpAction;

	// Token: 0x040007FA RID: 2042
	[NoAutoStaticsCleanup]
	public static InputAction ArrowDownAction;

	// Token: 0x040007FB RID: 2043
	[NoAutoStaticsCleanup]
	public static InputAction ArrowLeftAction;

	// Token: 0x040007FC RID: 2044
	[NoAutoStaticsCleanup]
	public static InputAction ArrowRightAction;

	// Token: 0x040007FD RID: 2045
	[NoAutoStaticsCleanup]
	public static InputAction PointAction;

	// Token: 0x040007FE RID: 2046
	[NoAutoStaticsCleanup]
	public static InputAction ClickAction;

	// Token: 0x040007FF RID: 2047
	[NoAutoStaticsCleanup]
	public static InputAction RightClickAction;

	// Token: 0x04000800 RID: 2048
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<string, KeyBind> keyBinds = new Dictionary<string, KeyBind>();

	// Token: 0x04000801 RID: 2049
	[NoAutoStaticsCleanup]
	private static List<InputAction> inputActions = new List<InputAction>();

	// Token: 0x04000802 RID: 2050
	[NoAutoStaticsCleanup]
	private static List<InputAction> rebindableInputActions = new List<InputAction>();

	// Token: 0x04000803 RID: 2051
	[NoAutoStaticsCleanup]
	private static readonly KeyBindRebinder keyBindRebinder = new KeyBindRebinder();
}
