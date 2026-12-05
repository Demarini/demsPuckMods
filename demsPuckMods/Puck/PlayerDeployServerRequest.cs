using System;

// Token: 0x02000155 RID: 341
public class PlayerDeployServerRequest : BackendRequest<PlayerDeployServerResponse>
{
	// Token: 0x06000A51 RID: 2641 RVA: 0x000157F6 File Offset: 0x000139F6
	public PlayerDeployServerRequest() : base("playerDeployServerRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00015804 File Offset: 0x00013A04
	// (set) Token: 0x06000A53 RID: 2643 RVA: 0x0001580C File Offset: 0x00013A0C
	public string name { get; set; }

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00015815 File Offset: 0x00013A15
	// (set) Token: 0x06000A55 RID: 2645 RVA: 0x0001581D File Offset: 0x00013A1D
	public int maxPlayers { get; set; }

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06000A56 RID: 2646 RVA: 0x00015826 File Offset: 0x00013A26
	// (set) Token: 0x06000A57 RID: 2647 RVA: 0x0001582E File Offset: 0x00013A2E
	public string password { get; set; }

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x06000A58 RID: 2648 RVA: 0x00015837 File Offset: 0x00013A37
	// (set) Token: 0x06000A59 RID: 2649 RVA: 0x0001583F File Offset: 0x00013A3F
	public string probeId { get; set; }

	// Token: 0x06000A5A RID: 2650 RVA: 0x00015848 File Offset: 0x00013A48
	protected override void TriggerResponded(PlayerDeployServerResponse response)
	{
		EventManager.Trigger<PlayerDeployServerResponded>(new PlayerDeployServerResponded(this, response));
	}
}
