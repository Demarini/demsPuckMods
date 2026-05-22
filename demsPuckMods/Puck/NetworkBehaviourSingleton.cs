using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020001E8 RID: 488
public class NetworkBehaviourSingleton<T> : NetworkBehaviour where T : NetworkBehaviour
{
	// Token: 0x17000128 RID: 296
	// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00044550 File Offset: 0x00042750
	public static T Instance
	{
		get
		{
			return NetworkBehaviourSingleton<T>.instance;
		}
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x00044558 File Offset: 0x00042758
	public virtual void Awake()
	{
		if (NetworkBehaviourSingleton<T>.instance != null && NetworkBehaviourSingleton<T>.instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		if (NetworkBehaviourSingleton<T>.instance == null)
		{
			NetworkBehaviourSingleton<T>.instance = (this as T);
			Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	// Token: 0x06000E8B RID: 3723 RVA: 0x000444BA File Offset: 0x000426BA
	public void AllowSceneDestruction()
	{
		UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(base.gameObject, UnityEngine.SceneManagement.SceneManager.GetActiveScene());
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x000445C4 File Offset: 0x000427C4
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x000021FA File Offset: 0x000003FA
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x000445DA File Offset: 0x000427DA
	protected internal override string __getTypeName()
	{
		return "NetworkBehaviourSingleton`1";
	}

	// Token: 0x040008EA RID: 2282
	private static T instance;
}
