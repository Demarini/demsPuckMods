using System;
using System.Collections.Generic;

// Token: 0x020001BE RID: 446
public class ChatCommandRouter
{
	// Token: 0x06000D20 RID: 3360 RVA: 0x0001C7B0 File Offset: 0x0001A9B0
	public ChatCommandRouter(ChatManager chatManager)
	{
		this.chatManager = chatManager;
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x0001C7D8 File Offset: 0x0001A9D8
	public void Add(ChatCommand command)
	{
		foreach (string text in command.Names)
		{
			if (this.commandsByName.ContainsKey(text))
			{
				throw new ArgumentException("Chat command " + text + " is already registered");
			}
		}
		foreach (string key in command.Names)
		{
			this.commandsByName.Add(key, command);
		}
		this.commands.Add(command);
	}

	// Token: 0x06000D22 RID: 3362 RVA: 0x0001C854 File Offset: 0x0001AA54
	public void Remove(string name)
	{
		ChatCommand chatCommand;
		if (!this.commandsByName.TryGetValue(name, out chatCommand))
		{
			return;
		}
		foreach (string key in chatCommand.Names)
		{
			this.commandsByName.Remove(key);
		}
		this.commands.Remove(chatCommand);
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x0001C8A8 File Offset: 0x0001AAA8
	public void Route(Player player, string name, string[] args)
	{
		ChatCommand chatCommand;
		if (!this.TryAuthorize(player, name, out chatCommand))
		{
			return;
		}
		if (args.Length < chatCommand.MinimumArguments)
		{
			this.SendError(player, "Usage: " + chatCommand.Usage);
			return;
		}
		chatCommand.Run(player, args);
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x0001C8F2 File Offset: 0x0001AAF2
	public bool TryAuthorize(Player player, string name, out ChatCommand command)
	{
		if (!this.commandsByName.TryGetValue(name, out command))
		{
			this.SendError(player, "Unknown command");
			return false;
		}
		if (!command.IsAllowedFor(player))
		{
			this.SendError(player, "You do not have permissions to use this command");
			return false;
		}
		return true;
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x0001C92C File Offset: 0x0001AB2C
	public void SendUsage(Player player, string name)
	{
		ChatCommand chatCommand;
		if (this.commandsByName.TryGetValue(name, out chatCommand))
		{
			this.SendError(player, "Usage: " + chatCommand.Usage);
		}
	}

	// Token: 0x06000D26 RID: 3366 RVA: 0x0001C960 File Offset: 0x0001AB60
	public void SendHelp(Player player, string[] args)
	{
		List<string> list = new List<string>
		{
			"Available commands:"
		};
		foreach (ChatCommand chatCommand in this.commands)
		{
			if (chatCommand.IsAllowedFor(player))
			{
				list.Add(chatCommand.Usage + " - " + chatCommand.Description);
			}
		}
		this.chatManager.Server_SendChunkedChatMessage(list, "#b8b8b8", player.OwnerClientId);
	}

	// Token: 0x06000D27 RID: 3367 RVA: 0x0001C9FC File Offset: 0x0001ABFC
	private void SendError(Player player, string message)
	{
		this.chatManager.Server_SendErrorMessage(message, player.OwnerClientId);
	}

	// Token: 0x0400048F RID: 1167
	private readonly ChatManager chatManager;

	// Token: 0x04000490 RID: 1168
	private readonly List<ChatCommand> commands = new List<ChatCommand>();

	// Token: 0x04000491 RID: 1169
	private readonly Dictionary<string, ChatCommand> commandsByName = new Dictionary<string, ChatCommand>();
}
