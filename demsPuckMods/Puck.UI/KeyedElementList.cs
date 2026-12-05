using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class KeyedElementList<TKey, TRow>
{
	private readonly VisualElement container;

	private readonly Func<TKey, TRow> create;

	private readonly Func<TRow, VisualElement> getRoot;

	private readonly Action<TKey, TRow> update;

	private readonly Action<TKey, TRow> dispose;

	private readonly bool insertAtBack;

	private readonly Dictionary<TKey, TRow> rows;

	private readonly Dictionary<VisualElement, TKey> keysByRoot = new Dictionary<VisualElement, TKey>();

	private readonly HashSet<TKey> reconciledKeys;

	private readonly List<TKey> staleKeys = new List<TKey>();

	private readonly List<VisualElement> orderedRoots = new List<VisualElement>();

	private readonly List<int> rootSlots = new List<int>();

	private readonly Dictionary<VisualElement, int> targetSlots = new Dictionary<VisualElement, int>();

	private readonly Comparison<VisualElement> compareRoots;

	private readonly Comparison<VisualElement> compareTargetSlots;

	private Comparison<TKey> keyComparison;

	public int Count => rows.Count;

	public IReadOnlyDictionary<TKey, TRow> Rows => rows;

	public KeyedElementList(VisualElement container, Func<TKey, TRow> create, Func<TRow, VisualElement> getRoot, Action<TKey, TRow> update = null, Action<TKey, TRow> dispose = null, bool insertAtBack = false, IEqualityComparer<TKey> keyComparer = null)
	{
		rows = new Dictionary<TKey, TRow>(keyComparer);
		reconciledKeys = new HashSet<TKey>(keyComparer);
		this.container = container;
		this.create = create;
		this.getRoot = getRoot;
		this.update = update;
		this.dispose = dispose;
		this.insertAtBack = insertAtBack;
		compareRoots = CompareRoots;
		compareTargetSlots = CompareTargetSlots;
	}

	public Dictionary<TKey, TRow>.Enumerator GetEnumerator()
	{
		return rows.GetEnumerator();
	}

	public bool TryGet(TKey key, out TRow row)
	{
		return rows.TryGetValue(key, out row);
	}

	public void Add(TKey key)
	{
		if (!IsMissing(key) && !rows.ContainsKey(key))
		{
			TRow val = create(key);
			VisualElement visualElement = getRoot(val);
			rows.Add(key, val);
			keysByRoot.Add(visualElement, key);
			if (insertAtBack)
			{
				container.Insert(0, visualElement);
			}
			else
			{
				container.Add(visualElement);
			}
			update?.Invoke(key, val);
		}
	}

	public void Update(TKey key)
	{
		if (rows.TryGetValue(key, out var value))
		{
			update?.Invoke(key, value);
		}
	}

	public void Remove(TKey key)
	{
		if (rows.TryGetValue(key, out var value))
		{
			dispose?.Invoke(key, value);
			VisualElement visualElement = getRoot(value);
			rows.Remove(key);
			keysByRoot.Remove(visualElement);
			visualElement.RemoveFromHierarchy();
		}
	}

	public void Clear()
	{
		staleKeys.Clear();
		staleKeys.AddRange(rows.Keys);
		RemoveStaleKeys();
	}

	public void Reconcile(IReadOnlyList<TKey> keys)
	{
		reconciledKeys.Clear();
		for (int i = 0; i < keys.Count; i++)
		{
			TKey val = keys[i];
			if (!IsMissing(val))
			{
				reconciledKeys.Add(val);
				if (rows.ContainsKey(val))
				{
					Update(val);
				}
				else
				{
					Add(val);
				}
			}
		}
		staleKeys.Clear();
		foreach (TKey key in rows.Keys)
		{
			if (!reconciledKeys.Contains(key))
			{
				staleKeys.Add(key);
			}
		}
		RemoveStaleKeys();
	}

	public void Sort(Comparison<TKey> comparison)
	{
		keyComparison = comparison;
		CollectRootsInContainerOrder();
		if (!AreRootsSorted())
		{
			orderedRoots.Sort(compareRoots);
			PlaceRootsInTheirSlots();
		}
	}

	private void CollectRootsInContainerOrder()
	{
		orderedRoots.Clear();
		rootSlots.Clear();
		for (int i = 0; i < container.hierarchy.childCount; i++)
		{
			VisualElement visualElement = container.hierarchy[i];
			if (keysByRoot.ContainsKey(visualElement))
			{
				orderedRoots.Add(visualElement);
				rootSlots.Add(i);
			}
		}
	}

	private bool AreRootsSorted()
	{
		for (int i = 1; i < orderedRoots.Count; i++)
		{
			if (CompareRoots(orderedRoots[i - 1], orderedRoots[i]) > 0)
			{
				return false;
			}
		}
		return true;
	}

	private void PlaceRootsInTheirSlots()
	{
		targetSlots.Clear();
		for (int i = 0; i < container.hierarchy.childCount; i++)
		{
			targetSlots[container.hierarchy[i]] = i;
		}
		for (int j = 0; j < orderedRoots.Count; j++)
		{
			targetSlots[orderedRoots[j]] = rootSlots[j];
		}
		container.hierarchy.Sort(compareTargetSlots);
	}

	private void RemoveStaleKeys()
	{
		for (int i = 0; i < staleKeys.Count; i++)
		{
			Remove(staleKeys[i]);
		}
		staleKeys.Clear();
	}

	private int CompareRoots(VisualElement a, VisualElement b)
	{
		return keyComparison(keysByRoot[a], keysByRoot[b]);
	}

	private int CompareTargetSlots(VisualElement a, VisualElement b)
	{
		return targetSlots[a].CompareTo(targetSlots[b]);
	}

	private static bool IsMissing(TKey key)
	{
		if (!(key is UnityEngine.Object obj))
		{
			return key == null;
		}
		return !obj;
	}
}
public class KeyedElementList<TKey> : KeyedElementList<TKey, VisualElement>
{
	public KeyedElementList(VisualElement container, Func<TKey, VisualElement> create, Action<TKey, VisualElement> update = null, Action<TKey, VisualElement> dispose = null, bool insertAtBack = false, IEqualityComparer<TKey> keyComparer = null)
		: base(container, create, (Func<VisualElement, VisualElement>)((VisualElement row) => row), update, dispose, insertAtBack, keyComparer)
	{
	}
}
