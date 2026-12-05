using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class InfoTipOption : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Value;

		[SerializeField]
		private string Text;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Value_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Text_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("Value", "value", null),
				new UxmlAttributeNames("Text", "text", null)
			});
		}

		public override object CreateInstance()
		{
			return new InfoTipOption();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			InfoTipOption infoTipOption = (InfoTipOption)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Value_UxmlAttributeFlags))
			{
				infoTipOption.Value = Value;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Text_UxmlAttributeFlags))
			{
				infoTipOption.Text = Text;
			}
		}
	}

	[UxmlAttribute]
	public string Value { get; set; } = "";

	[UxmlAttribute]
	public string Text { get; set; } = "";
}
