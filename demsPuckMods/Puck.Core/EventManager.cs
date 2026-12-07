using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;

public static class EventManager
{
	private static class Channel<T>
	{
		[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
		internal static Action<T>[] Listeners;

		internal static readonly EventScope Scope;

		static Channel()
		{
			Listeners = Array.Empty<Action<T>>();
			Scope = EventScopes.Of(typeof(T));
			channelClearers.Add(delegate
			{
				Listeners = Array.Empty<Action<T>>();
			});
		}
	}

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("EventManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly List<Action> channelClearers = new List<Action>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static int ListenerCount { get; private set; }

	public static void Initialize()
	{
	}

	public static void Dispose()
	{
		for (int i = 0; i < channelClearers.Count; i++)
		{
			channelClearers[i]();
		}
		ListenerCount = 0;
	}

	public static void Subscribe<T>(Action<T> listener)
	{
		Action<T>[] listeners = Channel<T>.Listeners;
		Action<T>[] array = new Action<T>[listeners.Length + 1];
		Array.Copy(listeners, array, listeners.Length);
		array[listeners.Length] = listener;
		Channel<T>.Listeners = array;
		ListenerCount++;
	}

	public static void Unsubscribe<T>(Action<T> listener)
	{
		Action<T>[] listeners = Channel<T>.Listeners;
		int num = Array.IndexOf(listeners, listener);
		if (num >= 0)
		{
			Action<T>[] array = new Action<T>[listeners.Length - 1];
			Array.Copy(listeners, array, num);
			Array.Copy(listeners, num + 1, array, num, listeners.Length - num - 1);
			Channel<T>.Listeners = array;
			ListenerCount--;
		}
	}

	public static bool HasListeners<T>()
	{
		return Channel<T>.Listeners.Length != 0;
	}

	public static void Trigger<T>() where T : struct
	{
		Trigger(default(T));
	}

	public static void Trigger<T>(T message)
	{
		Action<T>[] listeners = Channel<T>.Listeners;
		for (int i = 0; i < listeners.Length; i++)
		{
			InvokeIsolated(listeners[i], message);
		}
	}

	private static void InvokeIsolated<T>(Action<T> listener, T message)
	{
		try
		{
			listener(message);
		}
		catch (Exception exception)
		{
			Logger.Exception("Listener for event " + typeof(T).Name + " threw an exception", exception);
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG")]
	private static void WarnIfScopeContradicted<T>()
	{
		EventScope scope = Channel<T>.Scope;
		if (IsScopeContradicted(scope))
		{
			Logger.Warning($"{scope} event {typeof(T).Name} triggered in a process that is not a {scope}");
		}
	}

	private static bool IsScopeContradicted(EventScope scope)
	{
		if (scope != EventScope.Server && scope != EventScope.Client)
		{
			return false;
		}
		NetworkManager singleton = NetworkManager.Singleton;
		if (!singleton || !singleton.IsListening)
		{
			return false;
		}
		if (scope != EventScope.Server)
		{
			return !singleton.IsClient;
		}
		return !singleton.IsServer;
	}
}
