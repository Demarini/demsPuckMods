using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class UIHighlightMap
{
	private const string HighlightedClassName = "highlighted";

	private const string DimmedClassName = "highlightDimmed";

	private const int FlashCount = 3;

	private readonly Dictionary<UIHighlight, VisualElement[]> elementsByHighlight = new Dictionary<UIHighlight, VisualElement[]>();

	private readonly Dictionary<VisualElement, IVisualElementScheduledItem> flashesByElement = new Dictionary<VisualElement, IVisualElementScheduledItem>();

	public void Add(UIHighlight highlight, params VisualElement[] elements)
	{
		elementsByHighlight[highlight] = elements;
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
					visualElement.EnableInClassList("highlighted", flag);
					if (flag)
					{
						Flash(visualElement);
					}
					else
					{
						StopFlash(visualElement);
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
		foreach (VisualElement[] value in elementsByHighlight.Values)
		{
			foreach (VisualElement visualElement in value)
			{
				StopFlash(visualElement);
				visualElement.RemoveFromClassList("highlighted");
			}
		}
	}

	private void Flash(VisualElement element)
	{
		StopFlash(element);
		int remainingToggles = 6;
		IVisualElementScheduledItem flash = null;
		flash = element.schedule.Execute((Action)delegate
		{
			element.ToggleInClassList("highlightDimmed");
			remainingToggles--;
			if (remainingToggles <= 0)
			{
				flash.Pause();
				flashesByElement.Remove(element);
			}
		}).StartingIn(200L).Every(200L);
		flashesByElement[element] = flash;
	}

	private void StopFlash(VisualElement element)
	{
		if (flashesByElement.TryGetValue(element, out var value))
		{
			value.Pause();
		}
		flashesByElement.Remove(element);
		element.RemoveFromClassList("highlightDimmed");
	}
}
