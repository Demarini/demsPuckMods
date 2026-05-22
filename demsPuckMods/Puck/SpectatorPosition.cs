using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200006B RID: 107
public class SpectatorPosition : MonoBehaviour
{
	// Token: 0x0600037C RID: 892 RVA: 0x00014746 File Offset: 0x00012946
	private void Start()
	{
		EventManager.TriggerEvent("Event_OnSpectatorPositionSpawned", new Dictionary<string, object>
		{
			{
				"spectatorPosition",
				this
			}
		});
	}

	// Token: 0x0600037D RID: 893 RVA: 0x00014763 File Offset: 0x00012963
	private void OnDestroy()
	{
		EventManager.TriggerEvent("Event_OnSpectatorPositionDespawned", new Dictionary<string, object>
		{
			{
				"spectatorPosition",
				this
			}
		});
	}

	// Token: 0x0600037E RID: 894 RVA: 0x00014780 File Offset: 0x00012980
	private void OnDrawGizmos()
	{
		if (!Application.isEditor)
		{
			return;
		}
		Gizmos.color = Color.white;
		Gizmos.DrawLine(base.transform.position, base.transform.position + Vector3.up * 0.5f);
	}
}
