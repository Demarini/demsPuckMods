using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class UIHighlightManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly Dictionary<string, List<UIHighlight>> highlightsBySource = new Dictionary<string, List<UIHighlight>>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		highlightsBySource.Clear();
	}, "UIHighlightManager");

	public static void Initialize()
	{
		eventListener.Subscribe<UIHighlightsChangeRequested>(OnUIHighlightsChangeRequested);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	public static bool IsHighlighted(UIHighlight highlight)
	{
		foreach (List<UIHighlight> value in highlightsBySource.Values)
		{
			if (value.Contains(highlight))
			{
				return true;
			}
		}
		return false;
	}

	public static bool TryGetFirstHighlighted(ICollection<UIHighlight> candidates, out UIHighlight first)
	{
		foreach (List<UIHighlight> value in highlightsBySource.Values)
		{
			foreach (UIHighlight item in value)
			{
				if (candidates.Contains(item))
				{
					first = item;
					return true;
				}
			}
		}
		first = UIHighlight.PauseMenuSettingsButton;
		return false;
	}

	private static void OnUIHighlightsChangeRequested(UIHighlightsChangeRequested message)
	{
		List<UIHighlight> list = message.Highlights.Distinct().ToList();
		if (!(highlightsBySource.TryGetValue(message.Source, out var value) ? value.SequenceEqual(list) : (list.Count == 0)))
		{
			if (list.Count == 0)
			{
				highlightsBySource.Remove(message.Source);
			}
			else
			{
				highlightsBySource[message.Source] = list;
			}
			EventManager.Trigger<UIHighlightsChanged>();
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		highlightsBySource.Clear();
	}
}
