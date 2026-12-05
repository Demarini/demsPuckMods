using System;

// Token: 0x02000382 RID: 898
public static class PlayerPropUtils
{
	// Token: 0x06001F7B RID: 8059 RVA: 0x000556F0 File Offset: 0x000538F0
	public static bool ArePlayerPropsAllowed(Player player)
	{
		PlayerPropAllowance playerPropAllowance = GlobalStateManager.GameModeClientConfig.PlayerPropAllowance;
		bool flag;
		if (playerPropAllowance != PlayerPropAllowance.Warmup)
		{
			flag = (playerPropAllowance == PlayerPropAllowance.Always);
		}
		else
		{
			flag = (GlobalStateManager.GameState.Phase == GamePhase.Warmup);
		}
		return flag || (player && player.CanSpawnProps);
	}

	// Token: 0x06001F7C RID: 8060 RVA: 0x0005573B File Offset: 0x0005393B
	public static bool CanSpawn(Player player)
	{
		return PlayerPropUtils.ArePlayerPropsAllowed(player) && player && player.IsCharacterSpawned;
	}

	// Token: 0x06001F7D RID: 8061 RVA: 0x00055755 File Offset: 0x00053955
	public static bool CanDespawn(Player player, Prop prop)
	{
		return PlayerPropUtils.ArePlayerPropsAllowed(player) && prop && prop.IsSpawnedBy(player) && (!prop.Carryable || !prop.Carryable.IsCarried);
	}
}
