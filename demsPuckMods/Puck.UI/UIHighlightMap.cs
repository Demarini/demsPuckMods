using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class UIHighlightMap
{
	private const string HighlightedClassName = "highlighted";

	private const string RingName = "HighlightRing";

	private const string RingClassName = "highlightRing";

	private const string LitClassName = "highlightRingLit";

	private const string DimmedClassName = "highlightRingDimmed";

	private const int FlashCount = 3;

	private readonly Dictionary<UIHighlight, VisualElement[]> elementsByHighlight = new Dictionary<UIHighlight, VisualElement[]>();

	private readonly Dictionary<VisualElement, VisualElement> ringsByElement = new Dictionary<VisualElement, VisualElement>();

	private readonly Dictionary<VisualElement, IVisualElementScheduledItem> flashesByRing = new Dictionary<VisualElement, IVisualElementScheduledItem>();

	public void Add(UIHighlight highlight, params VisualElement[] elements)
	{
		elementsByHighlight[highlight] = elements;
		foreach (VisualElement visualElement in elements)
		{
			if (!ringsByElement.ContainsKey(visualElement))
			{
				ringsByElement[visualElement] = CreateRing(visualElement);
			}
		}
	}

	public void Paint()
	{
		foreach (KeyValuePair<UIHighlight, VisualElement[]> item in elementsByHighlight)
		{
			bool flag = UIHighlightManager.IsHighlighted(item.Key);
			VisualElement[] value = item.Value;
			foreach (VisualElement visualElement in value)
			{
				if (visualElement.ClassListContains("highlighted") != flag)
				{
					VisualElement visualElement2 = ringsByElement[visualElement];
					visualElement.EnableInClassList("highlighted", flag);
					visualElement2.EnableInClassList("highlightRingLit", flag);
					if (flag)
					{
						visualElement2.BringToFront();
						Flash(visualElement2);
					}
					else
					{
						StopFlash(visualElement2);
					}
				}
			}
		}
	}

	public bool TryGetFirstHighlighted(VisualElement container, out VisualElement first)
	{
		foreach (KeyValuePair<UIHighlight, VisualElement[]> item in elementsByHighlight)
		{
			if (!UIHighlightManager.IsHighlighted(item.Key))
			{
				continue;
			}
			VisualElement[] value = item.Value;
			foreach (VisualElement visualElement in value)
			{
				if (container.Contains(visualElement))
				{
					first = visualElement;
					return true;
				}
			}
		}
		first = null;
		return false;
	}

	public void Clear()
	{
		foreach (KeyValuePair<VisualElement, VisualElement> item in ringsByElement)
		{
			StopFlash(item.Value);
			item.Value.RemoveFromClassList("highlightRingLit");
			item.Key.RemoveFromClassList("highlighted");
		}
	}

	private static VisualElement CreateRing(VisualElement element)
	{
		VisualElement visualElement = new VisualElement
		{
			name = "HighlightRing",
			pickingMode = PickingMode.Ignore
		};
		visualElement.AddToClassList("highlightRing");
		visualElement.AddToClassList("layer");
		visualElement.style.position = Position.Absolute;
		visualElement.style.left = 0f;
		visualElement.style.right = 0f;
		visualElement.style.top = 0f;
		visualElement.style.bottom = 0f;
		visualElement.style.marginLeft = 0f;
		visualElement.style.marginRight = 0f;
		visualElement.style.marginTop = 0f;
		visualElement.style.marginBottom = 0f;
		element.hierarchy.Add(visualElement);
		return visualElement;
	}

	private void Flash(VisualElement ring)
	{
		StopFlash(ring);
		int remainingToggles = 6;
		IVisualElementScheduledItem flash = null;
		flash = ring.schedule.Execute((Action)delegate
		{
			ring.ToggleInClassList("highlightRingDimmed");
			remainingToggles--;
			if (remainingToggles <= 0)
			{
				flash.Pause();
				flashesByRing.Remove(ring);
			}
		}).StartingIn(200L).Every(200L);
		flashesByRing[ring] = flash;
	}

	private void StopFlash(VisualElement ring)
	{
		if (flashesByRing.TryGetValue(ring, out var value))
		{
			value.Pause();
		}
		flashesByRing.Remove(ring);
		ring.RemoveFromClassList("highlightRingDimmed");
	}
}
