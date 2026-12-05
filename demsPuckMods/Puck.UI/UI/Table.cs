using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Table : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string SortColumn;

		[SerializeField]
		private TableSortDirection SortDirection;

		[SerializeField]
		private bool ShowHeader;

		[SerializeField]
		private bool Interactive;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags SortColumn_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags SortDirection_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags ShowHeader_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Interactive_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[4]
			{
				new UxmlAttributeNames("ShowHeader", "show-header", null),
				new UxmlAttributeNames("Interactive", "interactive", null),
				new UxmlAttributeNames("SortColumn", "sort-column", null),
				new UxmlAttributeNames("SortDirection", "sort-direction", null)
			});
		}

		public override object CreateInstance()
		{
			return new Table();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Table table = (Table)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(ShowHeader_UxmlAttributeFlags))
			{
				table.ShowHeader = ShowHeader;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Interactive_UxmlAttributeFlags))
			{
				table.Interactive = Interactive;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(SortColumn_UxmlAttributeFlags))
			{
				table.SortColumn = SortColumn;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(SortDirection_UxmlAttributeFlags))
			{
				table.SortDirection = SortDirection;
			}
		}
	}

	private readonly VisualElement header;

	private readonly ScrollView body;

	private readonly ChildClassifier rows;

	private readonly VisualElement pinnedRows;

	private readonly List<TableColumn> columns = new List<TableColumn>();

	private string sortColumn;

	private TableSortDirection sortDirection;

	public override VisualElement contentContainer => header;

	public VisualElement RowContainer => rows;

	public VisualElement PinnedRowContainer => pinnedRows;

	[UxmlAttribute]
	public bool ShowHeader
	{
		get
		{
			return !ClassListContains("headerless");
		}
		set
		{
			EnableInClassList("headerless", !value);
		}
	}

	[UxmlAttribute]
	public bool Interactive
	{
		get
		{
			return ClassListContains("interactive");
		}
		set
		{
			EnableInClassList("interactive", value);
		}
	}

	[UxmlAttribute]
	public string SortColumn
	{
		get
		{
			return sortColumn;
		}
		set
		{
			sortColumn = value;
			StyleSortArrows();
		}
	}

	[UxmlAttribute]
	public TableSortDirection SortDirection
	{
		get
		{
			return sortDirection;
		}
		set
		{
			sortDirection = value;
			StyleSortArrows();
		}
	}

	public event Action SortChanged;

	public Table()
	{
		AddToClassList("table");
		header = new VisualElement
		{
			name = "TableHeader"
		};
		base.hierarchy.Add(header);
		body = new ScrollView(ScrollViewMode.Vertical)
		{
			name = "TableBody",
			horizontalScrollerVisibility = ScrollerVisibility.Hidden,
			verticalScrollerVisibility = ScrollerVisibility.Auto
		};
		base.hierarchy.Add(body);
		rows = new ChildClassifier
		{
			name = "TableRows"
		};
		body.Add(rows);
		pinnedRows = new VisualElement
		{
			name = "TablePinnedRows"
		};
		base.hierarchy.Add(pinnedRows);
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		body.contentViewport.RegisterCallback<GeometryChangedEvent>(OnBodyViewportGeometryChanged);
	}

	public IReadOnlyList<TableColumn> GetColumns()
	{
		columns.Clear();
		for (int i = 0; i < header.childCount; i++)
		{
			if (header[i] is TableColumn item)
			{
				columns.Add(item);
			}
		}
		return columns;
	}

	public void SortBy(TableColumn column)
	{
		if (column.name == sortColumn)
		{
			sortDirection = ((sortDirection == TableSortDirection.Ascending) ? TableSortDirection.Descending : TableSortDirection.Ascending);
		}
		else
		{
			sortColumn = column.name;
			sortDirection = column.DefaultSortDirection;
		}
		StyleSortArrows();
		this.SortChanged?.Invoke();
	}

	private void OnAttachToPanel(AttachToPanelEvent attachToPanelEvent)
	{
		StyleSortArrows();
	}

	private void OnBodyViewportGeometryChanged(GeometryChangedEvent geometryChangedEvent)
	{
		EnableInClassList("scrolling", body.verticalScroller.style.display.value != DisplayStyle.None);
	}

	private void StyleSortArrows()
	{
		IReadOnlyList<TableColumn> readOnlyList = GetColumns();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			TableColumn tableColumn = readOnlyList[i];
			bool flag = tableColumn.name == sortColumn;
			tableColumn.EnableInClassList("sorted", flag);
			tableColumn.EnableInClassList("descending", flag && sortDirection == TableSortDirection.Descending);
		}
	}
}
