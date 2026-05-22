using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000FF RID: 255
public class PuckManagerController : MonoBehaviour
{
	// Token: 0x0600075B RID: 1883 RVA: 0x00023E44 File Offset: 0x00022044
	private void Awake()
	{
		this.puckManager = base.GetComponent<PuckManager>();
		EventManager.AddEventListener("Event_Everyone_OnPuckPositionSpawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckPositionSpawned));
		EventManager.AddEventListener("Event_Everyone_OnPuckPositionDespawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckPositionDespawned));
		EventManager.AddEventListener("Event_Everyone_OnPuckSpawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckSpawned));
		EventManager.AddEventListener("Event_Everyone_OnPuckDespawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckDespawned));
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x00023EB8 File Offset: 0x000220B8
	private void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_Everyone_OnPuckPositionSpawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckPositionSpawned));
		EventManager.RemoveEventListener("Event_Everyone_OnPuckPositionDespawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckPositionDespawned));
		EventManager.RemoveEventListener("Event_Everyone_OnPuckSpawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckSpawned));
		EventManager.RemoveEventListener("Event_Everyone_OnPuckDespawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckDespawned));
	}

	// Token: 0x0600075D RID: 1885 RVA: 0x00023F20 File Offset: 0x00022120
	private void Event_Everyone_OnPuckPositionSpawned(Dictionary<string, object> message)
	{
		PuckPosition puckPosition = (PuckPosition)message["puckPosition"];
		this.puckManager.AddPuckPosition(puckPosition);
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x00023F4C File Offset: 0x0002214C
	private void Event_Everyone_OnPuckPositionDespawned(Dictionary<string, object> message)
	{
		PuckPosition puckPosition = (PuckPosition)message["puckPosition"];
		this.puckManager.RemovePuckPosition(puckPosition);
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x00023F78 File Offset: 0x00022178
	private void Event_Everyone_OnPuckSpawned(Dictionary<string, object> message)
	{
		Puck puck = (Puck)message["puck"];
		this.puckManager.AddPuck(puck);
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x00023FA4 File Offset: 0x000221A4
	private void Event_Everyone_OnPuckDespawned(Dictionary<string, object> message)
	{
		Puck puck = (Puck)message["puck"];
		this.puckManager.RemovePuck(puck);
	}

	// Token: 0x0400046A RID: 1130
	private PuckManager puckManager;
}
