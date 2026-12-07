using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public static class InputGlyphUtils
{
	private const float ModifierWidthRatio = 1.25f;

	private const float TabWidthRatio = 1.5f;

	private const float CapsLockWidthRatio = 1.75f;

	private const float ShiftWidthRatio = 2f;

	private const float BackspaceWidthRatio = 2f;

	private const float EnterWidthRatio = 2.25f;

	private const float SpacebarWidthRatio = 3f;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<string, InputGlyph> KeyboardGlyphs = new Dictionary<string, InputGlyph>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"escape",
			InputGlyph.Key("ESC")
		},
		{
			"tab",
			InputGlyph.Key("TAB", 1.5f)
		},
		{
			"capsLock",
			InputGlyph.Key("CAPS LOCK", 1.75f)
		},
		{
			"shift",
			InputGlyph.Key("SHIFT", 2f)
		},
		{
			"leftShift",
			InputGlyph.Key("SHIFT", 2f, InputGlyphSide.Left)
		},
		{
			"rightShift",
			InputGlyph.Key("SHIFT", 2f, InputGlyphSide.Right)
		},
		{
			"ctrl",
			InputGlyph.Key("CTRL", 1.25f)
		},
		{
			"leftCtrl",
			InputGlyph.Key("CTRL", 1.25f, InputGlyphSide.Left)
		},
		{
			"rightCtrl",
			InputGlyph.Key("CTRL", 1.25f, InputGlyphSide.Right)
		},
		{
			"alt",
			InputGlyph.Key("ALT", 1.25f)
		},
		{
			"leftAlt",
			InputGlyph.Key("ALT", 1.25f, InputGlyphSide.Left)
		},
		{
			"rightAlt",
			InputGlyph.Key("ALT", 1.25f, InputGlyphSide.Right)
		},
		{
			"leftMeta",
			InputGlyph.Key("WIN", 1.25f, InputGlyphSide.Left)
		},
		{
			"rightMeta",
			InputGlyph.Key("WIN", 1.25f, InputGlyphSide.Right)
		},
		{
			"contextMenu",
			InputGlyph.Key("MENU", 1.25f)
		},
		{
			"space",
			InputGlyph.Key("", 3f)
		},
		{
			"enter",
			InputGlyph.Key("ENTER", 2.25f)
		},
		{
			"backspace",
			InputGlyph.Key("BACKSPACE", 2f)
		},
		{
			"insert",
			InputGlyph.Key("INS")
		},
		{
			"delete",
			InputGlyph.Key("DEL")
		},
		{
			"home",
			InputGlyph.Key("HOME")
		},
		{
			"end",
			InputGlyph.Key("END")
		},
		{
			"pageUp",
			InputGlyph.Key("PG UP")
		},
		{
			"pageDown",
			InputGlyph.Key("PG DN")
		},
		{
			"printScreen",
			InputGlyph.Key("PRT SC")
		},
		{
			"scrollLock",
			InputGlyph.Key("SCR LK")
		},
		{
			"pause",
			InputGlyph.Key("PAUSE")
		},
		{
			"numLock",
			InputGlyph.Key("NUM LK")
		},
		{
			"upArrow",
			InputGlyph.Key("↑")
		},
		{
			"downArrow",
			InputGlyph.Key("↓")
		},
		{
			"leftArrow",
			InputGlyph.Key("←")
		},
		{
			"rightArrow",
			InputGlyph.Key("→")
		},
		{
			"numpadEnter",
			InputGlyph.Key("ENTER")
		}
	};

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<string, InputGlyph> MouseGlyphs = new Dictionary<string, InputGlyph>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"leftButton",
			InputGlyph.Mouse(InputMouseControl.Left)
		},
		{
			"rightButton",
			InputGlyph.Mouse(InputMouseControl.Right)
		},
		{
			"middleButton",
			InputGlyph.Mouse(InputMouseControl.Middle)
		},
		{
			"backButton",
			InputGlyph.Mouse(InputMouseControl.Back)
		},
		{
			"forwardButton",
			InputGlyph.Mouse(InputMouseControl.Forward)
		},
		{
			"scroll",
			InputGlyph.Mouse(InputMouseControl.Middle)
		},
		{
			"scroll/up",
			InputGlyph.Mouse(InputMouseControl.ScrollUp)
		},
		{
			"scroll/down",
			InputGlyph.Mouse(InputMouseControl.ScrollDown)
		},
		{
			"delta",
			InputGlyph.Mouse(InputMouseControl.Move)
		},
		{
			"delta/x",
			InputGlyph.Mouse(InputMouseControl.Move)
		},
		{
			"delta/y",
			InputGlyph.Mouse(InputMouseControl.Move)
		},
		{
			"delta/up",
			InputGlyph.Mouse(InputMouseControl.Move)
		},
		{
			"delta/down",
			InputGlyph.Mouse(InputMouseControl.Move)
		},
		{
			"delta/left",
			InputGlyph.Mouse(InputMouseControl.Move)
		},
		{
			"delta/right",
			InputGlyph.Mouse(InputMouseControl.Move)
		}
	};

	public static IReadOnlyList<InputGlyph> GetGlyphs(string actionNameOrControlPath)
	{
		if (!actionNameOrControlPath.StartsWith('<'))
		{
			KeyBind keyBind = InputUtils.GetKeyBind(actionNameOrControlPath);
			if (keyBind != null)
			{
				List<InputGlyph> list = new List<InputGlyph>();
				AddGlyph(list, keyBind.ModifierPath);
				AddGlyph(list, keyBind.Path);
				return list;
			}
			return new InputGlyph[1] { InputGlyph.Key(actionNameOrControlPath.ToUpperInvariant()) };
		}
		return new InputGlyph[1] { GetGlyph(actionNameOrControlPath) };
	}

	public static InputGlyph GetGlyph(string controlPath)
	{
		int num = controlPath.IndexOf('/');
		string text = ((num > 0) ? controlPath.Substring(0, num) : controlPath);
		string text2 = ((num > 0) ? controlPath.Substring(num + 1) : controlPath);
		if (text.Equals("<Mouse>", StringComparison.OrdinalIgnoreCase))
		{
			if (!MouseGlyphs.TryGetValue(text2, out var value))
			{
				return InputGlyph.Mouse(InputMouseControl.None);
			}
			return value;
		}
		if (text.Equals("<Keyboard>", StringComparison.OrdinalIgnoreCase))
		{
			if (!KeyboardGlyphs.TryGetValue(text2, out var value2))
			{
				return InputGlyph.Key(GetKeyEngraving(text2));
			}
			return value2;
		}
		return InputGlyph.Key(text2.ToUpperInvariant());
	}

	private static void AddGlyph(List<InputGlyph> glyphs, string controlPath)
	{
		if (!string.IsNullOrEmpty(controlPath))
		{
			glyphs.Add(GetGlyph(controlPath));
		}
	}

	private static string GetKeyEngraving(string control)
	{
		string text = (Keyboard.current?.TryGetChildControl<KeyControl>(control))?.displayName;
		return (string.IsNullOrWhiteSpace(text) ? control : text).ToUpperInvariant();
	}
}
