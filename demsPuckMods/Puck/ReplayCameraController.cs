using System;
using System.Collections.Generic;

// Token: 0x02000064 RID: 100
public class ReplayCameraController : BaseCameraController
{
	// Token: 0x06000355 RID: 853 RVA: 0x00013B01 File Offset: 0x00011D01
	public override void Awake()
	{
		base.Awake();
		this.replayCamera = base.GetComponent<ReplayCamera>();
		EventManager.AddEventListener("Event_Everyone_OnPuckSpawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckSpawned));
	}

	// Token: 0x06000356 RID: 854 RVA: 0x00013B2B File Offset: 0x00011D2B
	public override void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_Everyone_OnPuckSpawned", new Action<Dictionary<string, object>>(this.Event_Everyone_OnPuckSpawned));
		base.OnDestroy();
	}

	// Token: 0x06000357 RID: 855 RVA: 0x00013B4C File Offset: 0x00011D4C
	private void Event_Everyone_OnPuckSpawned(Dictionary<string, object> message)
	{
		Puck puck = (Puck)message["puck"];
		this.replayCamera.Target = puck.transform;
	}

	// Token: 0x04000258 RID: 600
	private ReplayCamera replayCamera;
}
