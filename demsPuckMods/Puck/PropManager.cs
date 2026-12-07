using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class PropManager : MonoBehaviourSingleton<PropManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("PropManager");

	private readonly EventListener eventListener = new EventListener();

	[Header("Prefabs")]
	[SerializeField]
	private Prop[] propPrefabs;

	public override void Awake()
	{
		base.Awake();
		for (int i = 0; i < propPrefabs.Length; i++)
		{
			PropCatalog.Add(propPrefabs[i]);
		}
		eventListener.Subscribe<PropSpawnRequested>(OnPropSpawnRequested);
		eventListener.Subscribe<PropDespawnRequested>(OnPropDespawnRequested);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
		for (int i = 0; i < propPrefabs.Length; i++)
		{
			PropCatalog.Remove(propPrefabs[i]);
		}
	}

	private void DespawnProp(Prop prop)
	{
		if (!(prop == null) && prop.IsSpawned)
		{
			prop.NetworkObject.Despawn();
			Logger.Info($"Despawned {prop.Type} prop {prop.NetworkObjectId}");
		}
	}

	private void OnPropSpawnRequested(PropSpawnRequested message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Prop prefab = PropCatalog.GetPrefab(message.Type);
			if (prefab == null)
			{
				Logger.Error($"No prefab for {message.Type} prop");
				return;
			}
			Vector3 position = message.Position + Vector3.up * 0.05f;
			Prop prop = Object.Instantiate(prefab, position, message.Rotation);
			prop.Server_Initialize(message.Spawner);
			prop.NetworkObject.Spawn();
			Logger.Info($"Spawned {prop.Type} prop {prop.NetworkObjectId}");
			message.Spawned?.Invoke(prop);
		}
	}

	private void OnPropDespawnRequested(PropDespawnRequested message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			DespawnProp(message.Prop);
		}
	}
}
