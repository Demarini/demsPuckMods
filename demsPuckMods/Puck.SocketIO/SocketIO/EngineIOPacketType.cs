namespace SocketIO;

internal enum EngineIOPacketType
{
	Open,
	Close,
	Ping,
	Pong,
	Message,
	Upgrade,
	Noop
}
