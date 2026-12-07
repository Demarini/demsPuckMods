using System;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class NetworkBehaviourSingleton<T> : NetworkBehaviour where T : NetworkBehaviour
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static T instance;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		instance = null;
	}, "NetworkBehaviourSingleton_T_");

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

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "NetworkBehaviourSingleton`1";
	}
}
