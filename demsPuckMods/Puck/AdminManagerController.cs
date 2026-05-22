using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200011A RID: 282
public class AdminManagerController : MonoBehaviour
{
	// Token: 0x060007CC RID: 1996 RVA: 0x0002641D File Offset: 0x0002461D
	public void Awake()
	{
		this.adminManager = base.GetComponent<AdminManager>();
		EventManager.AddEventListener("Event_Server_OnServerStarted", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStarted));
		EventManager.AddEventListener("Event_Server_OnServerStopped", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStopped));
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x00002111 File Offset: 0x00000311
	private void Start()
	{
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x00026457 File Offset: 0x00024657
	private void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_Server_OnServerStarted", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStarted));
		EventManager.RemoveEventListener("Event_Server_OnServerStopped", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStopped));
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x00026485 File Offset: 0x00024685
	private void Event_Server_OnServerStarted(Dictionary<string, object> message)
	{
		this.adminManager.LoadAdminSteamIds();
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x00026492 File Offset: 0x00024692
	private void Event_Server_OnServerStopped(Dictionary<string, object> message)
	{
		this.adminManager.Dispose();
	}

	// Token: 0x040004C0 RID: 1216
	private AdminManager adminManager;
}
