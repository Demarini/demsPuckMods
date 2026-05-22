using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000132 RID: 306
public class WhitelistManagerController : MonoBehaviour
{
	// Token: 0x060008AC RID: 2220 RVA: 0x00029488 File Offset: 0x00027688
	public void Awake()
	{
		this.whitelistManager = base.GetComponent<WhitelistManager>();
		EventManager.AddEventListener("Event_Server_OnServerStarted", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStarted));
		EventManager.AddEventListener("Event_Server_OnServerStopped", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStopped));
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x00002111 File Offset: 0x00000311
	private void Start()
	{
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x000294C2 File Offset: 0x000276C2
	private void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_Server_OnServerStarted", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStarted));
		EventManager.RemoveEventListener("Event_Server_OnServerStopped", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStopped));
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x000294F0 File Offset: 0x000276F0
	private void Event_Server_OnServerStarted(Dictionary<string, object> message)
	{
		this.whitelistManager.LoadWhitelistedSteamIds();
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x000294FD File Offset: 0x000276FD
	private void Event_Server_OnServerStopped(Dictionary<string, object> message)
	{
		this.whitelistManager.Dispose();
	}

	// Token: 0x04000523 RID: 1315
	private WhitelistManager whitelistManager;
}
