using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class PuckManager : MonoBehaviourSingleton<PuckManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("PuckManager");

	private readonly EventListener eventListener = new EventListener();

	[Header("Prefabs")]
	[SerializeField]
	private Puck puckPrefab;

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<PuckSpawnRequested>(OnPuckSpawnRequested);
		eventListener.Subscribe<PuckDespawnRequested>(OnPuckDespawnRequested);
		eventListener.Subscribe<PucksDespawnRequested>(OnPucksDespawnRequested);
		eventListener.Subscribe<PucksForPhaseSpawnRequested>(OnPucksForPhaseSpawnRequested);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private Puck SpawnPuck(Vector3 position, Quaternion rotation, bool isReplay)
	{
		Puck puck = Object.Instantiate(puckPrefab, position, rotation);
		puck.Server_Initialize(isReplay);
		puck.NetworkObject.Spawn();
		Logger.Info($"Spawned puck {puck.NetworkObjectId}");
		return puck;
	}

	private void DespawnPuck(Puck puck)
	{
		puck.NetworkObject.Despawn();
		Logger.Info($"Despawned puck {puck.NetworkObjectId}");
	}

	private void OnPuckSpawnRequested(PuckSpawnRequested message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Puck obj = SpawnPuck(message.Position, message.Rotation, message.IsReplay);
			message.Spawned?.Invoke(obj);
		}
	}

	private void OnPuckDespawnRequested(PuckDespawnRequested message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			DespawnPuck(message.Puck);
		}
	}

	private void OnPucksDespawnRequested(PucksDespawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		List<Puck> list = PuckRegistry.GetPucks().ToList();
		Logger.Info($"Despawning {list.Count} pucks");
		foreach (Puck item in list)
		{
			DespawnPuck(item);
		}
	}

	private void OnPucksForPhaseSpawnRequested(PucksForPhaseSpawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Logger.Info($"Spawning pucks for phase {message.Phase}");
		foreach (PuckPosition puckPosition in PuckRegistry.GetPuckPositions())
		{
			if (puckPosition.Phase == message.Phase)
			{
				SpawnPuck(puckPosition.transform.position, puckPosition.transform.rotation, isReplay: false);
			}
		}
	}
}
