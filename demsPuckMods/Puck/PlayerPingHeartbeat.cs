using System;
using Unity.Netcode;

// Token: 0x02000360 RID: 864
public class PlayerPingHeartbeat : NetworkBehaviour
{
	// Token: 0x06001E2F RID: 7727 RVA: 0x00050B1D File Offset: 0x0004ED1D
	private void Awake()
	{
		this.player = base.GetComponent<Player>();
	}

	// Token: 0x06001E30 RID: 7728 RVA: 0x00050B2B File Offset: 0x0004ED2B
	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.ticker.Start(new Action(this.player.Server_UpdatePing));
	}

	// Token: 0x06001E31 RID: 7729 RVA: 0x00050B5C File Offset: 0x0004ED5C
	public override void OnNetworkDespawn()
	{
		this.ticker.Stop();
		base.OnNetworkDespawn();
	}

	// Token: 0x06001E33 RID: 7731 RVA: 0x00050B84 File Offset: 0x0004ED84
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06001E34 RID: 7732 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001E35 RID: 7733 RVA: 0x00050B9A File Offset: 0x0004ED9A
	protected internal override string __getTypeName()
	{
		return "PlayerPingHeartbeat";
	}

	// Token: 0x04000B32 RID: 2866
	private readonly SecondTicker ticker = new SecondTicker();

	// Token: 0x04000B33 RID: 2867
	private Player player;
}
