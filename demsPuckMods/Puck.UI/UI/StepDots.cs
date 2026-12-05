using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class StepDots : ChildClassifier
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : ChildClassifier.UxmlSerializedData
	{
		[SerializeField]
		private int Count;

		[SerializeField]
		private int DoneCount;

		[SerializeField]
		private int CurrentIndex;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Count_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags DoneCount_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags CurrentIndex_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[3]
			{
				new UxmlAttributeNames("Count", "count", null),
				new UxmlAttributeNames("DoneCount", "done-count", null),
				new UxmlAttributeNames("CurrentIndex", "current-index", null)
			});
		}

		public override object CreateInstance()
		{
			return new StepDots();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			StepDots stepDots = (StepDots)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Count_UxmlAttributeFlags))
			{
				stepDots.Count = Count;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(DoneCount_UxmlAttributeFlags))
			{
				stepDots.DoneCount = DoneCount;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(CurrentIndex_UxmlAttributeFlags))
			{
				stepDots.CurrentIndex = CurrentIndex;
			}
		}
	}

	private const string DotClass = "dot";

	private const string DoneClass = "done";

	private const string CurrentClass = "current";

	private int count;

	private int doneCount;

	private int currentIndex = -1;

	[UxmlAttribute]
	public int Count
	{
		get
		{
			return count;
		}
		set
		{
			if (count != value)
			{
				count = value;
				Rebuild();
			}
		}
	}

	[UxmlAttribute]
	public int DoneCount
	{
		get
		{
			return doneCount;
		}
		set
		{
			if (doneCount != value)
			{
				doneCount = value;
				Paint();
			}
		}
	}

	[UxmlAttribute]
	public int CurrentIndex
	{
		get
		{
			return currentIndex;
		}
		set
		{
			if (currentIndex != value)
			{
				currentIndex = value;
				Paint();
			}
		}
	}

	public StepDots()
	{
		AddToClassList("stepDots");
		base.pickingMode = PickingMode.Ignore;
	}

	private void Rebuild()
	{
		for (int num = base.childCount - 1; num >= count; num--)
		{
			RemoveAt(num);
		}
		for (int i = base.childCount; i < count; i++)
		{
			VisualElement visualElement = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			visualElement.AddToClassList("dot");
			Add(visualElement);
		}
		Paint();
	}

	private void Paint()
	{
		for (int i = 0; i < base.childCount; i++)
		{
			bool flag = i < doneCount;
			base[i].EnableInClassList("done", flag);
			base[i].EnableInClassList("current", !flag && i == currentIndex);
		}
	}
}
