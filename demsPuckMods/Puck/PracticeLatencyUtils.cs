using System;
using Unity.Netcode;

// Token: 0x02000369 RID: 873
public static class PracticeLatencyUtils
{
	// Token: 0x06001EA1 RID: 7841 RVA: 0x00051DE2 File Offset: 0x0004FFE2
	public static bool IsSimulating()
	{
		return SettingsManager.PracticeLatency > 0 && NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost && GlobalStateManager.GameModeClientConfig.AllowSimulatedLatency;
	}
}
