using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class PatreonLinkCoordinator
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static PlayerStartPatreonLinkRequest pendingStartRequest;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		pendingStartRequest = null;
	}, "PatreonLinkCoordinator");

	public static void Initialize()
	{
		eventListener.Subscribe<PatreonLinkStartRequested>(OnPatreonLinkStartRequested);
		eventListener.Subscribe<PatreonLinkCancelRequested>(OnPatreonLinkCancelRequested);
		eventListener.Subscribe<PatreonUnlinkRequested>(OnPatreonUnlinkRequested);
		eventListener.Subscribe<PlayerStartPatreonLinkResponded>(OnPlayerStartPatreonLinkResponded);
		eventListener.Subscribe<PlayerRemovePatreonLinkResponded>(OnPlayerRemovePatreonLinkResponded);
		eventListener.Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static void StopLinking()
	{
		pendingStartRequest = null;
		GlobalStateManager.PatreonLinkPhase = PatreonLinkPhase.None;
	}

	private static void OnPatreonLinkStartRequested(PatreonLinkStartRequested message)
	{
		if (GlobalStateManager.PatreonLinkPhase != PatreonLinkPhase.Starting)
		{
			GlobalStateManager.PatreonLinkPhase = PatreonLinkPhase.Starting;
			pendingStartRequest = new PlayerStartPatreonLinkRequest();
			BackendTransportManager.Send(pendingStartRequest);
		}
	}

	private static void OnPatreonLinkCancelRequested(PatreonLinkCancelRequested message)
	{
		if (PatreonLinkUtils.IsLinking(GlobalStateManager.PatreonLinkPhase))
		{
			StopLinking();
		}
	}

	private static void OnPatreonUnlinkRequested(PatreonUnlinkRequested message)
	{
		if (GlobalStateManager.PatreonLinkPhase != PatreonLinkPhase.Unlinking)
		{
			GlobalStateManager.PatreonLinkPhase = PatreonLinkPhase.Unlinking;
			BackendTransportManager.Send(new PlayerRemovePatreonLinkRequest());
		}
	}

	private static void OnPlayerStartPatreonLinkResponded(PlayerStartPatreonLinkResponded message)
	{
		if (message.Request == pendingStartRequest)
		{
			pendingStartRequest = null;
			if (!message.Response.success)
			{
				GlobalStateManager.PatreonLinkPhase = PatreonLinkPhase.None;
				EventManager.Trigger(new PatreonLinkStartFailed(message.Response.errorData.message));
			}
			else
			{
				GlobalStateManager.PatreonLinkPhase = PatreonLinkPhase.Waiting;
				EventManager.Trigger(new ExternalLinkOpenRequested(message.Response.data.url));
			}
		}
	}

	private static void OnPlayerRemovePatreonLinkResponded(PlayerRemovePatreonLinkResponded message)
	{
		if (GlobalStateManager.PatreonLinkPhase == PatreonLinkPhase.Unlinking)
		{
			GlobalStateManager.PatreonLinkPhase = PatreonLinkPhase.None;
			if (!message.Response.success)
			{
				EventManager.Trigger(new PatreonUnlinkFailed(message.Response.errorData.message));
			}
		}
	}

	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		PlayerData newPlayerData = message.NewPlayerData;
		bool flag = newPlayerData == null || newPlayerData.patreonLink != null;
		if (PatreonLinkUtils.IsLinking(GlobalStateManager.PatreonLinkPhase) && flag)
		{
			StopLinking();
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		pendingStartRequest = null;
	}
}
