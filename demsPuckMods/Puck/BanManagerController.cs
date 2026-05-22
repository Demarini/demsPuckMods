using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200011C RID: 284
public class BanManagerController : MonoBehaviour
{
	// Token: 0x060007E6 RID: 2022 RVA: 0x0002693B File Offset: 0x00024B3B
	public void Awake()
	{
		this.banManager = base.GetComponent<BanManager>();
		EventManager.AddEventListener("Event_Server_OnServerStarted", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStarted));
		EventManager.AddEventListener("Event_Server_OnServerStopped", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStopped));
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x00002111 File Offset: 0x00000311
	private void Start()
	{
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x00026975 File Offset: 0x00024B75
	private void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_Server_OnServerStarted", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStarted));
		EventManager.RemoveEventListener("Event_Server_OnServerStopped", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStopped));
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x000269A3 File Offset: 0x00024BA3
	private void Event_Server_OnServerStarted(Dictionary<string, object> message)
	{
		this.banManager.LoadBannedSteamIds();
		this.banManager.LoadBannedIpAddresses();
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x000269BB File Offset: 0x00024BBB
	private void Event_Server_OnServerStopped(Dictionary<string, object> message)
	{
		this.banManager.Dispose();
	}

	// Token: 0x040004C8 RID: 1224
	private BanManager banManager;
}
