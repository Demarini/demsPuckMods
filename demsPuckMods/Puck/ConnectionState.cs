public readonly record struct ConnectionState()
{
	public Connection Connection { get; init; } = null;

	public ConnectionPhase Phase { get; init; } = ConnectionPhase.Disconnected;

	public bool IsConnecting
	{
		get
		{
			if (Phase != ConnectionPhase.RequestingTicket && Phase != ConnectionPhase.Connecting)
			{
				return Phase == ConnectionPhase.Synchronizing;
			}
			return true;
		}
	}
}
