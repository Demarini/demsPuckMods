using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class MainThreadDispatcher
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MainThreadDispatcher");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly ConcurrentQueue<Action> executionQueue = new ConcurrentQueue<Action>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		executionQueue.Clear();
	}, "MainThreadDispatcher");

	public static void Enqueue(Action action)
	{
		executionQueue.Enqueue(action);
	}

	public static void Pump()
	{
		if (executionQueue.IsEmpty)
		{
			return;
		}
		int count = executionQueue.Count;
		for (int i = 0; i < count; i++)
		{
			if (!executionQueue.TryDequeue(out var result))
			{
				break;
			}
			Invoke(result);
		}
	}

	private static void Invoke(Action action)
	{
		try
		{
			action();
		}
		catch (Exception exception)
		{
			Logger.Exception("Main thread action threw an exception", exception);
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		executionQueue.Clear();
	}
}
