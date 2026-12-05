using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class UniversalButton : Button
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : Button.UxmlSerializedData
	{
		[SerializeField]
		private string LabelText;

		[SerializeField]
		private StyleBackground Texture;

		[SerializeField]
		private UniversalButtonStyle ButtonStyle;

		[SerializeField]
		private UniversalButtonHoverStyle HoverStyle;

		[SerializeField]
		private UniversalButtonSize Size;

		[SerializeField]
		private UniversalButtonPadding Padding;

		[SerializeField]
		private UniversalButtonIconPosition IconPosition;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags LabelText_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Texture_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ButtonStyle_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags HoverStyle_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Size_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Padding_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags IconPosition_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[7]
			{
				new UxmlAttributeNames("Texture", "texture", null),
				new UxmlAttributeNames("LabelText", "label-text", null),
				new UxmlAttributeNames("ButtonStyle", "button-style", null),
				new UxmlAttributeNames("HoverStyle", "hover-style", null),
				new UxmlAttributeNames("Size", "size", null),
				new UxmlAttributeNames("Padding", "padding", null),
				new UxmlAttributeNames("IconPosition", "icon-position", null)
			});
		}

		public override object CreateInstance()
		{
			return new UniversalButton();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			UniversalButton universalButton = (UniversalButton)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Texture_UxmlAttributeFlags))
			{
				universalButton.Texture = Texture;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(LabelText_UxmlAttributeFlags))
			{
				universalButton.LabelText = LabelText;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ButtonStyle_UxmlAttributeFlags))
			{
				universalButton.ButtonStyle = ButtonStyle;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(HoverStyle_UxmlAttributeFlags))
			{
				universalButton.HoverStyle = HoverStyle;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Size_UxmlAttributeFlags))
			{
				universalButton.Size = Size;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Padding_UxmlAttributeFlags))
			{
				universalButton.Padding = Padding;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(IconPosition_UxmlAttributeFlags))
			{
				universalButton.IconPosition = IconPosition;
			}
		}
	}

	private StyleBackground texture;

	private string labelText;

	private UniversalButtonStyle buttonStyle;

	private UniversalButtonHoverStyle hoverStyle;

	private UniversalButtonSize size;

	private UniversalButtonPadding padding;

	private UniversalButtonIconPosition iconPosition;

	private Icon icon;

	private Label textLabel;

	[UxmlAttribute]
	public StyleBackground Texture
	{
		get
		{
			return texture;
		}
		set
		{
			SetAndUpdate(ref texture, value);
		}
	}

	[UxmlAttribute]
	public string LabelText
	{
		get
		{
			return labelText;
		}
		set
		{
			SetAndUpdate(ref labelText, value);
		}
	}

	[UxmlAttribute]
	public UniversalButtonStyle ButtonStyle
	{
		get
		{
			return buttonStyle;
		}
		set
		{
			SetAndUpdate(ref buttonStyle, value);
		}
	}

	[UxmlAttribute]
	public UniversalButtonHoverStyle HoverStyle
	{
		get
		{
			return hoverStyle;
		}
		set
		{
			SetAndUpdate(ref hoverStyle, value);
		}
	}

	[UxmlAttribute]
	public UniversalButtonSize Size
	{
		get
		{
			return size;
		}
		set
		{
			SetAndUpdate(ref size, value);
		}
	}

	[UxmlAttribute]
	public UniversalButtonPadding Padding
	{
		get
		{
			return padding;
		}
		set
		{
			SetAndUpdate(ref padding, value);
		}
	}

	[UxmlAttribute]
	public UniversalButtonIconPosition IconPosition
	{
		get
		{
			return iconPosition;
		}
		set
		{
			SetAndUpdate(ref iconPosition, value);
		}
	}

	public UniversalButton()
	{
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel, TrickleDown.TrickleDown);
	}

	private void OnAttachToPanel(AttachToPanelEvent e)
	{
		icon = this.Query<Icon>();
		textLabel = this.Query<Label>("TextLabel");
		Update();
	}

	private bool HasIcon()
	{
		return Texture.value != default(Background);
	}

	private bool HasText()
	{
		return !string.IsNullOrEmpty(LabelText);
	}

	private void Update()
	{
		UpdateIcon();
		UpdateTextLabel();
		UpdateIconOrder();
		UpdateStyleClasses();
		UpdateHoverStyleClasses();
		UpdateSizeClasses();
		UpdatePaddingClasses();
		UpdateContentClasses();
	}

	private void UpdateIcon()
	{
		if (icon != null)
		{
			icon.Texture = Texture;
			UIUtils.SetShown(icon, HasIcon());
		}
	}

	private void UpdateTextLabel()
	{
		if (textLabel != null)
		{
			textLabel.text = LabelText;
			UIUtils.SetShown(textLabel, HasText());
		}
	}

	private void SetAndUpdate<T>(ref T field, T value)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			Update();
		}
	}

	private void UpdateIconOrder()
	{
		if (icon != null && IndexOf(icon) == 0 != (IconPosition == UniversalButtonIconPosition.BeforeText))
		{
			if (IconPosition == UniversalButtonIconPosition.BeforeText)
			{
				icon.SendToBack();
			}
			else
			{
				icon.BringToFront();
			}
		}
	}

	private void UpdateStyleClasses()
	{
		EnableInClassList("transparent", ButtonStyle == UniversalButtonStyle.Transparent);
		EnableInClassList("primary", ButtonStyle == UniversalButtonStyle.Primary);
	}

	private void UpdateHoverStyleClasses()
	{
		EnableInClassList("hoverFill", HoverStyle == UniversalButtonHoverStyle.Fill);
		EnableInClassList("hoverContents", HoverStyle == UniversalButtonHoverStyle.Contents);
	}

	private void UpdateSizeClasses()
	{
		EnableInClassList("small", Size == UniversalButtonSize.Small);
		EnableInClassList("medium", Size == UniversalButtonSize.Medium);
		EnableInClassList("large", Size == UniversalButtonSize.Large);
		EnableInClassList("inline", Size == UniversalButtonSize.Inline);
	}

	private void UpdatePaddingClasses()
	{
		EnableInClassList("paddingNone", Padding == UniversalButtonPadding.None);
		EnableInClassList("paddingXxs", Padding == UniversalButtonPadding.Xxs);
	}

	private void UpdateContentClasses()
	{
		bool flag = HasIcon() && HasText();
		EnableInClassList("iconOnly", HasIcon() && !HasText());
		EnableInClassList("iconBeforeText", flag && IconPosition == UniversalButtonIconPosition.BeforeText);
		EnableInClassList("iconAfterText", flag && IconPosition == UniversalButtonIconPosition.AfterText);
	}
}
