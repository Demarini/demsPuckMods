using System;

// Token: 0x02000158 RID: 344
public class PlayerGetProbesRequest : BackendQuery<PlayerGetProbesResponse>
{
	// Token: 0x06000A64 RID: 2660 RVA: 0x000158B0 File Offset: 0x00013AB0
	public PlayerGetProbesRequest() : base("playerGetProbesRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x06000A65 RID: 2661 RVA: 0x000158BE File Offset: 0x00013ABE
	protected override void TriggerResponded(PlayerGetProbesResponse response)
	{
		EventManager.Trigger<PlayerGetProbesResponded>(new PlayerGetProbesResponded(this, response));
	}
}
