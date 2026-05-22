using System;
using UnityEngine;

// Token: 0x02000072 RID: 114
public class SynchronizedObjectController : MonoBehaviour
{
	// Token: 0x060003BC RID: 956 RVA: 0x0001587D File Offset: 0x00013A7D
	private void Awake()
	{
		this.synchronizedObject = base.GetComponent<SynchronizedObject>();
	}

	// Token: 0x040002A3 RID: 675
	private SynchronizedObject synchronizedObject;
}
