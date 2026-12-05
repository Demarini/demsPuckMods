using System;
using UnityEngine;

// Token: 0x02000049 RID: 73
public class CrowdPosition : MonoBehaviour
{
	// Token: 0x06000201 RID: 513 RVA: 0x0000670A File Offset: 0x0000490A
	private void Start()
	{
		EventManager.Trigger<CrowdPositionSpawned>(new CrowdPositionSpawned(this));
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00006717 File Offset: 0x00004917
	private void OnDestroy()
	{
		EventManager.Trigger<CrowdPositionDespawned>(new CrowdPositionDespawned(this));
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00006724 File Offset: 0x00004924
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
