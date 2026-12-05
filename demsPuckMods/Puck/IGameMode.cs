using System;

// Token: 0x02000220 RID: 544
internal interface IGameMode
{
	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x060010DA RID: 4314
	// (set) Token: 0x060010DB RID: 4315
	bool IsInitialized { get; set; }

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x060010DC RID: 4316
	GameModeClientConfig ClientConfig { get; }

	// Token: 0x060010DD RID: 4317
	bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager);

	// Token: 0x060010DE RID: 4318
	bool Dispose();
}
