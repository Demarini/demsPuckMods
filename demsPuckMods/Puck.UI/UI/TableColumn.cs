using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class TableColumn : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Title;

		[SerializeField]
		private float Width;

		[SerializeField]
		private float Grow;

		[SerializeField]
		private TableSortDirection DefaultSortDirection;

		[SerializeField]
		private bool Fit;

		[SerializeField]
		private bool Sortable;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Title_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Width_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Grow_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags DefaultSortDirection_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Fit_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Sortable_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[6]
			{
				new UxmlAttributeNames("Title", "title", null),
				new UxmlAttributeNames("Width", "width", null),
				new UxmlAttributeNames("Fit", "fit", null),
				new UxmlAttributeNames("Grow", "grow", null),
				new UxmlAttributeNames("Sortable", "sortable", null),
				new UxmlAttributeNames("DefaultSortDirection", "default-sort-direction", null)
			});
		}

		public override object CreateInstance()
		{
			return new TableColumn();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			TableColumn tableColumn = (TableColumn)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Title_UxmlAttributeFlags))
			{
				tableColumn.Title = Title;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Width_UxmlAttributeFlags))
			{
				tableColumn.Width = Width;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Fit_UxmlAttributeFlags))
			{
				tableColumn.Fit = Fit;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Grow_UxmlAttributeFlags))
			{
				tableColumn.Grow = Grow;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Sortable_UxmlAttributeFlags))
			{
				tableColumn.Sortable = Sortable;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(DefaultSortDirection_UxmlAttributeFlags))
			{
				tableColumn.DefaultSortDirection = DefaultSortDirection;
			}
		}
	}

	private readonly Label titleLabel;

	private readonly List<VisualElement> cells = new List<VisualElement>();

	private float width;

	private float fitWidth;

	private float grow;

	private bool fit;

	private bool shown = true;

	[UxmlAttribute]
	public string Title
	{
		get
		{
			return titleLabel.text;
		}
		set
		{
			titleLabel.text = value;
		}
	}

	[UxmlAttribute]
	public float Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
			ApplyLayout(this);
		}
	}

	[UxmlAttribute]
	public bool Fit
	{
		get
		{
			return fit;
		}
		set
		{
			fit = value;
			ApplyLayout(this);
			Refit();
		}
	}

	[UxmlAttribute]
	public float Grow
	{
		get
		{
			return grow;
		}
		set
		{
			grow = value;
			ApplyLayout(this);
		}
	}

	[UxmlAttribute]
	public bool Sortable
	{
		get
		{
			return ClassListContains("sortable");
		}
		set
		{
			EnableInClassList("sortable", value);
		}
	}

	[UxmlAttribute]
	public TableSortDirection DefaultSortDirection { get; set; }

	public bool Shown
	{
		get
		{
			return shown;
		}
		set
		{
			if (shown != value)
			{
				shown = value;
				ApplyLayoutToColumns();
			}
		}
	}

	public TableColumn()
	{
		AddToClassList("table-column");
		Add(new VisualElement
		{
			name = "SortArrow",
			pickingMode = PickingMode.Ignore
		});
		titleLabel = new Label
		{
			name = "TitleLabel",
			pickingMode = PickingMode.Ignore
		};
		Add(titleLabel);
		ApplyLayout(this);
		RegisterCell(this);
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		RegisterCallback<ClickEvent>(OnClick);
	}

	public void ApplyLayout(VisualElement cell)
	{
		float num = (fit ? Mathf.Max(width, fitWidth) : width);
		StyleLength styleLength = ((num > 0f) ? new StyleLength(num) : new StyleLength(StyleKeyword.Null));
		cell.style.width = (fit ? new StyleLength(StyleKeyword.Null) : styleLength);
		cell.style.minWidth = (fit ? styleLength : new StyleLength(StyleKeyword.Null));
		cell.style.flexShrink = ((num > 0f || fit) ? new StyleFloat(0f) : new StyleFloat(StyleKeyword.Null));
		cell.style.flexGrow = grow;
		cell.style.display = ((!shown) ? DisplayStyle.None : DisplayStyle.Flex);
		cell.EnableInClassList("table-fit", fit);
		cell.EnableInClassList("table-fill", grow > 0f);
		cell.EnableInClassList("table-last-column", IsLastColumn());
	}

	public void RegisterCell(VisualElement cell)
	{
		cells.Add(cell);
		for (int i = 0; i < cell.childCount; i++)
		{
			cell[i].RegisterCallback<GeometryChangedEvent>(OnContentGeometryChanged);
		}
	}

	public void UnregisterCell(VisualElement cell)
	{
		if (cells.Remove(cell))
		{
			for (int i = 0; i < cell.childCount; i++)
			{
				cell[i].UnregisterCallback<GeometryChangedEvent>(OnContentGeometryChanged);
			}
			Refit();
		}
	}

	public void Refit()
	{
		if (fit)
		{
			float a = 0f;
			for (int i = 0; i < cells.Count; i++)
			{
				a = Mathf.Max(a, GetContentWidth(cells[i]));
			}
			if (!Mathf.Approximately(a, fitWidth))
			{
				fitWidth = a;
				ApplyLayoutToCells();
			}
		}
	}

	private bool IsLastColumn()
	{
		if (base.parent == null)
		{
			return false;
		}
		for (int num = base.parent.childCount - 1; num >= 0; num--)
		{
			if (base.parent[num] is TableColumn { shown: not false } tableColumn)
			{
				return tableColumn == this;
			}
		}
		return false;
	}

	private void ApplyLayoutToColumns()
	{
		if (base.parent == null)
		{
			ApplyLayoutToCells();
			return;
		}
		for (int i = 0; i < base.parent.childCount; i++)
		{
			if (base.parent[i] is TableColumn tableColumn)
			{
				tableColumn.ApplyLayoutToCells();
			}
		}
	}

	private void ApplyLayoutToCells()
	{
		for (int i = 0; i < cells.Count; i++)
		{
			ApplyLayout(cells[i]);
		}
	}

	private static float GetContentWidth(VisualElement cell)
	{
		if (cell.resolvedStyle.display != DisplayStyle.None)
		{
			VisualElement visualElement = cell.parent;
			if (visualElement == null || visualElement.resolvedStyle.display != DisplayStyle.None)
			{
				IResolvedStyle resolvedStyle = cell.resolvedStyle;
				float num = resolvedStyle.paddingLeft + resolvedStyle.paddingRight + resolvedStyle.borderLeftWidth + resolvedStyle.borderRightWidth;
				for (int i = 0; i < cell.childCount; i++)
				{
					VisualElement visualElement2 = cell[i];
					if (visualElement2.resolvedStyle.display != DisplayStyle.None && !float.IsNaN(visualElement2.layout.width))
					{
						num += visualElement2.layout.width + visualElement2.resolvedStyle.marginLeft + visualElement2.resolvedStyle.marginRight;
					}
				}
				return num;
			}
		}
		return 0f;
	}

	private void OnAttachToPanel(AttachToPanelEvent attachToPanelEvent)
	{
		ApplyLayout(this);
	}

	private void OnContentGeometryChanged(GeometryChangedEvent geometryChangedEvent)
	{
		if (!Mathf.Approximately(geometryChangedEvent.oldRect.width, geometryChangedEvent.newRect.width))
		{
			Refit();
		}
	}

	private void OnClick(ClickEvent clickEvent)
	{
		if (Sortable)
		{
			GetFirstAncestorOfType<Table>()?.SortBy(this);
		}
	}
}
