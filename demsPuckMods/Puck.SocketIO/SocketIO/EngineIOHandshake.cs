using System;
using System.Text.Json;

namespace SocketIO;

internal readonly struct EngineIOHandshake
{
	private static readonly TimeSpan DefaultPingInterval = TimeSpan.FromMilliseconds(25000.0);

	private static readonly TimeSpan DefaultPingTimeout = TimeSpan.FromMilliseconds(20000.0);

	public readonly string SessionId;

	public readonly TimeSpan PingInterval;

	public readonly TimeSpan PingTimeout;

	public TimeSpan PingDeadline => PingInterval + PingTimeout;

	private EngineIOHandshake(string sessionId, TimeSpan pingInterval, TimeSpan pingTimeout)
	{
		SessionId = sessionId;
		PingInterval = pingInterval;
		PingTimeout = pingTimeout;
	}

	public static EngineIOHandshake Parse(string json)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		JsonElement rootElement = jsonDocument.RootElement;
		return new EngineIOHandshake(rootElement.GetProperty("sid").GetString(), ReadMilliseconds(rootElement, "pingInterval", DefaultPingInterval), ReadMilliseconds(rootElement, "pingTimeout", DefaultPingTimeout));
	}

	private static TimeSpan ReadMilliseconds(JsonElement root, string name, TimeSpan fallback)
	{
		if (!root.TryGetProperty(name, out var value) || !value.TryGetDouble(out var value2))
		{
			return fallback;
		}
		return TimeSpan.FromMilliseconds(value2);
	}
}
