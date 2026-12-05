using System;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200035F RID: 863
public class PlayerManager : MonoBehaviourSingleton<PlayerManager>
{
	// Token: 0x06001E28 RID: 7720 RVA: 0x000509E1 File Offset: 0x0004EBE1
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<PlayerSpawnRequested>(new Action<PlayerSpawnRequested>(this.OnPlayerSpawnRequested));
		this.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(this.OnClientStopped));
	}

	// Token: 0x06001E29 RID: 7721 RVA: 0x00050A17 File Offset: 0x0004EC17
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06001E2A RID: 7722 RVA: 0x00050A24 File Offset: 0x0004EC24
	private void OnPlayerSpawnRequested(PlayerSpawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player obj = this.SpawnPlayer(message);
		Action<Player> spawned = message.Spawned;
		if (spawned == null)
		{
			return;
		}
		spawned(obj);
	}

	// Token: 0x06001E2B RID: 7723 RVA: 0x00050A58 File Offset: 0x0004EC58
	private void OnClientStopped(ClientStopped message)
	{
		PlayerAliasRegistry.Clear();
	}

	// Token: 0x06001E2C RID: 7724 RVA: 0x00050A60 File Offset: 0x0004EC60
	private Player SpawnPlayer(PlayerSpawnRequested message)
	{
		Player player = Object.Instantiate<Player>(this.playerPrefab);
		player.Server_Initialize(message);
		if (message.IsReplay)
		{
			player.NetworkObject.SpawnWithOwnership(1337UL + message.ClientId, false);
			PlayerManager.Logger.Info(string.Format("Spawned replay player ({0})", message.ClientId));
		}
		else
		{
			player.NetworkObject.SpawnAsPlayerObject(message.ClientId, false);
			PlayerManager.Logger.Info(string.Format("Spawned player ({0})", message.ClientId));
		}
		return player;
	}

	// Token: 0x04000B2F RID: 2863
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("PlayerManager");

	// Token: 0x04000B30 RID: 2864
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000B31 RID: 2865
	[Header("Prefabs")]
	[SerializeField]
	private Player playerPrefab;
}
