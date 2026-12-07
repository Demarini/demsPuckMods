using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public struct SteamTimings
{
	public static readonly SteamTimings Default = new SteamTimings
	{
		InitializationRetryDelaySeconds = 5f,
		WebApiTicketTimeoutSeconds = 10f,
		WebApiTicketRetryDelaySeconds = 3f,
		WebApiTicketReplacement = new BackoffDelays(2f, 30f),
		FriendInviteCooldownSeconds = 3f
	};

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		Current = Default;
	}, "SteamTimings");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static SteamTimings Current { get; set; } = Default;

	public float InitializationRetryDelaySeconds { get; init; }

	public float WebApiTicketTimeoutSeconds { get; init; }

	public float WebApiTicketRetryDelaySeconds { get; init; }

	public BackoffDelays WebApiTicketReplacement { get; init; }

	public float FriendInviteCooldownSeconds { get; init; }

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		Current = Default;
	}
}
