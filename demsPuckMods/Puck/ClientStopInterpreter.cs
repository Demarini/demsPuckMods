using System;
using System.Text.Json;
using Unity.Netcode;

// Token: 0x020001D2 RID: 466
public static class ClientStopInterpreter
{
	// Token: 0x06000DCA RID: 3530 RVA: 0x0001E5D0 File Offset: 0x0001C7D0
	public static bool IsSessionEnd(ConnectionPhase phase, ClientStop clientStop)
	{
		return phase == ConnectionPhase.Connected || (phase == ConnectionPhase.Synchronizing && ClientStopInterpreter.IsDisconnection(clientStop.Reason));
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x0001E5EC File Offset: 0x0001C7EC
	public static ConnectionRejection InterpretRejection(ClientStop clientStop, bool isSynchronizing)
	{
		ConnectionRejection connectionRejection;
		try
		{
			connectionRejection = JsonSerializer.Deserialize<ConnectionRejection>(clientStop.Reason, null);
		}
		catch
		{
			connectionRejection = new ConnectionRejection
			{
				code = ClientStopInterpreter.GetTransportRejectionCode(clientStop, isSynchronizing)
			};
		}
		connectionRejection.disconnectEvent = clientStop.DisconnectEvent;
		connectionRejection.transportMessage = clientStop.TransportMessage;
		return connectionRejection;
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x0001E64C File Offset: 0x0001C84C
	public static Disconnection InterpretDisconnection(ClientStop clientStop)
	{
		Disconnection result;
		try
		{
			result = JsonSerializer.Deserialize<Disconnection>(clientStop.Reason, null);
		}
		catch
		{
			if (clientStop.DisconnectEvent == null)
			{
				result = new Disconnection
				{
					code = DisconnectionCode.Disconnected
				};
			}
			else
			{
				result = new Disconnection
				{
					code = DisconnectionCode.ConnectionLost
				};
			}
		}
		return result;
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0001E6AC File Offset: 0x0001C8AC
	private static bool IsDisconnection(string reason)
	{
		bool result;
		try
		{
			using (JsonDocument jsonDocument = JsonDocument.Parse(reason, default(JsonDocumentOptions)))
			{
				JsonElement jsonElement;
				result = jsonDocument.RootElement.TryGetProperty("disconnectionCode", out jsonElement);
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x0001E710 File Offset: 0x0001C910
	private static ConnectionRejectionCode GetTransportRejectionCode(ClientStop clientStop, bool isSynchronizing)
	{
		if (clientStop.DisconnectEvent == null)
		{
			if (!clientStop.IsDisconnectRequested)
			{
				return ConnectionRejectionCode.ApprovalTimedOut;
			}
			return ConnectionRejectionCode.Cancelled;
		}
		else
		{
			switch (clientStop.DisconnectEvent.Value)
			{
			case NetworkTransport.DisconnectEvents.ProtocolTimeout:
				if (!isSynchronizing)
				{
					return ConnectionRejectionCode.ConnectionTimedOut;
				}
				return ConnectionRejectionCode.SynchronizationTimedOut;
			case NetworkTransport.DisconnectEvents.MaxConnectionAttempts:
				return ConnectionRejectionCode.Unreachable;
			case NetworkTransport.DisconnectEvents.ClosedByRemote:
				return ConnectionRejectionCode.IncompatibleVersion;
			default:
				return ConnectionRejectionCode.Unknown;
			}
		}
	}
}
