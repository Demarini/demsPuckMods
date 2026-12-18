using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class TapeMeshCache
{
	[AutoStaticsCleanup]
	private static Dictionary<(TapePlacement Placement, TapeWinding Winding, TapePattern Pattern), TapeMesh> meshes = new Dictionary<(TapePlacement, TapeWinding, TapePattern), TapeMesh>();

	[AutoStaticsCleanup]
	private static Dictionary<TapePlacement, MeshSleeve> sleeves = new Dictionary<TapePlacement, MeshSleeve>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		meshes = new Dictionary<(TapePlacement, TapeWinding, TapePattern), TapeMesh>();
		sleeves = new Dictionary<TapePlacement, MeshSleeve>();
	}, "TapeMeshCache");

	public static TapeMesh Get(TapePlacement placement, TapeWinding winding, TapePattern pattern)
	{
		if (meshes.TryGetValue((placement, winding, pattern), out var value) && (bool)value.Mesh)
		{
			return value;
		}
		if (!TryGetSleeve(placement, out var sleeve))
		{
			return null;
		}
		value = new TapeMeshBuilder(sleeve, pattern.Layers, winding).Build();
		meshes[(placement, winding, pattern)] = value;
		return value;
	}

	public static void Clear()
	{
		foreach (TapeMesh value in meshes.Values)
		{
			ObjectUtils.DestroyOwned(value.Mesh);
		}
		meshes.Clear();
		sleeves.Clear();
	}

	private static bool TryGetSleeve(TapePlacement placement, out MeshSleeve sleeve)
	{
		if (sleeves.TryGetValue(placement, out sleeve))
		{
			return true;
		}
		if (!MeshSleeve.TryCreate(placement.Target, placement.TargetMatrix, placement.Path, out sleeve))
		{
			return false;
		}
		sleeves[placement] = sleeve;
		return true;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		meshes = new Dictionary<(TapePlacement, TapeWinding, TapePattern), TapeMesh>();
		sleeves = new Dictionary<TapePlacement, MeshSleeve>();
	}
}
