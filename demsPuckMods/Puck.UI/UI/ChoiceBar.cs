using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class ChoiceBar : ChildClassifier
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : ChildClassifier.UxmlSerializedData
	{
		[SerializeField]
		private string Choices;

		[SerializeField]
		private int ChosenIndex;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Choices_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ChosenIndex_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("Choices", "choices", null),
				new UxmlAttributeNames("ChosenIndex", "chosen-index", null)
			});
		}

		public override object CreateInstance()
		{
			return new ChoiceBar();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			ChoiceBar choiceBar = (ChoiceBar)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Choices_UxmlAttributeFlags))
			{
				choiceBar.Choices = Choices;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ChosenIndex_UxmlAttributeFlags))
			{
				choiceBar.ChosenIndex = ChosenIndex;
			}
		}
	}

	private const string ChoiceClass = "choice";

	private const string ChosenClass = "chosen";

	private const char ChoiceSeparator = ',';

	private readonly List<Label> labels = new List<Label>();

	private int chosenIndex = -1;

	[UxmlAttribute]
	public string Choices
	{
		get
		{
			return string.Join(',', labels.ConvertAll((Label label) => label.text));
		}
		set
		{
			SetChoices(string.IsNullOrEmpty(value) ? Array.Empty<string>() : value.Split(','));
		}
	}

	[UxmlAttribute]
	public int ChosenIndex
	{
		get
		{
			return chosenIndex;
		}
		set
		{
			if (chosenIndex != value)
			{
				chosenIndex = value;
				PaintChosen();
			}
		}
	}

	public ChoiceBar()
	{
		AddToClassList("choiceBar");
		base.pickingMode = PickingMode.Ignore;
	}

	public void SetChoices(IReadOnlyList<string> shownChoices)
	{
		for (int num = labels.Count - 1; num >= shownChoices.Count; num--)
		{
			labels[num].RemoveFromHierarchy();
			labels.RemoveAt(num);
		}
		for (int i = 0; i < shownChoices.Count; i++)
		{
			if (i == labels.Count)
			{
				AddLabel();
			}
			labels[i].text = shownChoices[i];
		}
		PaintChosen();
	}

	private void AddLabel()
	{
		Label label = new Label
		{
			pickingMode = PickingMode.Ignore
		};
		label.AddToClassList("choice");
		labels.Add(label);
		Add(label);
	}

	private void PaintChosen()
	{
		for (int i = 0; i < labels.Count; i++)
		{
			labels[i].EnableInClassList("chosen", i == chosenIndex);
		}
	}
}
