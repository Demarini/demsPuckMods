using System;
using System.Text.Json;

namespace SocketIO;

public class SocketIOConnectionOptions
{
	public const string DefaultPath = "/socket.io/";

	public TimeSpan ConnectionTimeout { get; set; } = TimeSpan.FromSeconds(5.0);

	public SocketIOTransportKind Transport { get; set; }

	public string Path { get; set; } = "/socket.io/";

	public string Namespace { get; set; } = "/";

	public bool AcceptAnyServerCertificate { get; set; }

	public JsonSerializerOptions JsonOptions { get; set; } = new JsonSerializerOptions();
}
