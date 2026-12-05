using System;

public static class EventScopes
{
	public static EventScope Of(Type eventType)
	{
		if (typeof(IServerEvent).IsAssignableFrom(eventType))
		{
			return EventScope.Server;
		}
		if (typeof(IClientEvent).IsAssignableFrom(eventType))
		{
			return EventScope.Client;
		}
		if (typeof(IEveryoneEvent).IsAssignableFrom(eventType))
		{
			return EventScope.Everyone;
		}
		return EventScope.Local;
	}
}
