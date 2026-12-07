internal sealed class JoinRequestRouter
{
	private readonly EventListener eventListener = new EventListener();

	public JoinRequestRouter()
	{
		eventListener.Subscribe<GotLaunchCommandLine>(OnGotLaunchCommandLine);
		eventListener.Subscribe<GameRichPresenceJoinRequested>(OnGameRichPresenceJoinRequested);
		eventListener.Subscribe<MatchJoinRequested>(OnMatchJoinRequested);
	}

	public void Dispose()
	{
		eventListener.Dispose();
	}

	private void OnGotLaunchCommandLine(GotLaunchCommandLine message)
	{
		RequestJoinFromLaunchArguments(message.Args);
	}

	private void OnGameRichPresenceJoinRequested(GameRichPresenceJoinRequested message)
	{
		RequestJoinFromLaunchArguments(message.Args);
	}

	private void OnMatchJoinRequested(MatchJoinRequested message)
	{
		EndPoint endPoint = GlobalStateManager.PlayerState.LineupServerData?.endPoint;
		if (!(endPoint == null))
		{
			EventManager.Trigger(new ServerJoinRequested(endPoint.ipAddress, endPoint.port));
		}
	}

	private static void RequestJoinFromLaunchArguments(string[] args)
	{
		string commandLineArgument = CommandLineUtils.GetCommandLineArgument("+ipAddress", args);
		ushort result;
		ushort port = (ushort)(ushort.TryParse(CommandLineUtils.GetCommandLineArgument("+port", args), out result) ? result : 30609);
		string commandLineArgument2 = CommandLineUtils.GetCommandLineArgument("+password", args);
		if (!string.IsNullOrEmpty(commandLineArgument))
		{
			EventManager.Trigger(new ServerJoinRequested(commandLineArgument, port, commandLineArgument2));
		}
	}
}
