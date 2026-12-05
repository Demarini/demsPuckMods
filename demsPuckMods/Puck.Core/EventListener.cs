using System;
using System.Collections.Generic;

public sealed class EventListener : IDisposable
{
	private readonly List<Action> unsubscribers = new List<Action>();

	public void Subscribe<T>(Action<T> listener)
	{
		EventManager.Subscribe(listener);
		unsubscribers.Add(delegate
		{
			EventManager.Unsubscribe(listener);
		});
	}

	public void Dispose()
	{
		for (int i = 0; i < unsubscribers.Count; i++)
		{
			unsubscribers[i]();
		}
		unsubscribers.Clear();
	}
}
