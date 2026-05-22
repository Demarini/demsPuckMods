using System;
using UnityEngine;

// Token: 0x02000020 RID: 32
public class PlayerPositionController : MonoBehaviour
{
	// Token: 0x060000B9 RID: 185 RVA: 0x0000413A File Offset: 0x0000233A
	private void Awake()
	{
		this.playerPosition = base.GetComponent<PlayerPosition>();
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00002111 File Offset: 0x00000311
	public void Start()
	{
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00002111 File Offset: 0x00000311
	private void OnDestroy()
	{
	}

	// Token: 0x04000053 RID: 83
	private PlayerPosition playerPosition;
}
