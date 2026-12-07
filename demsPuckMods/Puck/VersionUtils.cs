public static class VersionUtils
{
	private const char HotfixSeparator = '.';

	public static ushort GetCompatibilityVersion(string version)
	{
		int num = version.IndexOf('.');
		if (!ushort.TryParse((num < 0) ? version : version.Substring(0, num), out var result))
		{
			return 0;
		}
		return result;
	}
}
