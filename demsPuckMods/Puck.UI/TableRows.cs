using System;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class TableRows<TKey>
{
	private readonly record struct CellBinding(Action<VisualElement> Build, Action<TKey, VisualElement> Update);

	private readonly Table table;

	private readonly Action<TKey, VisualElement> updateRow;

	private readonly Action<TKey> disposeRow;

	private readonly bool isInteractive;

	private readonly KeyedElementList<TKey> rows;

	private readonly Dictionary<string, CellBinding> cellBindings = new Dictionary<string, CellBinding>();

	private readonly Dictionary<string, Comparison<TKey>> sortComparisons = new Dictionary<string, Comparison<TKey>>();

	private readonly Comparison<TKey> compareBySortColumn;

	private Comparison<TKey> tieBreaker;

	private Predicate<TKey> filter;

	private Action<TKey> rowClicked;

	private Predicate<TKey> isRowClickable;

	public int Count => rows.Count;

	public event Action<TKey, VisualElement, Vector2> RowContextClicked;

	public TableRows(Table table, Action<TKey, VisualElement> updateRow = null, Action<TKey> disposeRow = null, bool isPinned = false, bool isInteractive = true)
	{
		this.table = table;
		this.updateRow = updateRow;
		this.disposeRow = disposeRow;
		this.isInteractive = isInteractive;
		rows = new KeyedElementList<TKey>(isPinned ? table.PinnedRowContainer : table.RowContainer, CreateRow, UpdateRow, DisposeRow);
		compareBySortColumn = CompareBySortColumn;
		table.SortChanged += Sort;
	}

	public void BindText(string columnName, Func<TKey, string> getText)
	{
		BindCell(columnName, delegate(VisualElement cell)
		{
			cell.Add(new Label());
		}, delegate(TKey key, VisualElement cell)
		{
			((Label)cell[0]).text = getText(key);
		});
	}

	public void BindCell(string columnName, Action<VisualElement> build, Action<TKey, VisualElement> update)
	{
		cellBindings[columnName] = new CellBinding(build, update);
	}

	public void BindSort(string columnName, Comparison<TKey> comparison)
	{
		sortComparisons[columnName] = comparison;
	}

	public void SetTieBreaker(Comparison<TKey> comparison)
	{
		tieBreaker = comparison;
	}

	public void SetFilter(Predicate<TKey> predicate)
	{
		filter = predicate;
	}

	public void BindClick(Action<TKey> onClick, Predicate<TKey> isClickable = null)
	{
		rowClicked = onClick;
		isRowClickable = isClickable;
	}

	public bool Contains(TKey key)
	{
		VisualElement row;
		return rows.TryGet(key, out row);
	}

	public bool TryGetRow(TKey key, out VisualElement row)
	{
		return rows.TryGet(key, out row);
	}

	public void Add(TKey key)
	{
		rows.Add(key);
	}

	public void Clear()
	{
		rows.Clear();
	}

	public void Reconcile(IReadOnlyList<TKey> keys)
	{
		rows.Reconcile(keys);
	}

	public void Update(TKey key)
	{
		rows.Update(key);
	}

	public void UpdateAll()
	{
		foreach (TKey key in rows.Rows.Keys)
		{
			rows.Update(key);
		}
	}

	public void Filter()
	{
		foreach (KeyValuePair<TKey, VisualElement> row in rows.Rows)
		{
			ApplyFilter(row.Key, row.Value);
		}
	}

	public void Sort()
	{
		if (table.SortColumn != null && sortComparisons.ContainsKey(table.SortColumn))
		{
			rows.Sort(compareBySortColumn);
		}
	}

	public void Sort(Comparison<TKey> comparison)
	{
		rows.Sort(comparison);
	}

	public int CountVisible()
	{
		int num = 0;
		foreach (VisualElement value in rows.Rows.Values)
		{
			if (value.style.display.value != DisplayStyle.None)
			{
				num++;
			}
		}
		return num;
	}

	private VisualElement CreateRow(TKey key)
	{
		VisualElement visualElement = new VisualElement();
		visualElement.AddToClassList("table-row");
		visualElement.EnableInClassList("interactive", table.Interactive && isInteractive);
		IReadOnlyList<TableColumn> columns = table.GetColumns();
		for (int i = 0; i < columns.Count; i++)
		{
			TableColumn tableColumn = columns[i];
			ChildClassifier childClassifier = new ChildClassifier
			{
				name = tableColumn.name
			};
			childClassifier.AddToClassList("table-cell");
			tableColumn.ApplyLayout(childClassifier);
			if (cellBindings.TryGetValue(tableColumn.name, out var value))
			{
				value.Build(childClassifier);
			}
			tableColumn.RegisterCell(childClassifier);
			visualElement.Add(childClassifier);
		}
		if (isInteractive)
		{
			visualElement.RegisterCallback<ClickEvent, TKey>(OnRowClicked, key);
			visualElement.RegisterCallback<PointerUpEvent, TKey>(OnRowPointerUp, key);
		}
		return visualElement;
	}

	private void UpdateRow(TKey key, VisualElement row)
	{
		for (int i = 0; i < row.childCount; i++)
		{
			VisualElement visualElement = row[i];
			if (cellBindings.TryGetValue(visualElement.name, out var value))
			{
				value.Update(key, visualElement);
			}
		}
		row.EnableInClassList("clickable", IsClickable(key));
		updateRow?.Invoke(key, row);
		ApplyFilter(key, row);
	}

	private void ApplyFilter(TKey key, VisualElement row)
	{
		DisplayStyle displayStyle = ((filter != null && !filter(key)) ? DisplayStyle.None : DisplayStyle.Flex);
		if (row.style.display.value != displayStyle)
		{
			row.style.display = displayStyle;
			RefitColumns();
		}
	}

	private void RefitColumns()
	{
		IReadOnlyList<TableColumn> columns = table.GetColumns();
		for (int i = 0; i < columns.Count; i++)
		{
			columns[i].Refit();
		}
	}

	private void DisposeRow(TKey key, VisualElement row)
	{
		row.UnregisterCallback<ClickEvent, TKey>(OnRowClicked);
		row.UnregisterCallback<PointerUpEvent, TKey>(OnRowPointerUp);
		IReadOnlyList<TableColumn> columns = table.GetColumns();
		for (int i = 0; i < columns.Count; i++)
		{
			columns[i].UnregisterCell(row[i]);
		}
		disposeRow?.Invoke(key);
	}

	private int CompareBySortColumn(TKey keyA, TKey keyB)
	{
		int num = sortComparisons[table.SortColumn](keyA, keyB);
		if (table.SortDirection == TableSortDirection.Descending)
		{
			num = -num;
		}
		if (num == 0 && tieBreaker != null)
		{
			num = tieBreaker(keyA, keyB);
		}
		return num;
	}

	private bool IsClickable(TKey key)
	{
		if (rowClicked != null)
		{
			if (isRowClickable != null)
			{
				return isRowClickable(key);
			}
			return true;
		}
		return false;
	}

	private void OnRowClicked(ClickEvent clickEvent, TKey key)
	{
		if (IsClickable(key))
		{
			rowClicked(key);
		}
	}

	private void OnRowPointerUp(PointerUpEvent pointerUpEvent, TKey key)
	{
		if (pointerUpEvent.button == 1)
		{
			this.RowContextClicked?.Invoke(key, (VisualElement)pointerUpEvent.currentTarget, pointerUpEvent.position);
		}
	}
}
