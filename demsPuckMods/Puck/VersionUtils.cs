using System;

// Token: 0x02000028 RID: 40
public static class VersionUtils
{
	// Token: 0x0600015E RID: 350 RVA: 0x000052CC File Offset: 0x000034CC
	public static ushort GetCompatibilityVersion(string version)
	{
		int num = version.IndexOf('.');
		ushort result;
		if (!ushort.TryParse((num < 0) ? version : version.Substring(0, num), out result))
		{
			return 0;
		}
		return result;
	}

	// Token: 0x04000092 RID: 146
	private const char HotfixSeparator = '.';
}
