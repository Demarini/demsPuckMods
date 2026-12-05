using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class ControlGlyph : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		public override object CreateInstance()
		{
			return new ControlGlyph();
		}
	}

	private readonly Label side = new Label
	{
		name = "Side",
		pickingMode = PickingMode.Ignore
	};

	private readonly VisualElement keyCap = new VisualElement
	{
		name = "KeyCap",
		pickingMode = PickingMode.Ignore
	};

	private readonly Label engraving = new Label
	{
		name = "Engraving",
		pickingMode = PickingMode.Ignore
	};

	private readonly VisualElement mouse = new VisualElement
	{
		name = "Mouse",
		pickingMode = PickingMode.Ignore
	};

	private const string LeftSideWord = "left";

	private const string RightSideWord = "right";

	private InputGlyph glyph;

	private bool opensLine;

	private string mouseControlClass;

	private float keyCapMinWidth;

	public InputGlyph Glyph
	{
		get
		{
			return glyph;
		}
		set
		{
			glyph = value;
			Apply();
		}
	}

	public bool OpensLine
	{
		get
		{
			return opensLine;
		}
		set
		{
			opensLine = value;
			Apply();
		}
	}

	public ControlGlyph()
	{
		AddToClassList("controlGlyph");
		base.pickingMode = PickingMode.Ignore;
		keyCap.Add(engraving);
		Add(side);
		Add(keyCap);
		Add(mouse);
		keyCap.RegisterCallback<GeometryChangedEvent>(OnKeyCapGeometryChanged);
		Apply();
	}

	private void Apply()
	{
		bool flag = glyph.Kind == InputGlyphKind.Key;
		side.text = GetSideWord();
		engraving.text = glyph.Engraving;
		UIUtils.SetShown(side, glyph.Side != InputGlyphSide.None);
		UIUtils.SetShown(keyCap, flag);
		UIUtils.SetShown(mouse, !flag);
		if (mouseControlClass != null)
		{
			mouse.RemoveFromClassList(mouseControlClass);
		}
		mouseControlClass = GetMouseControlClass(glyph.MouseControl);
		if (mouseControlClass != null)
		{
			mouse.AddToClassList(mouseControlClass);
		}
		UpdateKeyCapWidth();
	}

	private static string GetMouseControlClass(InputMouseControl mouseControl)
	{
		return mouseControl switch
		{
			InputMouseControl.Left => "mouseLeft", 
			InputMouseControl.Right => "mouseRight", 
			InputMouseControl.Middle => "mouseMiddle", 
			InputMouseControl.Back => "mouseBack", 
			InputMouseControl.Forward => "mouseForward", 
			InputMouseControl.ScrollUp => "mouseScrollUp", 
			InputMouseControl.ScrollDown => "mouseScrollDown", 
			_ => null, 
		};
	}

	private string GetSideWord()
	{
		if (glyph.Side == InputGlyphSide.None)
		{
			return null;
		}
		string text = ((glyph.Side == InputGlyphSide.Left) ? "left" : "right");
		if (!opensLine)
		{
			return text;
		}
		return StringUtils.Capitalize(text);
	}

	private void OnKeyCapGeometryChanged(GeometryChangedEvent e)
	{
		UpdateKeyCapWidth();
	}

	private void UpdateKeyCapWidth()
	{
		float height = keyCap.resolvedStyle.height;
		if (!float.IsNaN(height) && !(height <= 0f))
		{
			float num = height * Mathf.Max(glyph.WidthRatio, 1f);
			if (!Mathf.Approximately(num, keyCapMinWidth))
			{
				keyCapMinWidth = num;
				keyCap.style.minWidth = num;
			}
		}
	}
}
