using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerPropSpawner
{
	private readonly Dictionary<Player, double> lastSpawnTimes = new Dictionary<Player, double>();

	public void Server_Spawn(Player player, PropType type)
	{
		Prop prefab = PropCatalog.GetPrefab(type);
		if (!NetworkManager.Singleton.IsServer || !prefab || !prefab.IsPlayerSpawnable || !PlayerPropUtils.CanSpawn(player) || IsCoolingDown(player))
		{
			return;
		}
		List<Prop> propsSpawnedBy = PropRegistry.GetPropsSpawnedBy(player, type);
		List<Prop> list = propsSpawnedBy.FindAll((Prop prop) => !prop.Carryable || !prop.Carryable.IsCarried);
		int num = propsSpawnedBy.Count - prefab.PlayerSpawnLimit + 1;
		if (num <= list.Count)
		{
			for (int num2 = 0; num2 < num; num2++)
			{
				EventManager.Trigger(new PropDespawnRequested(list[num2]));
			}
			PropUtils.GetPoseAhead(player, 0f, out var position, out var rotation);
			Vector3 clearSpawnPosition = PropUtils.GetClearSpawnPosition(position, rotation, 4f, prefab);
			lastSpawnTimes[player] = TimeManager.AppTime;
			EventManager.Trigger(new PropSpawnRequested(type, clearSpawnPosition, rotation, null, player));
		}
	}

	public void Server_Despawn(Player player, Prop prop)
	{
		if (NetworkManager.Singleton.IsServer && PlayerPropUtils.CanDespawn(player, prop))
		{
			EventManager.Trigger(new PropDespawnRequested(prop));
		}
	}

	public void Server_DespawnOfType(Player player, PropType type)
	{
		if (NetworkManager.Singleton.IsServer && PlayerPropUtils.ArePlayerPropsAllowed(player))
		{
			Server_DespawnEach(PropRegistry.GetPropsSpawnedBy(player, type));
		}
	}

	public void Server_DespawnAll(Player player)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Server_DespawnEach(PropRegistry.GetPropsSpawnedBy(player));
		}
	}

	public void Server_DespawnAllSpawnedByPlayers()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Server_DespawnEach(PropRegistry.GetPropsSpawnedByPlayers());
		}
	}

	public void Server_DespawnDisallowed()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Server_DespawnEach(PropRegistry.GetPropsSpawnedByPlayers().FindAll((Prop prop) => !PlayerPropUtils.ArePlayerPropsAllowed(prop.Spawner)));
		}
	}

	public void Forget(Player player)
	{
		lastSpawnTimes.Remove(player);
	}

	private bool IsCoolingDown(Player player)
	{
		if (lastSpawnTimes.TryGetValue(player, out var value))
		{
			return TimeManager.AppTime - value < 0.5;
		}
		return false;
	}

	private static void Server_DespawnEach(List<Prop> props)
	{
		for (int i = 0; i < props.Count; i++)
		{
			EventManager.Trigger(new PropDespawnRequested(props[i]));
		}
	}
}
