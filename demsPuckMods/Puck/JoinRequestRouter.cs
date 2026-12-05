using System;

// Token: 0x020001F6 RID: 502
internal sealed class JoinRequestRouter
{
	// Token: 0x06000F01 RID: 3841 RVA: 0x000205DC File Offset: 0x0001E7DC
	public JoinRequestRouter()
	{
		this.eventListener.Subscribe<GotLaunchCommandLine>(new Action<GotLaunchCommandLine>(this.OnGotLaunchCommandLine));
		this.eventListener.Subscribe<GameRichPresenceJoinRequested>(new Action<GameRichPresenceJoinRequested>(this.OnGameRichPresenceJoinRequested));
		this.eventListener.Subscribe<MatchJoinRequested>(new Action<MatchJoinRequested>(this.OnMatchJoinRequested));
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x0002063F File Offset: 0x0001E83F
	public void Dispose()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x0002064C File Offset: 0x0001E84C
	private void OnGotLaunchCommandLine(GotLaunchCommandLine message)
	{
		JoinRequestRouter.RequestJoinFromLaunchArguments(message.Args);
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x0002065A File Offset: 0x0001E85A
	private void OnGameRichPresenceJoinRequested(GameRichPresenceJoinRequested message)
	{
		JoinRequestRouter.RequestJoinFromLaunchArguments(message.Args);
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x00020668 File Offset: 0x0001E868
	private void OnMatchJoinRequested(MatchJoinRequested message)
	{
		PlayerLineupServerData lineupServerData = GlobalStateManager.PlayerState.LineupServerData;
		EndPoint endPoint = (lineupServerData != null) ? lineupServerData.endPoint : null;
		if (endPoint == null)
		{
			return;
		}
		EventManager.Trigger<ServerJoinRequested>(new ServerJoinRequested(endPoint.ipAddress, endPoint.port, null));
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x000206B0 File Offset: 0x0001E8B0
	private static void RequestJoinFromLaunchArguments(string[] args)
	{
		string commandLineArgument = CommandLineUtils.GetCommandLineArgument("+ipAddress", args);
		ushort num;
		ushort port = ushort.TryParse(CommandLineUtils.GetCommandLineArgument("+port", args), out num) ? num : 30609;
		string commandLineArgument2 = CommandLineUtils.GetCommandLineArgument("+password", args);
		if (string.IsNullOrEmpty(commandLineArgument))
		{
			return;
		}
		EventManager.Trigger<ServerJoinRequested>(new ServerJoinRequested(commandLineArgument, port, commandLineArgument2));
	}

	// Token: 0x04000531 RID: 1329
	private readonly EventListener eventListener = new EventListener();
}
