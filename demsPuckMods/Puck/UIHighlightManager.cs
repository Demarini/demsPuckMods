using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000023 RID: 35
public static class UIHighlightManager
{
	// Token: 0x06000137 RID: 311 RVA: 0x00004C27 File Offset: 0x00002E27
	public static void Initialize()
	{
		UIHighlightManager.eventListener.Subscribe<UIHighlightsChangeRequested>(new Action<UIHighlightsChangeRequested>(UIHighlightManager.OnUIHighlightsChangeRequested));
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00004C3F File Offset: 0x00002E3F
	public static void Dispose()
	{
		UIHighlightManager.eventListener.Dispose();
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00004C4C File Offset: 0x00002E4C
	public static bool IsHighlighted(UIHighlight highlight)
	{
		using (Dictionary<string, List<UIHighlight>>.ValueCollection.Enumerator enumerator = UIHighlightManager.highlightsBySource.Values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Contains(highlight))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00004CAC File Offset: 0x00002EAC
	public static bool TryGetFirstHighlighted(ICollection<UIHighlight> candidates, out UIHighlight first)
	{
		foreach (List<UIHighlight> list in UIHighlightManager.highlightsBySource.Values)
		{
			foreach (UIHighlight uihighlight in list)
			{
				if (candidates.Contains(uihighlight))
				{
					first = uihighlight;
					return true;
				}
			}
		}
		first = UIHighlight.PauseMenuSettingsButton;
		return false;
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00004D48 File Offset: 0x00002F48
	private static void OnUIHighlightsChangeRequested(UIHighlightsChangeRequested message)
	{
		List<UIHighlight> list = message.Highlights.Distinct<UIHighlight>().ToList<UIHighlight>();
		List<UIHighlight> first;
		if (UIHighlightManager.highlightsBySource.TryGetValue(message.Source, out first) ? first.SequenceEqual(list) : (list.Count == 0))
		{
			return;
		}
		if (list.Count == 0)
		{
			UIHighlightManager.highlightsBySource.Remove(message.Source);
		}
		else
		{
			UIHighlightManager.highlightsBySource[message.Source] = list;
		}
		EventManager.Trigger<UIHighlightsChanged>();
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00004DC4 File Offset: 0x00002FC4
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		UIHighlightManager.highlightsBySource.Clear();
	}

	// Token: 0x04000070 RID: 112
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000071 RID: 113
	[AutoStaticsCleanup]
	private static readonly Dictionary<string, List<UIHighlight>> highlightsBySource = new Dictionary<string, List<UIHighlight>>();

	// Token: 0x04000072 RID: 114
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(UIHighlightManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "UIHighlightManager");
}
