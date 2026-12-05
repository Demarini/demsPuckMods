using System;

// Token: 0x020001F3 RID: 499
public static class ConnectionUtils
{
	// Token: 0x06000EEC RID: 3820 RVA: 0x00020384 File Offset: 0x0001E584
	public static string GetConnectionRejectionMessage(ConnectionRejectionCode code, string message = null)
	{
		if (!string.IsNullOrEmpty(message))
		{
			return message;
		}
		switch (code)
		{
		default:
			return "Server unreachable";
		case ConnectionRejectionCode.ServerFull:
			return "Server full";
		case ConnectionRejectionCode.KickCooldown:
			return "Timed out";
		case ConnectionRejectionCode.Banned:
			return "Banned";
		case ConnectionRejectionCode.NotWhitelisted:
			return "Not whitelisted";
		case ConnectionRejectionCode.MissingPassword:
			return "Missing password";
		case ConnectionRejectionCode.InvalidPassword:
			return "Invalid password";
		case ConnectionRejectionCode.MissingMods:
			return "Missing mods";
		case ConnectionRejectionCode.ServerStarting:
			return "Server is still starting...";
		case ConnectionRejectionCode.ConnectionTimedOut:
			return "Connection timed out";
		case ConnectionRejectionCode.ApprovalTimedOut:
			return "Server did not respond to the connection request";
		case ConnectionRejectionCode.SynchronizationTimedOut:
			return "Your game did not finish loading in time";
		case ConnectionRejectionCode.IncompatibleVersion:
			return "Server refused the connection, your game version may not match";
		case ConnectionRejectionCode.Cancelled:
			return "Connection cancelled";
		}
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x00020430 File Offset: 0x0001E630
	public static string GetDisconnectionMessage(DisconnectionCode code, string message = null)
	{
		if (!string.IsNullOrEmpty(message))
		{
			return message;
		}
		switch (code)
		{
		default:
			return "Connection lost";
		case DisconnectionCode.Disconnected:
			return "Disconnected";
		case DisconnectionCode.Kicked:
			return "Kicked";
		case DisconnectionCode.Banned:
			return "Banned";
		}
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x00020469 File Offset: 0x0001E669
	public static EndPoint GetHostLoopbackEndPoint()
	{
		return new EndPoint("127.0.0.1", GlobalStateManager.Server.Port);
	}

	// Token: 0x06000EEF RID: 3823 RVA: 0x00020480 File Offset: 0x0001E680
	public static bool IsConnectedToLineupServer()
	{
		Connection connection = GlobalStateManager.ConnectionState.Connection;
		return ConnectionUtils.IsLineupServer((connection != null) ? connection.EndPoint : null);
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x000204AC File Offset: 0x0001E6AC
	public static bool IsLineupServer(EndPoint endPoint)
	{
		PlayerLineupServerData lineupServerData = GlobalStateManager.PlayerState.LineupServerData;
		EndPoint b = (lineupServerData != null) ? lineupServerData.endPoint : null;
		return endPoint != null && endPoint == b;
	}
}
