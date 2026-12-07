using System.Text.Json;
using Unity.Netcode;

public static class ClientStopInterpreter
{
	public static bool IsSessionEnd(ConnectionPhase phase, ClientStop clientStop)
	{
		return phase switch
		{
			ConnectionPhase.Synchronizing => IsDisconnection(clientStop.Reason), 
			ConnectionPhase.Connected => true, 
			_ => false, 
		};
	}

	public static ConnectionRejection InterpretRejection(ClientStop clientStop, bool isSynchronizing)
	{
		ConnectionRejection connectionRejection;
		try
		{
			connectionRejection = JsonSerializer.Deserialize<ConnectionRejection>(clientStop.Reason);
		}
		catch
		{
			connectionRejection = new ConnectionRejection
			{
				code = GetTransportRejectionCode(clientStop, isSynchronizing)
			};
		}
		connectionRejection.disconnectEvent = clientStop.DisconnectEvent;
		connectionRejection.transportMessage = clientStop.TransportMessage;
		return connectionRejection;
	}

	public static Disconnection InterpretDisconnection(ClientStop clientStop)
	{
		try
		{
			return JsonSerializer.Deserialize<Disconnection>(clientStop.Reason);
		}
		catch
		{
			if (!clientStop.DisconnectEvent.HasValue)
			{
				return new Disconnection
				{
					code = DisconnectionCode.Disconnected
				};
			}
			return new Disconnection
			{
				code = DisconnectionCode.ConnectionLost
			};
		}
	}

	private static bool IsDisconnection(string reason)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(reason);
			JsonElement value;
			return jsonDocument.RootElement.TryGetProperty("disconnectionCode", out value);
		}
		catch
		{
			return false;
		}
	}

	private static ConnectionRejectionCode GetTransportRejectionCode(ClientStop clientStop, bool isSynchronizing)
	{
		if (!clientStop.DisconnectEvent.HasValue)
		{
			if (!clientStop.IsDisconnectRequested)
			{
				return ConnectionRejectionCode.ApprovalTimedOut;
			}
			return ConnectionRejectionCode.Cancelled;
		}
		switch (clientStop.DisconnectEvent.Value)
		{
		case NetworkTransport.DisconnectEvents.MaxConnectionAttempts:
			return ConnectionRejectionCode.Unreachable;
		case NetworkTransport.DisconnectEvents.ProtocolTimeout:
			if (!isSynchronizing)
			{
				return ConnectionRejectionCode.ConnectionTimedOut;
			}
			return ConnectionRejectionCode.SynchronizationTimedOut;
		case NetworkTransport.DisconnectEvents.ClosedByRemote:
			return ConnectionRejectionCode.IncompatibleVersion;
		default:
			return ConnectionRejectionCode.Unknown;
		}
	}
}
