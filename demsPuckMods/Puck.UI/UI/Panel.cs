using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Panel : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private Color Tint;

		[SerializeField]
		private bool BackdropBlur;

		[SerializeField]
		private bool Dots;

		[SerializeField]
		private bool Shadow;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Tint_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags BackdropBlur_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Dots_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Shadow_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[4]
			{
				new UxmlAttributeNames("BackdropBlur", "backdrop-blur", null),
				new UxmlAttributeNames("Dots", "dots", null),
				new UxmlAttributeNames("Shadow", "shadow", null),
				new UxmlAttributeNames("Tint", "tint", null)
			});
		}

		public override object CreateInstance()
		{
			return new Panel();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Panel panel = (Panel)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(BackdropBlur_UxmlAttributeFlags))
			{
				panel.BackdropBlur = BackdropBlur;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Dots_UxmlAttributeFlags))
			{
				panel.Dots = Dots;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Shadow_UxmlAttributeFlags))
			{
				panel.Shadow = Shadow;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Tint_UxmlAttributeFlags))
			{
				panel.Tint = Tint;
			}
		}
	}

	private readonly VisualElement backdrop;

	[UxmlAttribute]
	public bool BackdropBlur
	{
		get
		{
			return ClassListContains("backdropBlur");
		}
		set
		{
			EnableInClassList("backdropBlur", value);
		}
	}

	[UxmlAttribute]
	public bool Dots
	{
		get
		{
			return ClassListContains("dots");
		}
		set
		{
			EnableInClassList("dots", value);
		}
	}

	[UxmlAttribute]
	public bool Shadow
	{
		get
		{
			return !ClassListContains("noShadow");
		}
		set
		{
			EnableInClassList("noShadow", !value);
		}
	}

	[UxmlAttribute]
	public Color Tint
	{
		get
		{
			return backdrop.style.backgroundColor.value;
		}
		set
		{
			backdrop.style.backgroundColor = value;
		}
	}

	public Panel()
	{
		AddToClassList("panel");
		backdrop = CreateLayer("Backdrop");
		this.AddManipulator(new EffectLayers(CreateLayer("Blur"), backdrop));
		Add(CreateLayer("Dots"));
	}

	private static VisualElement CreateLayer(string name)
	{
		return new VisualElement
		{
			name = name,
			pickingMode = PickingMode.Ignore
		};
	}
}
