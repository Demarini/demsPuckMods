using System;
using UnityEngine;

// Token: 0x0200039B RID: 923
[RequireComponent(typeof(Prop))]
public class PropRemoval : HoldInteractable
{
	// Token: 0x17000516 RID: 1302
	// (get) Token: 0x0600204B RID: 8267 RVA: 0x00056EBE File Offset: 0x000550BE
	public override string Label
	{
		get
		{
			return "HOLD {Use} TO REMOVE";
		}
	}

	// Token: 0x17000517 RID: 1303
	// (get) Token: 0x0600204C RID: 8268 RVA: 0x00056EC5 File Offset: 0x000550C5
	public override Vector3 Anchor
	{
		get
		{
			return this.prop.Top;
		}
	}

	// Token: 0x0600204D RID: 8269 RVA: 0x00056ED2 File Offset: 0x000550D2
	private void Awake()
	{
		this.prop = base.GetComponent<Prop>();
		base.Completed += this.OnCompleted;
	}

	// Token: 0x0600204E RID: 8270 RVA: 0x00056EF2 File Offset: 0x000550F2
	public override bool CanHold(Player player)
	{
		return base.CanHold(player) && PlayerPropUtils.CanDespawn(player, this.prop);
	}

	// Token: 0x0600204F RID: 8271 RVA: 0x00056F0B File Offset: 0x0005510B
	private void OnCompleted()
	{
		EventManager.Trigger<OwnPropDespawnRequested>(new OwnPropDespawnRequested(this.prop));
	}

	// Token: 0x04000C5F RID: 3167
	private Prop prop;
}
