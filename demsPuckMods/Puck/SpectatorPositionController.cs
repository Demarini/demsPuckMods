using System;
using UnityEngine;

// Token: 0x0200006C RID: 108
public class SpectatorPositionController : MonoBehaviour
{
	// Token: 0x06000380 RID: 896 RVA: 0x000147CE File Offset: 0x000129CE
	private void Awake()
	{
		this.spectatorPosition = base.GetComponent<SpectatorPosition>();
	}

	// Token: 0x06000381 RID: 897 RVA: 0x00002111 File Offset: 0x00000311
	public void Start()
	{
	}

	// Token: 0x06000382 RID: 898 RVA: 0x00002111 File Offset: 0x00000311
	private void OnDestroy()
	{
	}

	// Token: 0x0400027D RID: 637
	private SpectatorPosition spectatorPosition;
}
