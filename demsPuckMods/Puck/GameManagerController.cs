using System;
using UnityEngine;

// Token: 0x020000A8 RID: 168
public class GameManagerController : MonoBehaviour
{
	// Token: 0x0600056C RID: 1388 RVA: 0x0001DD5F File Offset: 0x0001BF5F
	private void Awake()
	{
		this.gameManager = base.GetComponent<GameManager>();
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x00002111 File Offset: 0x00000311
	private void OnDestroy()
	{
	}

	// Token: 0x04000357 RID: 855
	private GameManager gameManager;
}
