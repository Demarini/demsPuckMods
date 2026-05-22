using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200010D RID: 269
public class ReplayManagerController : MonoBehaviour
{
	// Token: 0x06000769 RID: 1897 RVA: 0x00024091 File Offset: 0x00022291
	private void Awake()
	{
		this.replayManager = base.GetComponent<ReplayManager>();
		EventManager.AddEventListener("Event_Server_OnServerStopped", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStopped));
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x000240B5 File Offset: 0x000222B5
	private void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_Server_OnServerStopped", new Action<Dictionary<string, object>>(this.Event_Server_OnServerStopped));
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x000240CD File Offset: 0x000222CD
	private void Event_Server_OnServerStopped(Dictionary<string, object> message)
	{
		this.replayManager.Server_StopReplaying();
		this.replayManager.Server_StopRecording();
	}

	// Token: 0x0400049F RID: 1183
	private ReplayManager replayManager;
}
