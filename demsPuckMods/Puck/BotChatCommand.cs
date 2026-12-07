public class BotChatCommand
{
	private readonly ChatManager chatManager;

	public BotChatCommand(ChatManager chatManager)
	{
		this.chatManager = chatManager;
	}

	public void Run(Player player, string[] args)
	{
		if (args.Length != 0 && args[0].ToLower() == "mode")
		{
			if (args.Length > 1)
			{
				switch (args[1].ToLower())
				{
				case "chase":
					BotManager.Server_SetBotBehavior(BotManager.BotBehavior.Chase);
					break;
				case "rookie":
					BotManager.Server_SetBotBehavior(BotManager.BotBehavior.Rookie);
					break;
				case "destroy":
					BotManager.Server_SetBotBehavior(BotManager.BotBehavior.Destroy);
					break;
				default:
					chatManager.Server_SendErrorMessage("Usage: /bots mode <chase|rookie|destroy>", player.OwnerClientId);
					return;
				}
			}
			chatManager.Server_SendChatMessage("Bot mode: " + BotManager.DefaultBehavior.ToString().ToLower(), "#ffe97f", player.OwnerClientId);
		}
		else if (args.Length != 0 && args[0].ToLower() == "clear")
		{
			int num = BotManager.Server_DespawnBots();
			chatManager.Server_SendChatMessage($"Despawned {num} bots", "#ffe97f", player.OwnerClientId);
		}
		else
		{
			PlayerTeam playerTeam = PlayerTeam.None;
			int num2 = 0;
			if (args.Length != 0 && args[0].ToLower() == "red")
			{
				playerTeam = PlayerTeam.Red;
				num2 = 1;
			}
			else if (args.Length != 0 && args[0].ToLower() == "blue")
			{
				playerTeam = PlayerTeam.Blue;
				num2 = 1;
			}
			int result = 1;
			if (args.Length > num2 && !int.TryParse(args[num2], out result))
			{
				chatManager.Server_SendErrorMessage("Usage: /bots [red|blue] <count> | clear | mode <chase|rookie|destroy>", player.OwnerClientId);
				return;
			}
			int num3 = BotManager.Server_SpawnBots(result, playerTeam);
			string arg = ((playerTeam == PlayerTeam.None) ? "" : (" on " + playerTeam.ToString().ToLower()));
			chatManager.Server_SendChatMessage($"Spawned {num3} bots{arg} (use /bots clear to remove)", "#ffe97f", player.OwnerClientId);
		}
	}
}
