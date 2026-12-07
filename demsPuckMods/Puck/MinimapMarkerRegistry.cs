using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class MinimapMarkerRegistry
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<MinimapMarker> markers = new List<MinimapMarker>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		markers.Clear();
	}, "MinimapMarkerRegistry");

	public static void Add(MinimapMarker marker)
	{
		markers.Add(marker);
	}

	public static void Remove(MinimapMarker marker)
	{
		markers.Remove(marker);
	}

	public static IReadOnlyList<MinimapMarker> GetMarkers()
	{
		return markers;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		markers.Clear();
	}
}
