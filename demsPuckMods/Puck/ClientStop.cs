using Unity.Netcode;

public readonly record struct ClientStop(bool IsDisconnectRequested, NetworkTransport.DisconnectEvents? DisconnectEvent, string TransportMessage, string Reason);
