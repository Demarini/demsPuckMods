using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020003BA RID: 954
public class PuckManager : MonoBehaviourSingleton<PuckManager>
{
	// Token: 0x0600219D RID: 8605 RVA: 0x0005B2A8 File Offset: 0x000594A8
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<PuckSpawnRequested>(new Action<PuckSpawnRequested>(this.OnPuckSpawnRequested));
		this.eventListener.Subscribe<PuckDespawnRequested>(new Action<PuckDespawnRequested>(this.OnPuckDespawnRequested));
		this.eventListener.Subscribe<PucksDespawnRequested>(new Action<PucksDespawnRequested>(this.OnPucksDespawnRequested));
		this.eventListener.Subscribe<PucksForPhaseSpawnRequested>(new Action<PucksForPhaseSpawnRequested>(this.OnPucksForPhaseSpawnRequested));
	}

	// Token: 0x0600219E RID: 8606 RVA: 0x0005B317 File Offset: 0x00059517
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x0600219F RID: 8607 RVA: 0x0005B324 File Offset: 0x00059524
	private Puck SpawnPuck(Vector3 position, Quaternion rotation, bool isReplay)
	{
		Puck puck = Object.Instantiate<Puck>(this.puckPrefab, position, rotation);
		puck.Server_Initialize(isReplay);
		puck.NetworkObject.Spawn(false);
		PuckManager.Logger.Info(string.Format("Spawned puck {0}", puck.NetworkObjectId));
		return puck;
	}

	// Token: 0x060021A0 RID: 8608 RVA: 0x0005B372 File Offset: 0x00059572
	private void DespawnPuck(Puck puck)
	{
		puck.NetworkObject.Despawn(true);
		PuckManager.Logger.Info(string.Format("Despawned puck {0}", puck.NetworkObjectId));
	}

	// Token: 0x060021A1 RID: 8609 RVA: 0x0005B3A0 File Offset: 0x000595A0
	private void OnPuckSpawnRequested(PuckSpawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Puck obj = this.SpawnPuck(message.Position, message.Rotation, message.IsReplay);
		Action<Puck> spawned = message.Spawned;
		if (spawned == null)
		{
			return;
		}
		spawned(obj);
	}

	// Token: 0x060021A2 RID: 8610 RVA: 0x0005B3E8 File Offset: 0x000595E8
	private void OnPuckDespawnRequested(PuckDespawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.DespawnPuck(message.Puck);
	}

	// Token: 0x060021A3 RID: 8611 RVA: 0x0005B404 File Offset: 0x00059604
	private void OnPucksDespawnRequested(PucksDespawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		List<Puck> list = PuckRegistry.GetPucks(false).ToList<Puck>();
		PuckManager.Logger.Info(string.Format("Despawning {0} pucks", list.Count));
		foreach (Puck puck in list)
		{
			this.DespawnPuck(puck);
		}
	}

	// Token: 0x060021A4 RID: 8612 RVA: 0x0005B48C File Offset: 0x0005968C
	private void OnPucksForPhaseSpawnRequested(PucksForPhaseSpawnRequested message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		PuckManager.Logger.Info(string.Format("Spawning pucks for phase {0}", message.Phase));
		foreach (PuckPosition puckPosition in PuckRegistry.GetPuckPositions())
		{
			if (puckPosition.Phase == message.Phase)
			{
				this.SpawnPuck(puckPosition.transform.position, puckPosition.transform.rotation, false);
			}
		}
	}

	// Token: 0x04000D32 RID: 3378
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("PuckManager");

	// Token: 0x04000D33 RID: 3379
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000D34 RID: 3380
	[Header("Prefabs")]
	[SerializeField]
	private Puck puckPrefab;
}
