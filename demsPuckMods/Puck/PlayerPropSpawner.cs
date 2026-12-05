using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000380 RID: 896
public class PlayerPropSpawner
{
	// Token: 0x06001F6D RID: 8045 RVA: 0x00055490 File Offset: 0x00053690
	public void Server_Spawn(Player player, PropType type)
	{
		Prop prefab = PropCatalog.GetPrefab(type);
		if (!NetworkManager.Singleton.IsServer || !prefab || !prefab.IsPlayerSpawnable || !PlayerPropUtils.CanSpawn(player) || this.IsCoolingDown(player))
		{
			return;
		}
		List<Prop> propsSpawnedBy = PropRegistry.GetPropsSpawnedBy(player, type);
		List<Prop> list = propsSpawnedBy.FindAll((Prop prop) => !prop.Carryable || !prop.Carryable.IsCarried);
		int num = propsSpawnedBy.Count - prefab.PlayerSpawnLimit + 1;
		if (num > list.Count)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			EventManager.Trigger<PropDespawnRequested>(new PropDespawnRequested(list[i]));
		}
		Vector3 origin;
		Quaternion rotation;
		PropUtils.GetPoseAhead(player, 0f, out origin, out rotation);
		Vector3 clearSpawnPosition = PropUtils.GetClearSpawnPosition(origin, rotation, 4f, prefab);
		this.lastSpawnTimes[player] = Time.time;
		EventManager.Trigger<PropSpawnRequested>(new PropSpawnRequested(type, clearSpawnPosition, rotation, null, player));
	}

	// Token: 0x06001F6E RID: 8046 RVA: 0x0005557B File Offset: 0x0005377B
	public void Server_Despawn(Player player, Prop prop)
	{
		if (!NetworkManager.Singleton.IsServer || !PlayerPropUtils.CanDespawn(player, prop))
		{
			return;
		}
		EventManager.Trigger<PropDespawnRequested>(new PropDespawnRequested(prop));
	}

	// Token: 0x06001F6F RID: 8047 RVA: 0x0005559E File Offset: 0x0005379E
	public void Server_DespawnOfType(Player player, PropType type)
	{
		if (!NetworkManager.Singleton.IsServer || !PlayerPropUtils.ArePlayerPropsAllowed(player))
		{
			return;
		}
		PlayerPropSpawner.Server_DespawnEach(PropRegistry.GetPropsSpawnedBy(player, type));
	}

	// Token: 0x06001F70 RID: 8048 RVA: 0x000555C1 File Offset: 0x000537C1
	public void Server_DespawnAll(Player player)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		PlayerPropSpawner.Server_DespawnEach(PropRegistry.GetPropsSpawnedBy(player));
	}

	// Token: 0x06001F71 RID: 8049 RVA: 0x000555DB File Offset: 0x000537DB
	public void Server_DespawnAllSpawnedByPlayers()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		PlayerPropSpawner.Server_DespawnEach(PropRegistry.GetPropsSpawnedByPlayers());
	}

	// Token: 0x06001F72 RID: 8050 RVA: 0x000555F4 File Offset: 0x000537F4
	public void Server_DespawnDisallowed()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		PlayerPropSpawner.Server_DespawnEach(PropRegistry.GetPropsSpawnedByPlayers().FindAll((Prop prop) => !PlayerPropUtils.ArePlayerPropsAllowed(prop.Spawner)));
	}

	// Token: 0x06001F73 RID: 8051 RVA: 0x00055631 File Offset: 0x00053831
	public void Forget(Player player)
	{
		this.lastSpawnTimes.Remove(player);
	}

	// Token: 0x06001F74 RID: 8052 RVA: 0x00055640 File Offset: 0x00053840
	private bool IsCoolingDown(Player player)
	{
		float num;
		return this.lastSpawnTimes.TryGetValue(player, out num) && Time.time - num < 0.5f;
	}

	// Token: 0x06001F75 RID: 8053 RVA: 0x00055670 File Offset: 0x00053870
	private static void Server_DespawnEach(List<Prop> props)
	{
		for (int i = 0; i < props.Count; i++)
		{
			EventManager.Trigger<PropDespawnRequested>(new PropDespawnRequested(props[i]));
		}
	}

	// Token: 0x04000C1B RID: 3099
	private readonly Dictionary<Player, float> lastSpawnTimes = new Dictionary<Player, float>();
}
