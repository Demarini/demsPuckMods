using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000254 RID: 596
public class Goal : MonoBehaviour
{
	// Token: 0x17000321 RID: 801
	// (get) Token: 0x060012EB RID: 4843 RVA: 0x0002C5D3 File Offset: 0x0002A7D3
	public Cloth NetCloth
	{
		get
		{
			return this.netCloth;
		}
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x060012EC RID: 4844 RVA: 0x0002C5DB File Offset: 0x0002A7DB
	public Bounds MouthBounds
	{
		get
		{
			return this.mouthCollider.bounds;
		}
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x0002C5E8 File Offset: 0x0002A7E8
	public void Server_ReportPuckEntered(Puck puck)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		EventManager.Trigger<PuckEnterGoal>(new PuckEnterGoal(puck, this.Team));
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x0002C608 File Offset: 0x0002A808
	private void Client_AddNetClothSphereCollider(SphereCollider sphereCollider)
	{
		if (!NetworkManager.Singleton.IsClient)
		{
			return;
		}
		if (!sphereCollider)
		{
			return;
		}
		List<ClothSphereColliderPair> list = this.netCloth.sphereColliders.ToList<ClothSphereColliderPair>();
		list.Add(new ClothSphereColliderPair(sphereCollider));
		this.netCloth.sphereColliders = list.ToArray();
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x0002C65C File Offset: 0x0002A85C
	private void Client_RemoveNetClothSphereCollider(SphereCollider sphereCollider)
	{
		if (!NetworkManager.Singleton.IsClient)
		{
			return;
		}
		if (!sphereCollider)
		{
			return;
		}
		List<ClothSphereColliderPair> list = this.netCloth.sphereColliders.ToList<ClothSphereColliderPair>();
		list.RemoveAll((ClothSphereColliderPair pair) => pair.first == sphereCollider);
		this.netCloth.sphereColliders = list.ToArray();
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x0002C6C8 File Offset: 0x0002A8C8
	private void Awake()
	{
		this.mouthCollider = base.GetComponentInChildren<GoalTrigger>().GetComponent<Collider>();
		GoalRegistry.Add(this);
		this.eventListener.Subscribe<PuckSpawned>(new Action<PuckSpawned>(this.OnPuckSpawned));
		this.eventListener.Subscribe<PuckDespawned>(new Action<PuckDespawned>(this.OnPuckDespawned));
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x0002C71A File Offset: 0x0002A91A
	private void OnDestroy()
	{
		GoalRegistry.Remove(this);
		this.eventListener.Dispose();
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x0002C72D File Offset: 0x0002A92D
	private void OnPuckSpawned(PuckSpawned message)
	{
		if (!NetworkManager.Singleton.IsClient)
		{
			return;
		}
		this.Client_AddNetClothSphereCollider(message.Puck.NetSphereCollider);
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x0002C74E File Offset: 0x0002A94E
	private void OnPuckDespawned(PuckDespawned message)
	{
		if (!NetworkManager.Singleton.IsClient)
		{
			return;
		}
		this.Client_RemoveNetClothSphereCollider(message.Puck.NetSphereCollider);
	}

	// Token: 0x040006C5 RID: 1733
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040006C6 RID: 1734
	[Header("Settings")]
	public PlayerTeam Team;

	// Token: 0x040006C7 RID: 1735
	[Header("References")]
	[SerializeField]
	private Cloth netCloth;

	// Token: 0x040006C8 RID: 1736
	private Collider mouthCollider;
}
