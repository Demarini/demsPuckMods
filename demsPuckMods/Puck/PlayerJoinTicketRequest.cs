using System;
using System.Text.Json.Serialization;

// Token: 0x02000156 RID: 342
public class PlayerJoinTicketRequest : BackendRequest<PlayerJoinTicketResponse>
{
	// Token: 0x06000A5B RID: 2651 RVA: 0x00015856 File Offset: 0x00013A56
	public PlayerJoinTicketRequest() : base("playerJoinTicketRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x06000A5C RID: 2652 RVA: 0x000154F1 File Offset: 0x000136F1
	[JsonIgnore]
	public override bool CanTimeOut
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x06000A5D RID: 2653 RVA: 0x00015864 File Offset: 0x00013A64
	// (set) Token: 0x06000A5E RID: 2654 RVA: 0x0001586C File Offset: 0x00013A6C
	public string ipAddress { get; set; }

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x06000A5F RID: 2655 RVA: 0x00015875 File Offset: 0x00013A75
	// (set) Token: 0x06000A60 RID: 2656 RVA: 0x0001587D File Offset: 0x00013A7D
	public ushort port { get; set; }

	// Token: 0x06000A61 RID: 2657 RVA: 0x00015886 File Offset: 0x00013A86
	protected override void TriggerResponded(PlayerJoinTicketResponse response)
	{
		EventManager.Trigger<PlayerJoinTicketResponded>(new PlayerJoinTicketResponded(this, response));
	}
}
