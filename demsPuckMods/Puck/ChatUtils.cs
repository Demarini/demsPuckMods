using System;
using System.Linq;

// Token: 0x020001CE RID: 462
public static class ChatUtils
{
	// Token: 0x06000DB8 RID: 3512 RVA: 0x0001E33C File Offset: 0x0001C53C
	public static ChatCommandReceived ParseCommand(ulong clientId, string content)
	{
		string[] array = content.Split(' ', StringSplitOptions.None);
		return new ChatCommandReceived(clientId, array[0].ToLower(), array.Skip(1).ToArray<string>());
	}
}
