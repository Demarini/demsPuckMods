public static class PlayerPropUtils
{
	public static bool ArePlayerPropsAllowed(Player player)
	{
		if (GlobalStateManager.GameModeClientConfig.PlayerPropAllowance switch
		{
			PlayerPropAllowance.Always => 1, 
			PlayerPropAllowance.Warmup => (GlobalStateManager.GameState.Phase == GamePhase.Warmup) ? 1 : 0, 
			_ => 0, 
		} == 0)
		{
			if ((bool)player)
			{
				return player.CanSpawnProps;
			}
			return false;
		}
		return true;
	}

	public static bool CanSpawn(Player player)
	{
		if (ArePlayerPropsAllowed(player) && (bool)player)
		{
			return player.IsCharacterSpawned;
		}
		return false;
	}

	public static bool CanDespawn(Player player, Prop prop)
	{
		if (ArePlayerPropsAllowed(player) && (bool)prop && prop.IsSpawnedBy(player))
		{
			if ((bool)prop.Carryable)
			{
				return !prop.Carryable.IsCarried;
			}
			return true;
		}
		return false;
	}
}
