public static class SteamIdUtils
{
	public static bool IsValidSteamId64(string value)
	{
		if (ulong.TryParse(value, out var result))
		{
			return result >= 76561197960265728L;
		}
		return false;
	}
}
