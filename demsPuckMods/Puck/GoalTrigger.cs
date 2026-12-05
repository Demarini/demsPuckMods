using System;
using UnityEngine;

// Token: 0x02000258 RID: 600
public class GoalTrigger : MonoBehaviour
{
	// Token: 0x06001302 RID: 4866 RVA: 0x0002C9BC File Offset: 0x0002ABBC
	private void OnTriggerEnter(Collider collider)
	{
		Puck componentInParent = collider.GetComponentInParent<Puck>();
		if (!componentInParent)
		{
			return;
		}
		this.goal.Server_ReportPuckEntered(componentInParent);
	}

	// Token: 0x040006D1 RID: 1745
	[Header("References")]
	[SerializeField]
	private Goal goal;
}
