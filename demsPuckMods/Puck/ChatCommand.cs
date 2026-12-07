using System;

public sealed record ChatCommand(string[] Names, string Arguments, string Description, Action<Player, string[]> Run, PlayerPermission Permission = PlayerPermission.Everyone, int MinimumArguments = 0)
{
	public string Usage
	{
		get
		{
			if (Arguments.Length <= 0)
			{
				return string.Join(", ", Names);
			}
			return string.Join(", ", Names) + " " + Arguments;
		}
	}

	public bool IsAllowedFor(Player player)
	{
		return PlayerUtils.HasPermission(player, Permission);
	}
}
