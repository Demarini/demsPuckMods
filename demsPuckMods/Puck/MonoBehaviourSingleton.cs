using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020001E6 RID: 486
public class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
	// Token: 0x17000127 RID: 295
	// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00044448 File Offset: 0x00042648
	public static T Instance
	{
		get
		{
			return MonoBehaviourSingleton<T>.instance;
		}
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x00044450 File Offset: 0x00042650
	public virtual void Awake()
	{
		if (MonoBehaviourSingleton<T>.instance != null && MonoBehaviourSingleton<T>.instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		if (MonoBehaviourSingleton<T>.instance == null)
		{
			MonoBehaviourSingleton<T>.instance = (this as T);
			Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x000444BA File Offset: 0x000426BA
	public void AllowSceneDestruction()
	{
		UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(base.gameObject, UnityEngine.SceneManagement.SceneManager.GetActiveScene());
	}

	// Token: 0x040008E6 RID: 2278
	private static T instance;
}
