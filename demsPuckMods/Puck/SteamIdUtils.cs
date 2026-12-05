using System;

// Token: 0x020004E6 RID: 1254
public static class SteamIdUtils
{
	// Token: 0x06002DA8 RID: 11688 RVA: 0x00075EC0 File Offset: 0x000740C0
	public static bool IsValidSteamId64(string value)
	{
		ulong num;
		return ulong.TryParse(value, out num) && num >= 76561197960265728UL;
	}
}
