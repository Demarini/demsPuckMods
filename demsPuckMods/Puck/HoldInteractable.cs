using System;
using UnityEngine;

// Token: 0x020002AA RID: 682
public abstract class HoldInteractable : MonoBehaviour
{
	// Token: 0x14000022 RID: 34
	// (add) Token: 0x0600160F RID: 5647 RVA: 0x00035A60 File Offset: 0x00033C60
	// (remove) Token: 0x06001610 RID: 5648 RVA: 0x00035A98 File Offset: 0x00033C98
	public event Action Completed;

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x06001611 RID: 5649
	public abstract string Label { get; }

	// Token: 0x17000385 RID: 901
	// (get) Token: 0x06001612 RID: 5650 RVA: 0x00031BCF File Offset: 0x0002FDCF
	public virtual Vector3 Anchor
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x000154F1 File Offset: 0x000136F1
	public virtual bool CanHold(Player player)
	{
		return true;
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x00035ACD File Offset: 0x00033CCD
	public void Complete()
	{
		Action completed = this.Completed;
		if (completed == null)
		{
			return;
		}
		completed();
	}
}
