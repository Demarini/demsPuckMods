using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public struct BackendTimings
{
	public static readonly BackendTimings Default = new BackendTimings
	{
		RequestTimeoutSeconds = 10f,
		DataMaxAgeSeconds = 60f,
		StatisticsRetry = new BackoffDelays(2f, 60f),
		MatchPlayerJoinTimeoutSeconds = 60f,
		MatchAutoJoinDelaySeconds = 10,
		DeployedServerJoinOfferSeconds = 10f,
		UnreachableSearchTimeoutSeconds = 10f,
		WebSocketConnectionTimeoutSeconds = 5f,
		WebSocketReconnect = new BackoffDelays(0.5f, 30f)
	};

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		Current = Default;
	}, "BackendTimings");

	[AutoStaticsCleanup]
	public static BackendTimings Current { get; set; } = Default;

	public float RequestTimeoutSeconds { get; init; }

	public float DataMaxAgeSeconds { get; init; }

	public BackoffDelays StatisticsRetry { get; init; }

	public float MatchPlayerJoinTimeoutSeconds { get; init; }

	public int MatchAutoJoinDelaySeconds { get; init; }

	public float DeployedServerJoinOfferSeconds { get; init; }

	public float UnreachableSearchTimeoutSeconds { get; init; }

	public float WebSocketConnectionTimeoutSeconds { get; init; }

	public BackoffDelays WebSocketReconnect { get; init; }

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		Current = Default;
	}
}
