namespace SocketIO;

public static class SocketIODisconnectReason
{
	public const string ClientDisconnect = "io client disconnect";

	public const string ServerDisconnect = "io server disconnect";

	public const string TransportClose = "transport close";

	public const string PingTimeout = "ping timeout";
}
