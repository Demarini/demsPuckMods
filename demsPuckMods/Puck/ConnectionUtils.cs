public static class ConnectionUtils
{
	public static string GetConnectionRejectionMessage(ConnectionRejectionCode code, string message = null)
	{
		if (!string.IsNullOrEmpty(message))
		{
			return message;
		}
		return code switch
		{
			ConnectionRejectionCode.ServerFull => "Server full", 
			ConnectionRejectionCode.KickCooldown => "Timed out", 
			ConnectionRejectionCode.Banned => "Banned", 
			ConnectionRejectionCode.NotWhitelisted => "Not whitelisted", 
			ConnectionRejectionCode.MissingPassword => "Missing password", 
			ConnectionRejectionCode.InvalidPassword => "Invalid password", 
			ConnectionRejectionCode.MissingMods => "Missing mods", 
			ConnectionRejectionCode.ServerStarting => "Server is still starting...", 
			ConnectionRejectionCode.ConnectionTimedOut => "Connection timed out", 
			ConnectionRejectionCode.ApprovalTimedOut => "Server did not respond to the connection request", 
			ConnectionRejectionCode.SynchronizationTimedOut => "Your game did not finish loading in time", 
			ConnectionRejectionCode.IncompatibleVersion => "Server refused the connection, your game version may not match", 
			ConnectionRejectionCode.Cancelled => "Connection cancelled", 
			_ => "Server unreachable", 
		};
	}

	public static string GetDisconnectionMessage(DisconnectionCode code, string message = null)
	{
		if (!string.IsNullOrEmpty(message))
		{
			return message;
		}
		return code switch
		{
			DisconnectionCode.Disconnected => "Disconnected", 
			DisconnectionCode.Kicked => "Kicked", 
			DisconnectionCode.Banned => "Banned", 
			_ => "Connection lost", 
		};
	}

	public static EndPoint GetHostLoopbackEndPoint()
	{
		return new EndPoint("127.0.0.1", GlobalStateManager.Server.Port);
	}

	public static bool IsConnectedToLineupServer()
	{
		return IsLineupServer(GlobalStateManager.ConnectionState.Connection?.EndPoint);
	}

	public static bool IsLineupServer(EndPoint endPoint)
	{
		EndPoint endPoint2 = GlobalStateManager.PlayerState.LineupServerData?.endPoint;
		if (endPoint != null)
		{
			return endPoint == endPoint2;
		}
		return false;
	}
}
