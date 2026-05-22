using System;
using System.Collections.Generic;
using Unity.Netcode;

// Token: 0x0200005C RID: 92
public class PuckPosition : NetworkBehaviour
{
	// Token: 0x0600030E RID: 782 RVA: 0x00012D76 File Offset: 0x00010F76
	protected override void OnNetworkPostSpawn()
	{
		EventManager.TriggerEvent("Event_Everyone_OnPuckPositionSpawned", new Dictionary<string, object>
		{
			{
				"puckPosition",
				this
			}
		});
		base.OnNetworkPostSpawn();
	}

	// Token: 0x0600030F RID: 783 RVA: 0x00012D99 File Offset: 0x00010F99
	public override void OnNetworkDespawn()
	{
		EventManager.TriggerEvent("Event_Everyone_OnPuckPositionDespawned", new Dictionary<string, object>
		{
			{
				"puckPosition",
				this
			}
		});
		base.OnNetworkDespawn();
	}

	// Token: 0x06000311 RID: 785 RVA: 0x00012DBC File Offset: 0x00010FBC
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06000312 RID: 786 RVA: 0x000021FA File Offset: 0x000003FA
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06000313 RID: 787 RVA: 0x00012DD2 File Offset: 0x00010FD2
	protected internal override string __getTypeName()
	{
		return "PuckPosition";
	}

	// Token: 0x04000225 RID: 549
	public GamePhase Phase;
}
