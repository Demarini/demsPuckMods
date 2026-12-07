using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public struct ServerHostingTimings
{
	public static readonly ServerHostingTimings Default = new ServerHostingTimings
	{
		DeploymentEmptyTimeoutSeconds = 60f,
		DeploymentAuthenticationTimeoutSeconds = 60f,
		AuthenticationRetry = new BackoffDelays(10f, 60f),
		ModReadinessTimeoutSeconds = 300f,
		KickTimeoutSeconds = 60f
	};

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		Current = Default;
	}, "ServerHostingTimings");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static ServerHostingTimings Current { get; set; } = Default;

	public float DeploymentEmptyTimeoutSeconds { get; init; }

	public float DeploymentAuthenticationTimeoutSeconds { get; init; }

	public BackoffDelays AuthenticationRetry { get; init; }

	public float ModReadinessTimeoutSeconds { get; init; }

	public float KickTimeoutSeconds { get; init; }

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		Current = Default;
	}
}
