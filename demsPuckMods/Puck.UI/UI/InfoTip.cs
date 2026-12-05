using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class InfoTip : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Summary;

		[SerializeField]
		private string Note;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Summary_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Note_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("Summary", "summary", null),
				new UxmlAttributeNames("Note", "note", null)
			});
		}

		public override object CreateInstance()
		{
			return new InfoTip();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			InfoTip infoTip = (InfoTip)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Summary_UxmlAttributeFlags))
			{
				infoTip.Summary = Summary;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Note_UxmlAttributeFlags))
			{
				infoTip.Note = Note;
			}
		}
	}

	private const string FieldClassName = "hasInfoTip";

	private readonly VisualElement options = new VisualElement
	{
		name = "Options",
		pickingMode = PickingMode.Ignore
	};

	[UxmlAttribute]
	public string Summary { get; set; } = "";

	[UxmlAttribute]
	public string Note { get; set; } = "";

	public override VisualElement contentContainer => options;

	public InfoTip()
	{
		AddToClassList("infoTip");
		base.hierarchy.Add(options);
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
		RegisterCallback<PointerEnterEvent>(OnPointerEnter);
		RegisterCallback<PointerLeaveEvent>(OnPointerLeave);
	}

	public List<TooltipOption> GetOptions()
	{
		return options.Query<InfoTipOption>().ToList().ConvertAll((InfoTipOption option) => new TooltipOption(option.Value, option.Text));
	}

	private void MoveBeforeFieldInput()
	{
		if (base.parent != null && !base.parent.ClassListContains(BaseField<string>.ussClassName))
		{
			VisualElement visualElement = base.parent.Q(null, BaseField<string>.ussClassName);
			VisualElement visualElement2 = visualElement?.Q(null, BaseField<string>.inputUssClassName);
			if (visualElement2 != null && visualElement2.parent == visualElement)
			{
				visualElement.Insert(visualElement.IndexOf(visualElement2), this);
				visualElement.AddToClassList("hasInfoTip");
			}
		}
	}

	private void OnAttachToPanel(AttachToPanelEvent attachToPanelEvent)
	{
		base.schedule.Execute(MoveBeforeFieldInput);
	}

	private void OnDetachFromPanel(DetachFromPanelEvent detachFromPanelEvent)
	{
		EventManager.Trigger(new TooltipHideRequested(this));
	}

	private void OnPointerEnter(PointerEnterEvent pointerEnterEvent)
	{
		EventManager.Trigger(new TooltipShowRequested(this, Summary, GetOptions(), Note));
	}

	private void OnPointerLeave(PointerLeaveEvent pointerLeaveEvent)
	{
		EventManager.Trigger(new TooltipHideRequested(this));
	}
}
