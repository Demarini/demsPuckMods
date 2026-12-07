using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static T instance;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		instance = null;
	}, "MonoBehaviourSingleton_T_");

	public virtual void Awake()
	{
		if (instance != null && instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else if (instance == null)
		{
			instance = this as T;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		instance = null;
	}
}
