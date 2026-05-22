using System;
using Unity.Netcode;

// Token: 0x02000061 RID: 97
public class PuckController : NetworkBehaviour
{
	// Token: 0x06000343 RID: 835 RVA: 0x000138BF File Offset: 0x00011ABF
	private void Awake()
	{
		this.puck = base.GetComponent<Puck>();
	}

	// Token: 0x06000344 RID: 836 RVA: 0x000138CD File Offset: 0x00011ACD
	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();
	}

	// Token: 0x06000345 RID: 837 RVA: 0x000138D5 File Offset: 0x00011AD5
	public override void OnNetworkDespawn()
	{
		base.OnNetworkDespawn();
	}

	// Token: 0x06000347 RID: 839 RVA: 0x000138E0 File Offset: 0x00011AE0
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06000348 RID: 840 RVA: 0x000021FA File Offset: 0x000003FA
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06000349 RID: 841 RVA: 0x000138F6 File Offset: 0x00011AF6
	protected internal override string __getTypeName()
	{
		return "PuckController";
	}

	// Token: 0x0400024F RID: 591
	private Puck puck;
}
