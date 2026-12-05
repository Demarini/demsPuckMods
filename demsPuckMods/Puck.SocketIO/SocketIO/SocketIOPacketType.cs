namespace SocketIO;

internal enum SocketIOPacketType
{
	Connect,
	Disconnect,
	Event,
	Ack,
	ConnectError,
	BinaryEvent,
	BinaryAck
}
