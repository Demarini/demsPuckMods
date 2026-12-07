using Unity.Netcode;

public static class PracticeLatencyUtils
{
	public static bool IsSimulating()
	{
		if (SettingsManager.PracticeLatency > 0 && NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost)
		{
			return GlobalStateManager.GameModeClientConfig.AllowSimulatedLatency;
		}
		return false;
	}
}
