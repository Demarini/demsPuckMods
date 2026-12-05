using System;
using System.Reflection;
using HarmonyLib;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.InputSystem.LowLevel;

// Token: 0x020002A5 RID: 677
public static class MousePollingRateHarmonyPatch
{
	// Token: 0x060015EB RID: 5611 RVA: 0x00035490 File Offset: 0x00033690
	public static void Patch()
	{
		MethodInfo methodInfo = AccessTools.Method("UnityEngine.InputSystem.InputManager:OnUpdate", null, null);
		if (methodInfo == null)
		{
			MousePollingRateHarmonyPatch.Logger.Error("Could not find UnityEngine.InputSystem.InputManager:OnUpdate, the mouse polling rate is not measured");
			return;
		}
		MousePollingRateHarmonyPatch.Logger.Info("Applying patches");
		try
		{
			MousePollingRateHarmonyPatch.harmony.Patch(methodInfo, new HarmonyMethod(typeof(MousePollingRateHarmonyPatch), "Prefix", null), null, null, null, null);
		}
		catch (Exception exception)
		{
			MousePollingRateHarmonyPatch.Logger.Exception("Could not patch UnityEngine.InputSystem.InputManager:OnUpdate, the mouse polling rate is not measured", exception);
		}
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x0003551C File Offset: 0x0003371C
	public static void Unpatch()
	{
		MousePollingRateHarmonyPatch.Logger.Info("Removing patches");
		MousePollingRateHarmonyPatch.harmony.UnpatchSelf();
	}

	// Token: 0x060015ED RID: 5613 RVA: 0x00035537 File Offset: 0x00033737
	private static void Prefix(ref InputEventBuffer eventBuffer)
	{
		MousePollingRateMonitor.MeasurePollingRate(eventBuffer);
	}

	// Token: 0x04000814 RID: 2068
	private const string InputUpdateMethod = "UnityEngine.InputSystem.InputManager:OnUpdate";

	// Token: 0x04000815 RID: 2069
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MousePollingRateHarmonyPatch");

	// Token: 0x04000816 RID: 2070
	[NoAutoStaticsCleanup]
	private static readonly Harmony harmony = new Harmony("Puck.MousePollingRate");
}
