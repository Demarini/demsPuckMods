using System;

// Token: 0x02000150 RID: 336
public class PlayerSetMaxRttRequest : BackendRequest<PlayerSetMaxRttResponse>
{
	// Token: 0x06000A40 RID: 2624 RVA: 0x00015733 File Offset: 0x00013933
	public PlayerSetMaxRttRequest() : base("playerSetMaxRttRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x06000A41 RID: 2625 RVA: 0x00015741 File Offset: 0x00013941
	// (set) Token: 0x06000A42 RID: 2626 RVA: 0x00015749 File Offset: 0x00013949
	public int maxRtt { get; set; }

	// Token: 0x06000A43 RID: 2627 RVA: 0x00015752 File Offset: 0x00013952
	protected override void TriggerResponded(PlayerSetMaxRttResponse response)
	{
		EventManager.Trigger<PlayerSetMaxRttResponded>(new PlayerSetMaxRttResponded(this, response));
	}
}
