using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class StatBlock : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Value;

		[SerializeField]
		private string Caption;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Value_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Caption_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("Value", "value", null),
				new UxmlAttributeNames("Caption", "caption", null)
			});
		}

		public override object CreateInstance()
		{
			return new StatBlock();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			StatBlock statBlock = (StatBlock)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Value_UxmlAttributeFlags))
			{
				statBlock.Value = Value;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Caption_UxmlAttributeFlags))
			{
				statBlock.Caption = Caption;
			}
		}
	}

	private readonly Label valueLabel = new Label
	{
		name = "ValueLabel",
		pickingMode = PickingMode.Ignore
	};

	private readonly Label captionLabel = new Label
	{
		name = "CaptionLabel",
		pickingMode = PickingMode.Ignore
	};

	[UxmlAttribute]
	public string Value
	{
		get
		{
			return valueLabel.text;
		}
		set
		{
			valueLabel.text = value;
		}
	}

	[UxmlAttribute]
	public string Caption
	{
		get
		{
			return captionLabel.text;
		}
		set
		{
			captionLabel.text = value;
		}
	}

	public StatBlock()
	{
		AddToClassList("statBlock");
		base.pickingMode = PickingMode.Ignore;
		Add(valueLabel);
		Add(captionLabel);
	}
}
