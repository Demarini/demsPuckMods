using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class SynchronizedAudioRegistry
{
	private const int NetworkBehaviourIdBitCount = 16;

	[AutoStaticsCleanup]
	private static readonly Dictionary<ulong, SynchronizedAudio> synchronizedAudiosByKey = new Dictionary<ulong, SynchronizedAudio>();

	[AutoStaticsCleanup]
	private static readonly List<SynchronizedAudio> synchronizedAudios = new List<SynchronizedAudio>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		synchronizedAudiosByKey.Clear();
		synchronizedAudios.Clear();
	}, "SynchronizedAudioRegistry");

	public static IReadOnlyList<SynchronizedAudio> SynchronizedAudios => synchronizedAudios;

	public static void Add(SynchronizedAudio synchronizedAudio)
	{
		ulong key = GetKey(synchronizedAudio.NetworkObjectId, synchronizedAudio.NetworkBehaviourId);
		if (!synchronizedAudiosByKey.ContainsKey(key))
		{
			synchronizedAudiosByKey[key] = synchronizedAudio;
			synchronizedAudios.Add(synchronizedAudio);
		}
	}

	public static void Remove(SynchronizedAudio synchronizedAudio)
	{
		ulong key = GetKey(synchronizedAudio.NetworkObjectId, synchronizedAudio.NetworkBehaviourId);
		if (synchronizedAudiosByKey.TryGetValue(key, out var value) && !(value != synchronizedAudio))
		{
			synchronizedAudiosByKey.Remove(key);
			synchronizedAudios.Remove(synchronizedAudio);
		}
	}

	public static bool TryGet(ulong networkObjectId, ushort networkBehaviourId, out SynchronizedAudio synchronizedAudio)
	{
		return synchronizedAudiosByKey.TryGetValue(GetKey(networkObjectId, networkBehaviourId), out synchronizedAudio);
	}

	public static ulong GetKey(ulong networkObjectId, ushort networkBehaviourId)
	{
		return (networkObjectId << 16) | networkBehaviourId;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		synchronizedAudiosByKey.Clear();
		synchronizedAudios.Clear();
	}
}
