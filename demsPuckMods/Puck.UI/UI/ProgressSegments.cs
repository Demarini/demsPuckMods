using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class ProgressSegments : ChildClassifier
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : ChildClassifier.UxmlSerializedData
	{
		[SerializeField]
		private int Count;

		[SerializeField]
		private int FilledCount;

		[SerializeField]
		private float CurrentProgress;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Count_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags FilledCount_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags CurrentProgress_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[3]
			{
				new UxmlAttributeNames("Count", "count", null),
				new UxmlAttributeNames("FilledCount", "filled-count", null),
				new UxmlAttributeNames("CurrentProgress", "current-progress", null)
			});
		}

		public override object CreateInstance()
		{
			return new ProgressSegments();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			ProgressSegments progressSegments = (ProgressSegments)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Count_UxmlAttributeFlags))
			{
				progressSegments.Count = Count;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(FilledCount_UxmlAttributeFlags))
			{
				progressSegments.FilledCount = FilledCount;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(CurrentProgress_UxmlAttributeFlags))
			{
				progressSegments.CurrentProgress = CurrentProgress;
			}
		}
	}

	private const string SegmentClass = "segment";

	private const string FillClass = "fill";

	private const string CurrentClass = "current";

	private readonly List<VisualElement> fills = new List<VisualElement>();

	private int count;

	private int filledCount;

	private float currentProgress;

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
	public int FilledCount
	{
		get
		{
			return filledCount;
		}
		set
		{
			if (filledCount != value)
			{
				filledCount = value;
				Paint();
			}
		}
	}

	[UxmlAttribute]
	public float CurrentProgress
	{
		get
		{
			return currentProgress;
		}
		set
		{
			if (currentProgress != value)
			{
				currentProgress = value;
				Paint();
			}
		}
	}

	public ProgressSegments()
	{
		AddToClassList("progressSegments");
		base.pickingMode = PickingMode.Ignore;
	}

	private void Rebuild()
	{
		for (int num = base.childCount - 1; num >= count; num--)
		{
			RemoveAt(num);
			fills.RemoveAt(num);
		}
		for (int i = base.childCount; i < count; i++)
		{
			VisualElement visualElement = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			VisualElement visualElement2 = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			visualElement.AddToClassList("segment");
			visualElement.AddToClassList(string.Format("{0}-{1}", "segment", i));
			visualElement2.AddToClassList("fill");
			visualElement.Add(visualElement2);
			Add(visualElement);
			fills.Add(visualElement2);
		}
		Paint();
	}

	private void Paint()
	{
		for (int i = 0; i < base.childCount; i++)
		{
			VisualElement visualElement = base[i];
			bool num = i < filledCount;
			bool flag = i == filledCount;
			float x = (num ? 1f : (flag ? currentProgress : 0f));
			visualElement.EnableInClassList("current", flag);
			fills[i].style.scale = new Scale(new Vector2(x, 1f));
		}
	}
}
