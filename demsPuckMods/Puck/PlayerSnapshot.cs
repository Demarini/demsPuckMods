public readonly record struct PlayerSnapshot(string SteamId, PlayerTeam Team, PlayerRole Role)
{
	public static PlayerSnapshot From(Player player)
	{
		return new PlayerSnapshot(player.SteamId, player.Team, player.Role);
	}

	public static string Describe(PlayerSnapshot? player)
	{
		if (player.HasValue)
		{
			PlayerSnapshot valueOrDefault = player.GetValueOrDefault();
			Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(valueOrDefault.SteamId);
			string arg = (playerBySteamId ? playerBySteamId.Username : valueOrDefault.SteamId);
			return $"{arg} ({valueOrDefault.Team} {valueOrDefault.Role})";
		}
		return "nobody";
	}
}
