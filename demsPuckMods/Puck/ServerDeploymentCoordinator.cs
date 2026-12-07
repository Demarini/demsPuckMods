using System;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ServerDeploymentCoordinator
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static string deployedServerId;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool isDeployedServerListed;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Tween joinOfferTween;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		deployedServerId = null;
		isDeployedServerListed = false;
		joinOfferTween = null;
	}, "ServerDeploymentCoordinator");

	public static void Initialize()
	{
		eventListener.Subscribe<DedicatedServerRequested>(OnDedicatedServerRequested);
		eventListener.Subscribe<PlayerDeployServerResponded>(OnPlayerDeployServerResponded);
		eventListener.Subscribe<PlayerOwnedServersChanged>(OnPlayerOwnedServersChanged);
		eventListener.Subscribe<DeployedServerJoinRequested>(OnDeployedServerJoinRequested);
		eventListener.Subscribe<ConnectionStateChanged>(OnConnectionStateChanged);
	}

	public static void Dispose()
	{
		joinOfferTween?.Kill();
		eventListener.Dispose();
	}

	private static void FollowDeployedServer()
	{
		if (GlobalStateManager.PlayerState.OwnedServers == null)
		{
			return;
		}
		PlayerOwnedServerData playerOwnedServerData = FindDeployedServer();
		if (playerOwnedServerData == null && !isDeployedServerListed)
		{
			return;
		}
		isDeployedServerListed = true;
		switch (playerOwnedServerData?.phase)
		{
		case ServerPhase.Deploying:
		case ServerPhase.Registering:
			GlobalStateManager.ServerDeploymentPhase = ServerDeploymentPhase.Starting;
			return;
		case ServerPhase.Running:
			OfferJoin();
			return;
		}
		bool num = GlobalStateManager.ServerDeploymentPhase == ServerDeploymentPhase.Starting;
		StopFollowing();
		if (num)
		{
			EventManager.Trigger<DeployedServerStartFailed>();
		}
	}

	private static void OfferJoin()
	{
		if (GlobalStateManager.ServerDeploymentPhase != ServerDeploymentPhase.Ready)
		{
			GlobalStateManager.ServerDeploymentPhase = ServerDeploymentPhase.Ready;
			joinOfferTween = TimeManager.Delay(BackendTimings.Current.DeployedServerJoinOfferSeconds, StopFollowing, Clock.App);
		}
	}

	private static void StopFollowing()
	{
		joinOfferTween?.Kill();
		joinOfferTween = null;
		deployedServerId = null;
		isDeployedServerListed = false;
		GlobalStateManager.ServerDeploymentPhase = ServerDeploymentPhase.None;
	}

	private static PlayerOwnedServerData FindDeployedServer()
	{
		return GlobalStateManager.PlayerState.OwnedServers?.FirstOrDefault((PlayerOwnedServerData server) => server.id == deployedServerId);
	}

	private static void OnDedicatedServerRequested(DedicatedServerRequested message)
	{
		StopFollowing();
		GlobalStateManager.ServerDeploymentPhase = ServerDeploymentPhase.Starting;
		BackendTransportManager.Send(new PlayerDeployServerRequest
		{
			name = message.Name,
			maxPlayers = message.MaxPlayers,
			password = message.Password,
			probeId = message.ProbeId
		});
	}

	private static void OnPlayerDeployServerResponded(PlayerDeployServerResponded message)
	{
		if (!message.Response.success)
		{
			StopFollowing();
			EventManager.Trigger(new ServerDeployFailed(message.Response.errorData.message));
			return;
		}
		EventManager.Trigger<ServerDeployed>();
		deployedServerId = message.Response.data?.serverId;
		if (deployedServerId == null)
		{
			StopFollowing();
		}
		else
		{
			FollowDeployedServer();
		}
	}

	private static void OnPlayerOwnedServersChanged(PlayerOwnedServersChanged message)
	{
		if (deployedServerId != null)
		{
			FollowDeployedServer();
		}
	}

	private static void OnDeployedServerJoinRequested(DeployedServerJoinRequested message)
	{
		EndPoint endPoint = FindDeployedServer()?.endPoint;
		if (GlobalStateManager.ServerDeploymentPhase == ServerDeploymentPhase.Ready && !(endPoint == null))
		{
			StopFollowing();
			EventManager.Trigger(new ServerJoinRequested(endPoint.ipAddress, endPoint.port));
		}
	}

	private static void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		EndPoint endPoint = message.NewConnectionState.Connection?.EndPoint;
		if (endPoint != null && endPoint == FindDeployedServer()?.endPoint)
		{
			StopFollowing();
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		deployedServerId = null;
		isDeployedServerListed = false;
		joinOfferTween = null;
	}
}
