using Unity.Netcode;

public class ConnectionRejection
{
	public ConnectionRejectionCode code { get; set; }

	public string message { get; set; }

	public ConnectionRejectionData data { get; set; }

	public NetworkTransport.DisconnectEvents? disconnectEvent { get; set; }

	public string transportMessage { get; set; }
}
