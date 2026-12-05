using System;

// Token: 0x0200015F RID: 351
public class ServerUnauthenticateRequest : BackendRequest<ServerUnauthenticateResponse>
{
	// Token: 0x06000A84 RID: 2692 RVA: 0x000159EB File Offset: 0x00013BEB
	public ServerUnauthenticateRequest() : base("serverUnauthenticateRequest", BackendIdentity.Anonymous)
	{
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x000159F9 File Offset: 0x00013BF9
	protected override void TriggerResponded(ServerUnauthenticateResponse response)
	{
		EventManager.Trigger<ServerUnauthenticateResponded>(new ServerUnauthenticateResponded(this, response));
	}
}
