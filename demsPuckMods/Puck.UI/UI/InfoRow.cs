using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class InfoRow : VisualElement
{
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
			return new InfoRow();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			InfoRow infoRow = (InfoRow)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Text_UxmlAttributeFlags))
			{
				infoRow.Text = Text;
			}
		}
	}

	private readonly VisualElement icon = new VisualElement
	{
		name = "Icon",
		pickingMode = PickingMode.Ignore
	};

	private readonly ControlText text = new ControlText
	{
		name = "Text"
	};

	[UxmlAttribute]
	public string Text
	{
		get
		{
			return text.Text;
		}
		set
		{
			text.Text = value;
		}
	}

	public InfoRow()
	{
		AddToClassList("infoRow");
		base.pickingMode = PickingMode.Ignore;
		Add(icon);
		Add(text);
	}
}
