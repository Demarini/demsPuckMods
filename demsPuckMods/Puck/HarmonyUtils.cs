using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

public static class HarmonyUtils
{
	public static int UnpatchAssembly(Assembly assembly)
	{
		int num = 0;
		foreach (MethodBase item in Harmony.GetAllPatchedMethods().ToList())
		{
			foreach (Patch item2 in (from patch in GetPatches(item)
				where IsDeclaredIn(patch, assembly)
				select patch).ToList())
			{
				new Harmony(item2.owner).Unpatch(item, item2.PatchMethod);
				num++;
			}
		}
		return num;
	}

	private static IEnumerable<Patch> GetPatches(MethodBase original)
	{
		Patches patchInfo = Harmony.GetPatchInfo(original);
		if (patchInfo == null)
		{
			return Enumerable.Empty<Patch>();
		}
		return patchInfo.Prefixes.Concat(patchInfo.Postfixes).Concat(patchInfo.Transpilers).Concat(patchInfo.Finalizers)
			.Concat(patchInfo.ILManipulators);
	}

	private static bool IsDeclaredIn(Patch patch, Assembly assembly)
	{
		return patch.PatchMethod?.DeclaringType?.Assembly == assembly;
	}
}
