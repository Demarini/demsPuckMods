using System;
using UnityEngine;

// Token: 0x0200006E RID: 110
public class SpectatorController : MonoBehaviour
{
	// Token: 0x0600038A RID: 906 RVA: 0x00014A4B File Offset: 0x00012C4B
	private void Awake()
	{
		this.spectator = base.GetComponent<Spectator>();
	}

	// Token: 0x0600038B RID: 907 RVA: 0x00002111 File Offset: 0x00000311
	private void OnDestroy()
	{
	}

	// Token: 0x04000287 RID: 647
	private Spectator spectator;
}
