using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class LockOverlay : VisualElement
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
			return new LockOverlay();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			LockOverlay lockOverlay = (LockOverlay)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Text_UxmlAttributeFlags))
			{
				lockOverlay.Text = Text;
			}
		}
	}

	private const string LockedClass = "locked";

	private readonly Label textLabel = new Label
	{
		name = "TextLabel",
		pickingMode = PickingMode.Ignore
	};

	[UxmlAttribute]
	public string Text
	{
		get
		{
			return textLabel.text;
		}
		set
		{
			textLabel.text = value;
		}
	}

	public LockOverlay()
	{
		AddToClassList("lockOverlay");
		base.pickingMode = PickingMode.Ignore;
		Add(new VisualElement
		{
			name = "Icon",
			pickingMode = PickingMode.Ignore
		});
		Add(textLabel);
	}

	public static bool IsLocked(VisualElement host)
	{
		return host.ClassListContains("locked");
	}

	public static void SetLocked(VisualElement host, bool isLocked)
	{
		host.EnableInClassList("locked", isLocked);
		host.SetEnabled(!isLocked);
	}
}
