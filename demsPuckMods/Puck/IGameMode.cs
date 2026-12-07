internal interface IGameMode
{
	bool IsInitialized { get; set; }

	GameModeClientConfig ClientConfig { get; }

	bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager);

	bool Dispose();
}
