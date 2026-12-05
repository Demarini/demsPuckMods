using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

// Token: 0x0200029C RID: 668
public static class InputGlyphUtils
{
	// Token: 0x06001588 RID: 5512 RVA: 0x0003309C File Offset: 0x0003129C
	public static IReadOnlyList<InputGlyph> GetGlyphs(string actionNameOrControlPath)
	{
		if (actionNameOrControlPath.StartsWith('<'))
		{
			return new InputGlyph[]
			{
				InputGlyphUtils.GetGlyph(actionNameOrControlPath)
			};
		}
		KeyBind keyBind = InputUtils.GetKeyBind(actionNameOrControlPath);
		if (keyBind == null)
		{
			return new InputGlyph[]
			{
				InputGlyph.Key(actionNameOrControlPath.ToUpperInvariant(), 1f, InputGlyphSide.None)
			};
		}
		List<InputGlyph> list = new List<InputGlyph>();
		InputGlyphUtils.AddGlyph(list, keyBind.ModifierPath);
		InputGlyphUtils.AddGlyph(list, keyBind.Path);
		return list;
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x00033110 File Offset: 0x00031310
	public static InputGlyph GetGlyph(string controlPath)
	{
		int num = controlPath.IndexOf('/');
		string text = (num > 0) ? controlPath.Substring(0, num) : controlPath;
		string text2 = (num > 0) ? controlPath.Substring(num + 1) : controlPath;
		if (text.Equals("<Mouse>", StringComparison.OrdinalIgnoreCase))
		{
			InputGlyph result;
			if (!InputGlyphUtils.MouseGlyphs.TryGetValue(text2, out result))
			{
				return InputGlyph.Mouse(InputMouseControl.None);
			}
			return result;
		}
		else
		{
			if (!text.Equals("<Keyboard>", StringComparison.OrdinalIgnoreCase))
			{
				return InputGlyph.Key(text2.ToUpperInvariant(), 1f, InputGlyphSide.None);
			}
			InputGlyph result2;
			if (!InputGlyphUtils.KeyboardGlyphs.TryGetValue(text2, out result2))
			{
				return InputGlyph.Key(InputGlyphUtils.GetKeyEngraving(text2), 1f, InputGlyphSide.None);
			}
			return result2;
		}
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x000331B0 File Offset: 0x000313B0
	private static void AddGlyph(List<InputGlyph> glyphs, string controlPath)
	{
		if (!string.IsNullOrEmpty(controlPath))
		{
			glyphs.Add(InputGlyphUtils.GetGlyph(controlPath));
		}
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x000331C8 File Offset: 0x000313C8
	private static string GetKeyEngraving(string control)
	{
		Keyboard current = Keyboard.current;
		KeyControl keyControl = (current != null) ? current.TryGetChildControl<KeyControl>(control) : null;
		string text = (keyControl != null) ? keyControl.displayName : null;
		return (string.IsNullOrWhiteSpace(text) ? control : text).ToUpperInvariant();
	}

	// Token: 0x040007C3 RID: 1987
	private const float ModifierWidthRatio = 1.25f;

	// Token: 0x040007C4 RID: 1988
	private const float TabWidthRatio = 1.5f;

	// Token: 0x040007C5 RID: 1989
	private const float CapsLockWidthRatio = 1.75f;

	// Token: 0x040007C6 RID: 1990
	private const float ShiftWidthRatio = 2f;

	// Token: 0x040007C7 RID: 1991
	private const float BackspaceWidthRatio = 2f;

	// Token: 0x040007C8 RID: 1992
	private const float EnterWidthRatio = 2.25f;

	// Token: 0x040007C9 RID: 1993
	private const float SpacebarWidthRatio = 3f;

	// Token: 0x040007CA RID: 1994
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<string, InputGlyph> KeyboardGlyphs = new Dictionary<string, InputGlyph>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"escape",
			InputGlyph.Key("ESC", 1f, InputGlyphSide.None)
		},
		{
			"tab",
			InputGlyph.Key("TAB", 1.5f, InputGlyphSide.None)
		},
		{
			"capsLock",
			InputGlyph.Key("CAPS LOCK", 1.75f, InputGlyphSide.None)
		},
		{
			"shift",
			InputGlyph.Key("SHIFT", 2f, InputGlyphSide.None)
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
			InputGlyph.Key("CTRL", 1.25f, InputGlyphSide.None)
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
			InputGlyph.Key("ALT", 1.25f, InputGlyphSide.None)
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
			InputGlyph.Key("MENU", 1.25f, InputGlyphSide.None)
		},
		{
			"space",
			InputGlyph.Key("", 3f, InputGlyphSide.None)
		},
		{
			"enter",
			InputGlyph.Key("ENTER", 2.25f, InputGlyphSide.None)
		},
		{
			"backspace",
			InputGlyph.Key("BACKSPACE", 2f, InputGlyphSide.None)
		},
		{
			"insert",
			InputGlyph.Key("INS", 1f, InputGlyphSide.None)
		},
		{
			"delete",
			InputGlyph.Key("DEL", 1f, InputGlyphSide.None)
		},
		{
			"home",
			InputGlyph.Key("HOME", 1f, InputGlyphSide.None)
		},
		{
			"end",
			InputGlyph.Key("END", 1f, InputGlyphSide.None)
		},
		{
			"pageUp",
			InputGlyph.Key("PG UP", 1f, InputGlyphSide.None)
		},
		{
			"pageDown",
			InputGlyph.Key("PG DN", 1f, InputGlyphSide.None)
		},
		{
			"printScreen",
			InputGlyph.Key("PRT SC", 1f, InputGlyphSide.None)
		},
		{
			"scrollLock",
			InputGlyph.Key("SCR LK", 1f, InputGlyphSide.None)
		},
		{
			"pause",
			InputGlyph.Key("PAUSE", 1f, InputGlyphSide.None)
		},
		{
			"numLock",
			InputGlyph.Key("NUM LK", 1f, InputGlyphSide.None)
		},
		{
			"upArrow",
			InputGlyph.Key("↑", 1f, InputGlyphSide.None)
		},
		{
			"downArrow",
			InputGlyph.Key("↓", 1f, InputGlyphSide.None)
		},
		{
			"leftArrow",
			InputGlyph.Key("←", 1f, InputGlyphSide.None)
		},
		{
			"rightArrow",
			InputGlyph.Key("→", 1f, InputGlyphSide.None)
		},
		{
			"numpadEnter",
			InputGlyph.Key("ENTER", 1f, InputGlyphSide.None)
		}
	};

	// Token: 0x040007CB RID: 1995
	[NoAutoStaticsCleanup]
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
}
