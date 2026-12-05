using System;

// Token: 0x020002FF RID: 767
public class BotChatCommand
{
	// Token: 0x0600197F RID: 6527 RVA: 0x0003FB47 File Offset: 0x0003DD47
	public BotChatCommand(ChatManager chatManager)
	{
		this.chatManager = chatManager;
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x0003FB58 File Offset: 0x0003DD58
	public void Run(Player player, string[] args)
	{
		if (args.Length != 0 && args[0].ToLower() == "mode")
		{
			if (args.Length > 1)
			{
				string a = args[1].ToLower();
				if (!(a == "chase"))
				{
					if (!(a == "rookie"))
					{
						if (!(a == "destroy"))
						{
							this.chatManager.Server_SendErrorMessage("Usage: /bots mode <chase|rookie|destroy>", player.OwnerClientId);
							return;
						}
						BotManager.Server_SetBotBehavior(BotManager.BotBehavior.Destroy);
					}
					else
					{
						BotManager.Server_SetBotBehavior(BotManager.BotBehavior.Rookie);
					}
				}
				else
				{
					BotManager.Server_SetBotBehavior(BotManager.BotBehavior.Chase);
				}
			}
			this.chatManager.Server_SendChatMessage("Bot mode: " + BotManager.DefaultBehavior.ToString().ToLower(), "#ffe97f", new ulong[]
			{
				player.OwnerClientId
			});
			return;
		}
		if (args.Length != 0 && args[0].ToLower() == "clear")
		{
			int num = BotManager.Server_DespawnBots();
			this.chatManager.Server_SendChatMessage(string.Format("Despawned {0} bots", num), "#ffe97f", new ulong[]
			{
				player.OwnerClientId
			});
			return;
		}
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
		int count = 1;
		if (args.Length > num2 && !int.TryParse(args[num2], out count))
		{
			this.chatManager.Server_SendErrorMessage("Usage: /bots [red|blue] <count> | clear | mode <chase|rookie|destroy>", player.OwnerClientId);
			return;
		}
		int num3 = BotManager.Server_SpawnBots(count, playerTeam);
		string arg = (playerTeam == PlayerTeam.None) ? "" : (" on " + playerTeam.ToString().ToLower());
		this.chatManager.Server_SendChatMessage(string.Format("Spawned {0} bots{1} (use /bots clear to remove)", num3, arg), "#ffe97f", new ulong[]
		{
			player.OwnerClientId
		});
	}

	// Token: 0x040009B2 RID: 2482
	private readonly ChatManager chatManager;
}
