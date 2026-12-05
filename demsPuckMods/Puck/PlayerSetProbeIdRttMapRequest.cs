using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

// Token: 0x0200014F RID: 335
public class PlayerSetProbeIdRttMapRequest : BackendRequest<PlayerSetProbeIdRttMapResponse>
{
	// Token: 0x06000A3A RID: 2618 RVA: 0x000156F5 File Offset: 0x000138F5
	public PlayerSetProbeIdRttMapRequest() : base("playerSetProbeIdRttMapRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00015703 File Offset: 0x00013903
	// (set) Token: 0x06000A3C RID: 2620 RVA: 0x0001570B File Offset: 0x0001390B
	public IReadOnlyDictionary<string, int> probeIdRttMap { get; set; }

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00015714 File Offset: 0x00013914
	// (set) Token: 0x06000A3E RID: 2622 RVA: 0x0001571C File Offset: 0x0001391C
	[JsonIgnore]
	public string GroupId { get; set; }

	// Token: 0x06000A3F RID: 2623 RVA: 0x00015725 File Offset: 0x00013925
	protected override void TriggerResponded(PlayerSetProbeIdRttMapResponse response)
	{
		EventManager.Trigger<PlayerSetProbeIdRttMapResponded>(new PlayerSetProbeIdRttMapResponded(this, response));
	}
}
