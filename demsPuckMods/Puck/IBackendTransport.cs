using System;
using System.Text.Json;

public interface IBackendTransport
{
	bool IsConnected { get; }

	event Action<string> Connecting;

	event Action Connected;

	event Action<int, int> Reconnecting;

	event Action<string> Disconnected;

	event Action<InMessage> MessageReceived;

	event Action<BackendRequest, InMessage> ResponseReceived;

	void Connect();

	void Disconnect();

	void Send(BackendRequest request, JsonElement? payload);
}
