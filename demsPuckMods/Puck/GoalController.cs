using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Token: 0x0200000D RID: 13
public class GoalController : MonoBehaviour
{
	// Token: 0x06000036 RID: 54 RVA: 0x0000285E File Offset: 0x00000A5E
	private void Awake()
	{
		this.goal = base.GetComponent<Goal>();
		EventManager.AddEventListener("Event_Everyone_OnPuckSpawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckSpawned));
		EventManager.AddEventListener("Event_Everyone_OnPuckDespawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckDespawned));
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00002898 File Offset: 0x00000A98
	public void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_Everyone_OnPuckSpawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckSpawned));
		EventManager.RemoveEventListener("Event_Everyone_OnPuckDespawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckDespawned));
	}

	// Token: 0x06000038 RID: 56 RVA: 0x000028C8 File Offset: 0x00000AC8
	private void Event_Everyone_OnPuckSpawned(Dictionary<string, object> message)
	{
		Puck puck = (Puck)message["puck"];
		if (!NetworkManager.Singleton.IsClient)
		{
			return;
		}
		this.goal.Client_AddNetClothSphereCollider(puck.NetSphereCollider);
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00002904 File Offset: 0x00000B04
	private void Event_Everyone_OnPuckDespawned(Dictionary<string, object> message)
	{
		Puck puck = (Puck)message["puck"];
		if (!NetworkManager.Singleton.IsClient)
		{
			return;
		}
		this.goal.Client_RemoveNetClothSphereCollider(puck.NetSphereCollider);
	}

	// Token: 0x0400001D RID: 29
	private Goal goal;
}
