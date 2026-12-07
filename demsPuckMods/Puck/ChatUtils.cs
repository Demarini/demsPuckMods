using System.Linq;

public static class ChatUtils
{
	public static ChatCommandReceived ParseCommand(ulong clientId, string content)
	{
		string[] array = content.Split(' ');
		return new ChatCommandReceived(clientId, array[0].ToLower(), array.Skip(1).ToArray());
	}
}
