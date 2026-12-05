using System;
using System.Text.Json.Serialization;

// Token: 0x0200015C RID: 348
public class PlayerGetServerBrowserEndPointsRequest : BackendQuery<ServerBrowserEndPointsResponse>
{
	// Token: 0x06000A71 RID: 2673 RVA: 0x00015931 File Offset: 0x00013B31
	public PlayerGetServerBrowserEndPointsRequest() : base("playerGetServerBrowserEndPointsRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06000A72 RID: 2674 RVA: 0x000154F1 File Offset: 0x000136F1
	[JsonIgnore]
	public override bool ReusesRecentAnswer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000A73 RID: 2675 RVA: 0x0001593F File Offset: 0x00013B3F
	protected override void TriggerResponded(ServerBrowserEndPointsResponse response)
	{
		EventManager.Trigger<PlayerGetServerBrowserEndPointsResponded>(new PlayerGetServerBrowserEndPointsResponded(this, response));
	}
}
