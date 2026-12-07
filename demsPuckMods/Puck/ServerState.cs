public readonly record struct ServerState
{
	public AuthenticationPhase AuthenticationPhase { get; init; }

	public ServerData ServerData { get; init; }
}
