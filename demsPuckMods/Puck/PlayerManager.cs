using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class PlayerManager : MonoBehaviourSingleton<PlayerManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("PlayerManager");

	private readonly EventListener eventListener = new EventListener();

	[Header("Prefabs")]
	[SerializeField]
	private Player playerPrefab;

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<PlayerSpawnRequested>(OnPlayerSpawnRequested);
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnPlayerSpawnRequested(PlayerSpawnRequested message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Player obj = SpawnPlayer(message);
			message.Spawned?.Invoke(obj);
		}
	}

	private void OnClientStopped(ClientStopped message)
	{
		PlayerAliasRegistry.Clear();
	}

	private Player SpawnPlayer(PlayerSpawnRequested message)
	{
		Player player = Object.Instantiate(playerPrefab);
		player.Server_Initialize(message);
		if (message.IsReplay)
		{
			player.NetworkObject.SpawnWithOwnership(1337 + message.ClientId);
			Logger.Info($"Spawned replay player ({message.ClientId})");
		}
		else
		{
			player.NetworkObject.SpawnAsPlayerObject(message.ClientId);
			Logger.Info($"Spawned player ({message.ClientId})");
		}
		return player;
	}
}
