using System;
using System.Reflection;
using HarmonyLib;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.InputSystem.LowLevel;

public static class MousePollingRateHarmonyPatch
{
	private const string InputUpdateMethod = "UnityEngine.InputSystem.InputManager:OnUpdate";

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MousePollingRateHarmonyPatch");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Harmony harmony = new Harmony("Puck.MousePollingRate");

	public static void Patch()
	{
		MethodInfo methodInfo = AccessTools.Method("UnityEngine.InputSystem.InputManager:OnUpdate");
		if (methodInfo == null)
		{
			Logger.Error("Could not find UnityEngine.InputSystem.InputManager:OnUpdate, the mouse polling rate is not measured");
			return;
		}
		Logger.Info("Applying patches");
		try
		{
			harmony.Patch(methodInfo, new HarmonyMethod(typeof(MousePollingRateHarmonyPatch), "Prefix"));
		}
		catch (Exception exception)
		{
			Logger.Exception("Could not patch UnityEngine.InputSystem.InputManager:OnUpdate, the mouse polling rate is not measured", exception);
		}
	}

	public static void Unpatch()
	{
		Logger.Info("Removing patches");
		harmony.UnpatchSelf();
	}

	private static void Prefix(ref InputEventBuffer eventBuffer)
	{
		MousePollingRateMonitor.MeasurePollingRate(eventBuffer);
	}
}
