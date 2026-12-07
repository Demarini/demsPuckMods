using System;
using System.Collections.Generic;

public class ChatCommandRouter
{
	private readonly ChatManager chatManager;

	private readonly List<ChatCommand> commands = new List<ChatCommand>();

	private readonly Dictionary<string, ChatCommand> commandsByName = new Dictionary<string, ChatCommand>();

	public ChatCommandRouter(ChatManager chatManager)
	{
		this.chatManager = chatManager;
	}

	public void Add(ChatCommand command)
	{
		string[] names = command.Names;
		foreach (string text in names)
		{
			if (commandsByName.ContainsKey(text))
			{
				throw new ArgumentException("Chat command " + text + " is already registered");
			}
		}
		names = command.Names;
		foreach (string key in names)
		{
			commandsByName.Add(key, command);
		}
		commands.Add(command);
	}

	public void Remove(string name)
	{
		if (commandsByName.TryGetValue(name, out var value))
		{
			string[] names = value.Names;
			foreach (string key in names)
			{
				commandsByName.Remove(key);
			}
			commands.Remove(value);
		}
	}

	public void Route(Player player, string name, string[] args)
	{
		if (TryAuthorize(player, name, out var command))
		{
			if (args.Length < command.MinimumArguments)
			{
				SendError(player, "Usage: " + command.Usage);
			}
			else
			{
				command.Run(player, args);
			}
		}
	}

	public bool TryAuthorize(Player player, string name, out ChatCommand command)
	{
		if (!commandsByName.TryGetValue(name, out command))
		{
			SendError(player, "Unknown command");
			return false;
		}
		if (!command.IsAllowedFor(player))
		{
			SendError(player, "You do not have permissions to use this command");
			return false;
		}
		return true;
	}

	public void SendUsage(Player player, string name)
	{
		if (commandsByName.TryGetValue(name, out var value))
		{
			SendError(player, "Usage: " + value.Usage);
		}
	}

	public void SendHelp(Player player, string[] args)
	{
		List<string> list = new List<string> { "Available commands:" };
		foreach (ChatCommand command in commands)
		{
			if (command.IsAllowedFor(player))
			{
				list.Add(command.Usage + " - " + command.Description);
			}
		}
		chatManager.Server_SendChunkedChatMessage(list, "#b8b8b8", player.OwnerClientId);
	}

	private void SendError(Player player, string message)
	{
		chatManager.Server_SendErrorMessage(message, player.OwnerClientId);
	}
}
