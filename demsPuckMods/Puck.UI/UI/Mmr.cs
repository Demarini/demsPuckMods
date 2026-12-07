using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Mmr : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private MmrSize Size;

		[UxmlAttribute("value")]
		[SerializeField]
		private int ValueAttribute;

		[UxmlAttribute("change")]
		[SerializeField]
		private int ChangeAttribute;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Size_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ValueAttribute_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ChangeAttribute_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[3]
			{
				new UxmlAttributeNames("Size", "size", null),
				new UxmlAttributeNames("ValueAttribute", "value", null),
				new UxmlAttributeNames("ChangeAttribute", "change", null)
			});
		}

		public override object CreateInstance()
		{
			return new Mmr();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Mmr mmr = (Mmr)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Size_UxmlAttributeFlags))
			{
				mmr.Size = Size;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ValueAttribute_UxmlAttributeFlags))
			{
				mmr.ValueAttribute = ValueAttribute;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ChangeAttribute_UxmlAttributeFlags))
			{
				mmr.ChangeAttribute = ChangeAttribute;
			}
		}
	}

	private const string GainClass = "gain";

	private const string LossClass = "loss";

	private const string ReachedClass = "reached";

	private const string ChangeFormat = "+0;-0";

	private const string TopTierText = "Top tier";

	private const string NextTierFormat = "{0} to next tier";

	private const string WidestFourDigitText = "0000";

	private static readonly string[] TierClasses = (from tier in Enumerable.Range(0, MmrUtils.TierCount)
		select $"tier-{tier}").ToArray();

	private MmrSize size = MmrSize.Medium;

	private int? value;

	private int? change;

	private VisualElement valueRow;

	private Label valueLabel;

	private Label changeLabel;

	private ProgressSegments gauge;

	private ProgressSegments tierProgress;

	private VisualElement pointer;

	private Label nextTierLabel;

	private IndexedElementList<Label> floors;

	[UxmlAttribute]
	public MmrSize Size
	{
		get
		{
			return size;
		}
		set
		{
			size = value;
			UpdateSizeClasses();
			if (IsAttached)
			{
				BuildSizeParts();
			}
			PaintValue();
		}
	}

	public int? Value
	{
		get
		{
			return value;
		}
		set
		{
			if (this.value != value)
			{
				this.value = value;
				PaintValue();
			}
		}
	}

	public int? Change
	{
		get
		{
			return change;
		}
		set
		{
			if (change != value)
			{
				change = value;
				PaintChange();
			}
		}
	}

	[UxmlAttribute("value")]
	private int ValueAttribute
	{
		get
		{
			return Value.GetValueOrDefault();
		}
		set
		{
			Value = value;
		}
	}

	[UxmlAttribute("change")]
	private int ChangeAttribute
	{
		get
		{
			return Change.GetValueOrDefault();
		}
		set
		{
			Change = value;
		}
	}

	private bool IsAttached => valueLabel != null;

	public Mmr()
	{
		AddToClassList("mmr");
		UpdateSizeClasses();
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel, TrickleDown.TrickleDown);
	}

	public static void AddSmall(VisualElement parent, VisualTreeAsset mmrAsset)
	{
		TemplateContainer templateContainer = mmrAsset.Instantiate();
		Mmr mmr = templateContainer.Q<Mmr>();
		mmr.Size = MmrSize.Small;
		mmr.Value = null;
		mmr.Change = null;
		parent.Add(templateContainer);
	}

	public static string GetTierClass(int tier)
	{
		return TierClasses[tier];
	}

	public static void SetTierClass(VisualElement element, int tier)
	{
		for (int i = 0; i < TierClasses.Length; i++)
		{
			element.EnableInClassList(TierClasses[i], i == tier);
		}
	}

	private void UpdateSizeClasses()
	{
		EnableInClassList("small", Size == MmrSize.Small);
		EnableInClassList("medium", Size == MmrSize.Medium);
		EnableInClassList("large", Size == MmrSize.Large);
	}

	private void BuildSizeParts()
	{
		gauge.Count = ((Size != MmrSize.Small) ? MmrUtils.TierCount : 0);
		floors.Reconcile((Size == MmrSize.Large) ? MmrUtils.TierCount : 0);
	}

	private void PaintValue()
	{
		if (!Value.HasValue)
		{
			base.style.display = DisplayStyle.None;
			return;
		}
		base.style.display = DisplayStyle.Flex;
		int tier = MmrUtils.GetTier(Value.Value);
		float num = MmrUtils.GetTierProgress(Value.Value);
		SetTierClass(this, tier);
		if (IsAttached)
		{
			valueLabel.text = Value.ToString();
			gauge.FilledCount = tier;
			gauge.CurrentProgress = num;
			tierProgress.CurrentProgress = num;
			if (Size == MmrSize.Large)
			{
				int? nextTierFloor = MmrUtils.GetNextTierFloor(Value.Value);
				PlacePointer(tier, num);
				floors.Reconcile(MmrUtils.TierCount);
				nextTierLabel.text = ((!nextTierFloor.HasValue) ? "Top tier" : $"{nextTierFloor - Value} to next tier");
			}
		}
	}

	private void PaintChange()
	{
		if (IsAttached)
		{
			Label element = changeLabel;
			int? num = Change;
			bool flag = ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false);
			UIUtils.SetShown(element, !flag);
			changeLabel.text = Change?.ToString("+0;-0");
			changeLabel.EnableInClassList("gain", Change > 0);
			changeLabel.EnableInClassList("loss", Change < 0);
		}
	}

	private void PlacePointer(int tier, float progress)
	{
		Rect rect = gauge[tier].layout;
		pointer.style.translate = new Translate(rect.x + rect.width * progress, 0f);
	}

	private Label CreateFloor(int tier)
	{
		return new Label(MmrUtils.GetTierFloor(tier).ToString())
		{
			pickingMode = PickingMode.Ignore
		};
	}

	private void UpdateFloor(int tier, Label floor)
	{
		floor.EnableInClassList("reached", Value.HasValue && tier <= MmrUtils.GetTier(Value.Value));
	}

	private void OnAttachToPanel(AttachToPanelEvent e)
	{
		valueRow = this.Q("Value");
		valueLabel = this.Q<Label>("ValueLabel");
		changeLabel = this.Q<Label>("ChangeLabel");
		gauge = this.Q<ProgressSegments>("Gauge");
		tierProgress = this.Q<ProgressSegments>("TierProgress");
		pointer = this.Q("Pointer");
		nextTierLabel = this.Q<Label>("NextTierLabel");
		if (floors == null)
		{
			floors = new IndexedElementList<Label>(this.Q("Floors"), CreateFloor, (Label floor) => floor, UpdateFloor);
		}
		gauge.RegisterCallback<GeometryChangedEvent>(OnGaugeGeometryChanged);
		valueLabel.RegisterCallback<GeometryChangedEvent>(OnValueLabelGeometryChanged);
		BuildSizeParts();
		PaintValue();
		PaintChange();
	}

	private void FitValueRowToFourDigits()
	{
		float x = valueLabel.MeasureTextSize("0000", 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
		if (!Mathf.Approximately(valueRow.style.minWidth.value.value, x))
		{
			valueRow.style.minWidth = x;
		}
	}

	private void FitTierProgressToValue()
	{
		float num = Mathf.Max(valueLabel.layout.width, valueRow.style.minWidth.value.value);
		if (!Mathf.Approximately(tierProgress.style.width.value.value, num))
		{
			tierProgress.style.width = num;
		}
	}

	private void OnValueLabelGeometryChanged(GeometryChangedEvent e)
	{
		FitValueRowToFourDigits();
		FitTierProgressToValue();
	}

	private void OnGaugeGeometryChanged(GeometryChangedEvent e)
	{
		if (Size == MmrSize.Large && Value.HasValue)
		{
			PlacePointer(MmrUtils.GetTier(Value.Value), MmrUtils.GetTierProgress(Value.Value));
		}
	}
}
