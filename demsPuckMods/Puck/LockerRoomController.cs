using System;
using UnityEngine;

// Token: 0x0200001A RID: 26
public class LockerRoomController : MonoBehaviour
{
	// Token: 0x0600008C RID: 140 RVA: 0x000039A8 File Offset: 0x00001BA8
	private void Awake()
	{
		this.lockerRoom = base.GetComponent<LockerRoom>();
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00002111 File Offset: 0x00000311
	private void OnDestroy()
	{
	}

	// Token: 0x0400003F RID: 63
	private LockerRoom lockerRoom;
}
