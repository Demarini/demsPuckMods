using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class HoldPrompt : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Text;

		[SerializeField]
		private bool Small;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Text_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Small_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("Small", "small", null),
				new UxmlAttributeNames("Text", "text", null)
			});
		}

		public override object CreateInstance()
		{
			return new HoldPrompt();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			HoldPrompt holdPrompt = (HoldPrompt)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Small_UxmlAttributeFlags))
			{
				holdPrompt.Small = Small;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Text_UxmlAttributeFlags))
			{
				holdPrompt.Text = Text;
			}
		}
	}

	private const string SmallClass = "small";

	private const string LargeClass = "large";

	private readonly VisualElement fill = new VisualElement
	{
		name = "Fill",
		pickingMode = PickingMode.Ignore
	};

	private readonly ControlText text = new ControlText
	{
		name = "Text"
	};

	private float progress;

	[UxmlAttribute]
	public bool Small
	{
		get
		{
			return ClassListContains("small");
		}
		set
		{
			EnableInClassList("small", value);
			text.EnableInClassList("large", !value);
		}
	}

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

	public float Progress
	{
		get
		{
			return progress;
		}
		set
		{
			float a = Mathf.Clamp01(value);
			if (!Mathf.Approximately(a, progress))
			{
				progress = a;
				fill.style.width = Length.Percent(progress * 100f);
			}
		}
	}

	public HoldPrompt()
	{
		AddToClassList("holdPrompt");
		base.pickingMode = PickingMode.Ignore;
		text.AddToClassList("large");
		Add(fill);
		Add(text);
	}
}
