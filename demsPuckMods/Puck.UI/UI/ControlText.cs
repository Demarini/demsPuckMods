using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class ControlText : VisualElement
{
	private readonly record struct ControlTextPart(bool IsControl, string Word, bool IsEmphasized, InputGlyph Glyph, bool OpensLine)
	{
		public static ControlTextPart FromWord(string word, bool isEmphasized)
		{
			return new ControlTextPart(IsControl: false, word, isEmphasized, default(InputGlyph), OpensLine: false);
		}

		public static ControlTextPart FromControl(InputGlyph glyph, bool opensLine)
		{
			return new ControlTextPart(IsControl: true, null, IsEmphasized: false, glyph, opensLine);
		}
	}

	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Text;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Text_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[1]
			{
				new UxmlAttributeNames("Text", "text", null)
			});
		}

		public override object CreateInstance()
		{
			return new ControlText();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			ControlText controlText = (ControlText)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Text_UxmlAttributeFlags))
			{
				controlText.Text = Text;
			}
		}
	}

	private const string WordSpace = " ";

	private const string ModifierJoin = "+";

	private const string EmphasisMarker = "**";

	private const string EmphasisClass = "emphasis";

	private const char VerbSeparator = ',';

	private const string ScrollUpVerb = "scroll up";

	private const string ScrollDownVerb = "scroll down";

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Regex ControlTokenRegex = new Regex("(\\{[^{}]+\\})", RegexOptions.Compiled);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Regex VerbTokenRegex = new Regex("\\{([^{}:]+):([^{}]+)\\}", RegexOptions.Compiled);

	private readonly List<ControlTextPart> parts = new List<ControlTextPart>();

	private readonly List<ControlTextPart> builtParts = new List<ControlTextPart>();

	private string text;

	[UxmlAttribute]
	public string Text
	{
		get
		{
			return text;
		}
		set
		{
			if (!(text == value))
			{
				text = value;
				Rebuild();
			}
		}
	}

	public ControlText()
	{
		AddToClassList("controlText");
		base.pickingMode = PickingMode.Ignore;
	}

	public static string FormatControls(IEnumerable<string> controlPaths)
	{
		return string.Join(" + ", controlPaths.Select((string path) => "{" + path + "}"));
	}

	public void Rebuild()
	{
		parts.Clear();
		AddParts(text ?? string.Empty, parts);
		if (parts.SequenceEqual(builtParts))
		{
			return;
		}
		builtParts.Clear();
		builtParts.AddRange(parts);
		Clear();
		foreach (ControlTextPart builtPart in builtParts)
		{
			Add(CreateElement(builtPart));
		}
	}

	private static void AddParts(string source, List<ControlTextPart> target)
	{
		bool flag = false;
		string[] array = ControlTokenRegex.Split(VerbTokenRegex.Replace(source, ChooseVerb));
		foreach (string text in array)
		{
			if (IsToken(text))
			{
				AddGlyphs(text.Substring(1, text.Length - 2), target);
				continue;
			}
			string[] array2 = text.Split("**");
			for (int j = 0; j < array2.Length; j++)
			{
				if (j > 0)
				{
					flag = !flag;
				}
				AddWords(array2[j], flag, target);
			}
		}
	}

	private static string ChooseVerb(Match match)
	{
		string[] array = match.Groups[1].Value.Split(',');
		string value = match.Groups[2].Value;
		KeyBind keyBind = InputUtils.GetKeyBind(value);
		int verbIndex = GetVerbIndex(InputUtils.GetKeyBindInteraction(keyBind));
		string text = array[(verbIndex < array.Length) ? verbIndex : 0].Trim();
		int scrollDirection = InputUtils.GetScrollDirection(keyBind);
		if (scrollDirection != 0)
		{
			text = MatchCase((scrollDirection > 0) ? "scroll up" : "scroll down", text);
		}
		return text + " {" + value + "}";
	}

	private static int GetVerbIndex(KeyBindInteraction interaction)
	{
		switch (interaction)
		{
		case KeyBindInteraction.Release:
		case KeyBindInteraction.Toggle:
			return 1;
		case KeyBindInteraction.DoublePress:
			return 2;
		case KeyBindInteraction.Hold:
			return 3;
		default:
			return 0;
		}
	}

	private static string MatchCase(string verb, string writtenVerb)
	{
		if (writtenVerb.Length <= 0 || !char.IsUpper(writtenVerb[0]))
		{
			return verb;
		}
		return StringUtils.Capitalize(verb);
	}

	private static void AddWords(string piece, bool isEmphasized, List<ControlTextPart> target)
	{
		string[] array = piece.Split(' ');
		for (int i = 0; i < array.Length; i++)
		{
			if (i > 0)
			{
				target.Add(ControlTextPart.FromWord(" ", isEmphasized));
			}
			if (array[i].Length > 0)
			{
				target.Add(ControlTextPart.FromWord(array[i], isEmphasized));
			}
		}
	}

	private static bool IsToken(string piece)
	{
		if (piece.Length > 2 && piece[0] == '{')
		{
			return piece[piece.Length - 1] == '}';
		}
		return false;
	}

	private static void AddGlyphs(string actionName, List<ControlTextPart> target)
	{
		IReadOnlyList<InputGlyph> glyphs = InputGlyphUtils.GetGlyphs(actionName);
		for (int i = 0; i < glyphs.Count; i++)
		{
			if (i > 0)
			{
				target.Add(ControlTextPart.FromWord(" ", isEmphasized: false));
				target.Add(ControlTextPart.FromWord("+", isEmphasized: false));
				target.Add(ControlTextPart.FromWord(" ", isEmphasized: false));
			}
			target.Add(ControlTextPart.FromControl(glyphs[i], target.Count == 0));
		}
	}

	private static VisualElement CreateElement(ControlTextPart part)
	{
		if (part.IsControl)
		{
			return new ControlGlyph
			{
				OpensLine = part.OpensLine,
				Glyph = part.Glyph
			};
		}
		Label label = new Label(part.Word);
		label.pickingMode = PickingMode.Ignore;
		label.EnableInClassList("emphasis", part.IsEmphasized);
		return label;
	}
}
