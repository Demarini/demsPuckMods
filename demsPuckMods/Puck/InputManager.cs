using System;
using System.Collections.Generic;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.InputSystem;

public static class InputManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("InputManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction MoveForwardAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction MoveBackwardAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction TurnLeftAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction TurnRightAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction StickAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction BladeAngleUpAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction BladeAngleDownAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction SlideAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction SprintAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction TrackAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction LookAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction JumpAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction StopAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction TwistLeftAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction TwistRightAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction DashLeftAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction DashRightAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction ExtendLeftAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction ExtendRightAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction LateralLeftAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction LateralRightAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction TalkAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction AllChatAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction TeamChatAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction PauseAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction PositionSelectAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction RespawnPuckAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction UseAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction ScoreboardAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction VoteYesAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction VoteNoAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction QuickChat1Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction QuickChat2Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction QuickChat3Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction QuickChat4Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction QuickChat5Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction Debug1Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction Debug2Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction Debug3Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction Debug4Action;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction ArrowUpAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction ArrowDownAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction ArrowLeftAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction ArrowRightAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction PointAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction ClickAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static InputAction RightClickAction;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<string, KeyBind> keyBinds = new Dictionary<string, KeyBind>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static List<InputAction> inputActions = new List<InputAction>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static List<InputAction> rebindableInputActions = new List<InputAction>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly KeyBindRebinder keyBindRebinder = new KeyBindRebinder();

	public static IReadOnlyDictionary<string, KeyBind> KeyBinds => keyBinds;

	public static void Initialize()
	{
		InputSystem.RegisterInteraction<DoublePressInteraction>();
		InputSystem.RegisterInteraction<ToggleInteraction>();
		DisableControllers();
		InputSystem.onDeviceChange += OnInputDeviceChange;
		InputActionAsset actions = InputSystem.actions;
		MoveForwardAction = actions.FindAction("Move Forward");
		MoveBackwardAction = actions.FindAction("Move Backward");
		TurnLeftAction = actions.FindAction("Turn Left");
		TurnRightAction = actions.FindAction("Turn Right");
		StickAction = actions.FindAction("Stick");
		BladeAngleUpAction = actions.FindAction("Blade Angle Up");
		BladeAngleDownAction = actions.FindAction("Blade Angle Down");
		SlideAction = actions.FindAction("Slide");
		SprintAction = actions.FindAction("Sprint");
		TrackAction = actions.FindAction("Track");
		LookAction = actions.FindAction("Look");
		JumpAction = actions.FindAction("Jump");
		StopAction = actions.FindAction("Stop");
		TwistLeftAction = actions.FindAction("Twist Left");
		TwistRightAction = actions.FindAction("Twist Right");
		DashLeftAction = actions.FindAction("Dash Left");
		DashRightAction = actions.FindAction("Dash Right");
		ExtendLeftAction = actions.FindAction("Extend Left");
		ExtendRightAction = actions.FindAction("Extend Right");
		LateralLeftAction = actions.FindAction("Lateral Left");
		LateralRightAction = actions.FindAction("Lateral Right");
		TalkAction = actions.FindAction("Talk");
		AllChatAction = actions.FindAction("All Chat");
		TeamChatAction = actions.FindAction("Team Chat");
		PauseAction = actions.FindAction("Pause");
		PositionSelectAction = actions.FindAction("Position Select");
		RespawnPuckAction = actions.FindAction("Respawn Puck");
		UseAction = actions.FindAction("Use");
		ScoreboardAction = actions.FindAction("Scoreboard");
		VoteYesAction = actions.FindAction("Vote Yes");
		VoteNoAction = actions.FindAction("Vote No");
		QuickChat1Action = actions.FindAction("Quick Chat 1");
		QuickChat2Action = actions.FindAction("Quick Chat 2");
		QuickChat3Action = actions.FindAction("Quick Chat 3");
		QuickChat4Action = actions.FindAction("Quick Chat 4");
		QuickChat5Action = actions.FindAction("Quick Chat 5");
		Debug1Action = actions.FindAction("Debug 1");
		Debug2Action = actions.FindAction("Debug 2");
		Debug3Action = actions.FindAction("Debug 3");
		Debug4Action = actions.FindAction("Debug 4");
		ArrowUpAction = actions.FindAction("Arrow Up");
		ArrowDownAction = actions.FindAction("Arrow Down");
		ArrowLeftAction = actions.FindAction("Arrow Left");
		ArrowRightAction = actions.FindAction("Arrow Right");
		PointAction = actions.FindAction("Point");
		ClickAction = actions.FindAction("Click");
		RightClickAction = actions.FindAction("RightClick");
		inputActions = new List<InputAction>
		{
			MoveForwardAction, MoveBackwardAction, TurnLeftAction, TurnRightAction, StickAction, BladeAngleUpAction, BladeAngleDownAction, SlideAction, SprintAction, TrackAction,
			LookAction, JumpAction, StopAction, TwistLeftAction, TwistRightAction, DashLeftAction, DashRightAction, ExtendLeftAction, ExtendRightAction, LateralLeftAction,
			LateralRightAction, TalkAction, AllChatAction, TeamChatAction, PauseAction, PositionSelectAction, RespawnPuckAction, UseAction, ScoreboardAction, VoteYesAction,
			VoteNoAction, QuickChat1Action, QuickChat2Action, QuickChat3Action, QuickChat4Action, QuickChat5Action, Debug1Action, Debug2Action, Debug3Action, Debug4Action,
			ArrowUpAction, ArrowDownAction, ArrowLeftAction, ArrowRightAction, PointAction, ClickAction, RightClickAction
		};
		rebindableInputActions = new List<InputAction>
		{
			MoveForwardAction, MoveBackwardAction, TurnLeftAction, TurnRightAction, BladeAngleUpAction, BladeAngleDownAction, SlideAction, SprintAction, TrackAction, LookAction,
			JumpAction, StopAction, TwistLeftAction, TwistRightAction, DashLeftAction, DashRightAction, ExtendLeftAction, ExtendRightAction, LateralLeftAction, LateralRightAction,
			TalkAction, AllChatAction, TeamChatAction, PositionSelectAction, RespawnPuckAction, UseAction, ScoreboardAction, VoteYesAction, VoteNoAction, Debug1Action
		};
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			LoadKeyBinds();
		}
		AddSettingsEventListeners();
	}

	public static void Dispose()
	{
		InputSystem.onDeviceChange -= OnInputDeviceChange;
		eventListener.Dispose();
		keyBindRebinder.Dispose();
		keyBindRebinder.Confirmed -= OnKeyBindRebindConfirmed;
		keyBindRebinder.Cancelled -= OnKeyBindRebindCancelled;
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			SaveKeyBinds();
		}
	}

	private static void AddSettingsEventListeners()
	{
		keyBindRebinder.Confirmed += OnKeyBindRebindConfirmed;
		keyBindRebinder.Cancelled += OnKeyBindRebindCancelled;
		eventListener.Subscribe<KeyBindRebindRequested>(OnKeyBindRebindRequested);
		eventListener.Subscribe<KeyBindInteractionChangeRequested>(OnKeyBindInteractionChangeRequested);
		eventListener.Subscribe<SettingsResetRequested>(OnSettingsResetRequested);
	}

	private static void OnKeyBindRebindRequested(KeyBindRebindRequested message)
	{
		RebindButtonInteractively(message.ActionName);
	}

	private static void OnKeyBindInteractionChangeRequested(KeyBindInteractionChangeRequested message)
	{
		SetActionInteractions(message.ActionName, InputUtils.GetInteractionFromKeyBindInteraction(message.Interaction));
		SaveKeyBinds();
	}

	private static void OnSettingsResetRequested(SettingsResetRequested message)
	{
		ResetToDefault();
	}

	private static void OnInputDeviceChange(InputDevice device, InputDeviceChange change)
	{
		if (change == InputDeviceChange.Added || change == InputDeviceChange.Reconnected || change == InputDeviceChange.Enabled)
		{
			TryDisableController(device);
		}
	}

	private static void DisableControllers()
	{
		foreach (InputDevice device in InputSystem.devices)
		{
			TryDisableController(device);
		}
	}

	private static bool IsController(InputDevice device)
	{
		if (!(device is Gamepad))
		{
			return device is Joystick;
		}
		return true;
	}

	private static void TryDisableController(InputDevice device)
	{
		if (IsController(device) && device.enabled)
		{
			InputSystem.DisableDevice(device);
		}
	}

	private static void LoadKeyBinds()
	{
		try
		{
			string text = SaveManager.GetString("keyBinds", null);
			if (string.IsNullOrEmpty(text))
			{
				throw new Exception("No saved key binds found");
			}
			Dictionary<string, KeyBind> dictionary = JsonSerializer.Deserialize<Dictionary<string, KeyBind>>(text);
			List<string> list = new List<string>();
			foreach (InputAction rebindableInputAction in rebindableInputActions)
			{
				if (!dictionary.ContainsKey(rebindableInputAction.name))
				{
					list.Add(rebindableInputAction.name);
				}
			}
			keyBinds.Clear();
			foreach (KeyValuePair<string, KeyBind> item in dictionary)
			{
				string key = item.Key;
				KeyBind value = item.Value;
				InputAction inputAction = FindRebindableAction(key);
				value.InputAction = inputAction;
				if (value.InputAction == null)
				{
					Logger.Warning("Cannot load key bind for " + key + " because it is not rebindable");
					continue;
				}
				keyBinds.Add(key, value);
				ApplyKeyBind(value);
			}
			if (list.Count > 0)
			{
				Logger.Info("Adding default key binds for " + string.Join(", ", list));
				SaveKeyBinds();
			}
			Logger.Info($"Loaded {keyBinds.Count} key binds: {text}");
			EventManager.Trigger(new KeyBindsLoaded(keyBinds));
		}
		catch (Exception ex)
		{
			Logger.Warning("Failed to load key binds: " + ex.Message);
			SaveKeyBinds();
			LoadKeyBinds();
		}
	}

	private static void ApplyKeyBind(KeyBind keyBind)
	{
		string name = keyBind.InputAction.name;
		RebindAction(name, keyBind.ModifierPath, keyBind.Path);
		SetActionInteractions(name, keyBind.Interactions);
	}

	public static string GetKeyBindDisplayString(InputAction action)
	{
		KeyBind value;
		return GetKeyBindDisplayString(keyBinds.TryGetValue(action.name, out value) ? value : new KeyBind(action));
	}

	public static string GetKeyBindDisplayString(KeyBind keyBind)
	{
		if (keyBind.IsComposite)
		{
			string text = null;
			if (!string.IsNullOrEmpty(keyBind.ModifierPath))
			{
				text = text + GetBindingDisplayString(keyBind.InputAction, 1) + "+";
			}
			return text + GetBindingDisplayString(keyBind.InputAction, 2);
		}
		return GetBindingDisplayString(keyBind.InputAction, 0);
	}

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

	private static void SaveKeyBinds()
	{
		try
		{
			foreach (InputAction rebindableInputAction in rebindableInputActions)
			{
				if (!keyBinds.ContainsKey(rebindableInputAction.name))
				{
					KeyBind value = new KeyBind(rebindableInputAction);
					keyBinds.Add(rebindableInputAction.name, value);
				}
				else
				{
					keyBinds[rebindableInputAction.name].Update(rebindableInputAction);
				}
			}
			string text = JsonSerializer.Serialize(keyBinds, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			SaveManager.SetString("keyBinds", text);
			Logger.Info($"Saved {keyBinds.Count} key binds: {text}");
			EventManager.Trigger(new KeyBindsSaved(keyBinds));
		}
		catch (Exception ex)
		{
			Logger.Error("Failed to save key binds: " + ex.Message);
		}
	}

	public static void ResetToDefault()
	{
		Logger.Info("Resetting key binds to default");
		foreach (InputAction rebindableInputAction in rebindableInputActions)
		{
			rebindableInputAction.RemoveAllBindingOverrides();
		}
		SaveKeyBinds();
	}

	private static void RebindButtonInteractively(string actionName)
	{
		InputAction inputAction = FindRebindableAction(actionName);
		if (inputAction == null)
		{
			Logger.Warning("Cannot rebind action " + actionName + " because it is not rebindable");
			return;
		}
		bool isComposite = inputAction.bindings[0].isComposite;
		keyBindRebinder.Start(actionName, isComposite);
		inputAction.Disable();
		Logger.Info("Rebinding " + actionName);
		EventManager.Trigger(new KeyBindRebindStart(actionName, isComposite));
	}

	private static void OnKeyBindRebindConfirmed(KeyBindRebindState rebind)
	{
		InputAction inputAction = FindRebindableAction(rebind.ActionName);
		string effectiveInteractions = inputAction.bindings[0].effectiveInteractions;
		inputAction.Enable();
		RebindAction(rebind.ActionName, rebind.ModifierPath, rebind.Path);
		SetActionInteractions(rebind.ActionName, effectiveInteractions);
		string text = (string.IsNullOrEmpty(rebind.ModifierPath) ? string.Empty : (rebind.ModifierPath + " + "));
		Logger.Info("Rebound " + rebind.ActionName + " to " + text + rebind.Path);
		EventManager.Trigger(new KeyBindRebindComplete(rebind.ActionName));
		SaveKeyBinds();
	}

	private static void OnKeyBindRebindCancelled(KeyBindRebindState rebind)
	{
		FindRebindableAction(rebind.ActionName)?.Enable();
		Logger.Info("Rebinding " + rebind.ActionName + " was cancelled");
		EventManager.Trigger(new KeyBindRebindCancel(rebind.ActionName));
	}

	private static void RebindAction(string actionName, string modifierPath = null, string path = null)
	{
		InputAction inputAction = FindRebindableAction(actionName);
		if (inputAction == null)
		{
			Logger.Warning("Cannot rebind action " + actionName + " because it is not rebindable");
		}
		else if (inputAction.bindings[0].isComposite)
		{
			inputAction.ApplyBindingOverride(1, new InputBinding
			{
				overridePath = modifierPath
			});
			inputAction.ApplyBindingOverride(2, new InputBinding
			{
				overridePath = path
			});
		}
		else
		{
			inputAction.ApplyBindingOverride(0, new InputBinding
			{
				overridePath = path
			});
		}
	}

	private static InputAction FindRebindableAction(string actionName)
	{
		return rebindableInputActions.Find((InputAction action) => action.name == actionName);
	}

	private static void SetActionInteractions(string actionName, string interactions)
	{
		InputAction inputAction = FindRebindableAction(actionName);
		if (inputAction == null)
		{
			Logger.Warning("Cannot set interactions for action " + actionName + " because it is not rebindable");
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
}
