using System;
using Unity.Netcode;

// Token: 0x020003BB RID: 955
public class PuckPosition : NetworkBehaviour
{
	// Token: 0x060021A7 RID: 8615 RVA: 0x0005B550 File Offset: 0x00059750
	protected override void OnNetworkPostSpawn()
	{
		PuckRegistry.AddPosition(this);
		base.OnNetworkPostSpawn();
	}

	// Token: 0x060021A8 RID: 8616 RVA: 0x0005B55E File Offset: 0x0005975E
	public override void OnNetworkDespawn()
	{
		PuckRegistry.RemovePosition(this);
		base.OnNetworkDespawn();
	}

	// Token: 0x060021AA RID: 8618 RVA: 0x0005B574 File Offset: 0x00059774
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x060021AB RID: 8619 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x060021AC RID: 8620 RVA: 0x0005B58A File Offset: 0x0005978A
	protected internal override string __getTypeName()
	{
		return "PuckPosition";
	}

	// Token: 0x04000D35 RID: 3381
	public GamePhase Phase;
}
