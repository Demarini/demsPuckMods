using System;
using UnityEngine;

// Token: 0x02000167 RID: 359
public class UIViewController<T> : MonoBehaviour where T : UIView
{
	// Token: 0x06000ABE RID: 2750 RVA: 0x00033056 File Offset: 0x00031256
	public virtual void Awake()
	{
		this.uiView = base.GetComponent<T>();
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x00002111 File Offset: 0x00000311
	public virtual void OnDestroy()
	{
	}

	// Token: 0x0400064D RID: 1613
	private T uiView;
}
