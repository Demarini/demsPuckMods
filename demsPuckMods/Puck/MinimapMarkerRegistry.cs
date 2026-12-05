using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020002D3 RID: 723
public static class MinimapMarkerRegistry
{
	// Token: 0x0600178D RID: 6029 RVA: 0x00039FFE File Offset: 0x000381FE
	public static void Add(MinimapMarker marker)
	{
		MinimapMarkerRegistry.markers.Add(marker);
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x0003A00B File Offset: 0x0003820B
	public static void Remove(MinimapMarker marker)
	{
		MinimapMarkerRegistry.markers.Remove(marker);
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x0003A019 File Offset: 0x00038219
	public static IReadOnlyList<MinimapMarker> GetMarkers()
	{
		return MinimapMarkerRegistry.markers;
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x0003A020 File Offset: 0x00038220
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		MinimapMarkerRegistry.markers.Clear();
	}

	// Token: 0x040008D6 RID: 2262
	[AutoStaticsCleanup]
	private static readonly List<MinimapMarker> markers = new List<MinimapMarker>();

	// Token: 0x040008D7 RID: 2263
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(MinimapMarkerRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "MinimapMarkerRegistry");
}
