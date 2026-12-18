using System;
using System.Reflection;
using HarmonyLib;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class UnityTransportReceiveHarmonyPatch
{
	private const string ReceiveMessagesMethod = "ReceiveMessages";

	private const string ReliablePipelineField = "m_ReliableSequencedPipeline";

	private const string InvokeOnTransportEventMethod = "InvokeOnTransportEvent";

	private const int InitialBufferSize = 1500;

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("UnityTransportReceiveHarmonyPatch");

	[NoAutoStaticsCleanup]
	private static readonly Harmony harmony = new Harmony("Puck.UnityTransportReceive");

	[NoAutoStaticsCleanup]
	private static AccessTools.FieldRef<UnityTransport, NetworkPipeline> reliablePipeline;

	[NoAutoStaticsCleanup]
	private static Action<NetworkTransport, Unity.Netcode.NetworkEvent, ulong, ArraySegment<byte>, float> invokeOnTransportEvent;

	[NoAutoStaticsCleanup]
	private static byte[] buffer = new byte[1500];

	public static void Patch()
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(UnityTransport), "ReceiveMessages");
		MethodInfo methodInfo2 = AccessTools.Method(typeof(NetworkTransport), "InvokeOnTransportEvent");
		FieldInfo fieldInfo = AccessTools.Field(typeof(UnityTransport), "m_ReliableSequencedPipeline");
		if (methodInfo == null || methodInfo2 == null || fieldInfo == null)
		{
			Logger.Error("Could not find UnityTransport.ReceiveMessages, InvokeOnTransportEvent or m_ReliableSequencedPipeline, unreliable packets allocate as before");
			return;
		}
		Logger.Info("Applying patches");
		try
		{
			reliablePipeline = AccessTools.FieldRefAccess<UnityTransport, NetworkPipeline>(fieldInfo);
			invokeOnTransportEvent = AccessTools.MethodDelegate<Action<NetworkTransport, Unity.Netcode.NetworkEvent, ulong, ArraySegment<byte>, float>>(methodInfo2);
			harmony.Patch(methodInfo, new HarmonyMethod(typeof(UnityTransportReceiveHarmonyPatch), "Prefix"));
		}
		catch (Exception exception)
		{
			Logger.Exception("Could not patch UnityTransport.ReceiveMessages, unreliable packets allocate as before", exception);
		}
	}

	public static void Unpatch()
	{
		Logger.Info("Removing patches");
		harmony.UnpatchSelf();
	}

	private static bool Prefix(UnityTransport __instance, ulong clientId, NetworkPipeline pipeline, DataStreamReader dataReader)
	{
		if (pipeline == reliablePipeline(__instance))
		{
			return true;
		}
		ReceiveUnreliableMessages(__instance, clientId, dataReader);
		return false;
	}

	private static void ReceiveUnreliableMessages(UnityTransport transport, ulong clientId, DataStreamReader dataReader)
	{
		int length = dataReader.Length;
		if (buffer.Length < length)
		{
			buffer = new byte[Math.Max(length, buffer.Length * 2)];
		}
		dataReader.ReadBytes(new Span<byte>(buffer, 0, length));
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num;
		for (int i = 0; length - i >= 4; i += 4 + num)
		{
			num = BitConverter.ToInt32(buffer, i);
			if (length - i - 4 >= num)
			{
				invokeOnTransportEvent(transport, Unity.Netcode.NetworkEvent.Data, clientId, new ArraySegment<byte>(buffer, i + 4, num), realtimeSinceStartup);
				continue;
			}
			break;
		}
	}
}
