using System;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000393 RID: 915
public class PropManager : MonoBehaviourSingleton<PropManager>
{
	// Token: 0x06002021 RID: 8225 RVA: 0x000567F0 File Offset: 0x000549F0
	public override void Awake()
	{
		base.Awake();
		for (int i = 0; i < this.propPrefabs.Length; i++)
		{
			PropCatalog.Add(this.propPrefabs[i]);
		}
		this.eventListener.Subscribe<PropSpawnRequested>(new Action<PropSpawnRequested>(this.OnPropSpawnRequested));
		this.eventListener.Subscribe<PropDespawnRequested>(new Action<PropDespawnRequested>(this.OnPropDespawnRequested));
	}

	// Token: 0x06002022 RID: 8226 RVA: 0x00056854 File Offset: 0x00054A54
	private void OnDestroy()
	{
		this.eventListener.Dispose();
		for (int i = 0; i < this.propPrefabs.Length; i++)
		{
			PropCatalog.Remove(this.propPrefabs[i]);
		}
	}

	// Token: 0x06002023 RID: 8227 RVA: 0x0005688C File Offset: 0x00054A8C
	private void DespawnProp(Prop prop)
	{
		if (prop == null || !prop.IsSpawned)
		{
			return;
		}
		prop.NetworkObject.Despawn(true);
		PropManager.Logger.Info(string.Format("Despawned {0} prop {1}", prop.Type, prop.NetworkObjectId));
	}

	// Token: 0x06002024 RID: 8228 RVA: 0x000568E4 File Offset: 0x00054AE4
	private void OnPropSpawnRequested(PropSpawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Prop prefab = PropCatalog.GetPrefab(message.Type);
		if (prefab == null)
		{
			PropManager.Logger.Error(string.Format("No prefab for {0} prop", message.Type));
			return;
		}
		Vector3 position = message.Position + Vector3.up * 0.05f;
		Prop prop = Object.Instantiate<Prop>(prefab, position, message.Rotation);
		prop.Server_Initialize(message.Spawner);
		prop.NetworkObject.Spawn(false);
		PropManager.Logger.Info(string.Format("Spawned {0} prop {1}", prop.Type, prop.NetworkObjectId));
		Action<Prop> spawned = message.Spawned;
		if (spawned == null)
		{
			return;
		}
		spawned(prop);
	}

	// Token: 0x06002025 RID: 8229 RVA: 0x000569B5 File Offset: 0x00054BB5
	private void OnPropDespawnRequested(PropDespawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.DespawnProp(message.Prop);
	}

	// Token: 0x04000C48 RID: 3144
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("PropManager");

	// Token: 0x04000C49 RID: 3145
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000C4A RID: 3146
	[Header("Prefabs")]
	[SerializeField]
	private Prop[] propPrefabs;
}
