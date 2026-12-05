using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class IndexedElementList<TRow>(VisualElement container, Func<int, TRow> create, Func<TRow, VisualElement> getRoot, Action<int, TRow> update = null, Action<int, TRow> dispose = null) : KeyedElementList<int, TRow>(container, create, getRoot, update, dispose, false, (IEqualityComparer<int>)null)
{
	private readonly List<int> indices = new List<int>();

	public void Reconcile(int count)
	{
		for (int i = indices.Count; i < count; i++)
		{
			indices.Add(i);
		}
		if (indices.Count > count)
		{
			indices.RemoveRange(count, indices.Count - count);
		}
		Reconcile(indices);
	}
}
