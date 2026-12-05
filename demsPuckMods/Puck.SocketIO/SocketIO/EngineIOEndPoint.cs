using System;
using System.Globalization;

namespace SocketIO;

internal static class EngineIOEndPoint
{
	public static Uri ForWebSocket(Uri serverUri, string path)
	{
		return Build(serverUri, ToWebSocketScheme(serverUri.Scheme), path, "EIO=4&transport=websocket");
	}

	public static Uri ForPolling(Uri serverUri, string path, string sessionId)
	{
		return Build(serverUri, ToHttpScheme(serverUri.Scheme), path, "EIO=4&transport=polling&t=" + Timestamp() + SessionParameter(sessionId));
	}

	private static Uri Build(Uri serverUri, string scheme, string path, string query)
	{
		return new UriBuilder(serverUri)
		{
			Scheme = scheme,
			Path = NormalizePath(path),
			Query = query
		}.Uri;
	}

	private static string NormalizePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return "/socket.io/";
		}
		string text = (path.StartsWith("/", StringComparison.Ordinal) ? path : ("/" + path));
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			return text + "/";
		}
		return text;
	}

	private static string Timestamp()
	{
		return DateTime.UtcNow.Ticks.ToString("x", CultureInfo.InvariantCulture);
	}

	private static string SessionParameter(string sessionId)
	{
		if (!string.IsNullOrEmpty(sessionId))
		{
			return "&sid=" + Uri.EscapeDataString(sessionId);
		}
		return "";
	}

	private static string ToWebSocketScheme(string scheme)
	{
		if (string.Equals(scheme, "https", StringComparison.OrdinalIgnoreCase))
		{
			return "wss";
		}
		if (string.Equals(scheme, "http", StringComparison.OrdinalIgnoreCase))
		{
			return "ws";
		}
		return scheme;
	}

	private static string ToHttpScheme(string scheme)
	{
		if (string.Equals(scheme, "wss", StringComparison.OrdinalIgnoreCase))
		{
			return "https";
		}
		if (string.Equals(scheme, "ws", StringComparison.OrdinalIgnoreCase))
		{
			return "http";
		}
		return scheme;
	}
}
