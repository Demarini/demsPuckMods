using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200019D RID: 413
public static class ServerDeploymentCoordinator
{
	// Token: 0x06000BFC RID: 3068 RVA: 0x000194C0 File Offset: 0x000176C0
	public static void Initialize()
	{
		ServerDeploymentCoordinator.eventListener.Subscribe<DedicatedServerRequested>(new Action<DedicatedServerRequested>(ServerDeploymentCoordinator.OnDedicatedServerRequested));
		ServerDeploymentCoordinator.eventListener.Subscribe<PlayerDeployServerResponded>(new Action<PlayerDeployServerResponded>(ServerDeploymentCoordinator.OnPlayerDeployServerResponded));
		ServerDeploymentCoordinator.eventListener.Subscribe<PlayerOwnedServersChanged>(new Action<PlayerOwnedServersChanged>(ServerDeploymentCoordinator.OnPlayerOwnedServersChanged));
		ServerDeploymentCoordinator.eventListener.Subscribe<DeployedServerJoinRequested>(new Action<DeployedServerJoinRequested>(ServerDeploymentCoordinator.OnDeployedServerJoinRequested));
		ServerDeploymentCoordinator.eventListener.Subscribe<ConnectionStateChanged>(new Action<ConnectionStateChanged>(ServerDeploymentCoordinator.OnConnectionStateChanged));
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x0001953B File Offset: 0x0001773B
	public static void Dispose()
	{
		Tween tween = ServerDeploymentCoordinator.joinOfferTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		ServerDeploymentCoordinator.eventListener.Dispose();
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x00019558 File Offset: 0x00017758
	private static void FollowDeployedServer()
	{
		if (GlobalStateManager.PlayerState.OwnedServers == null)
		{
			return;
		}
		PlayerOwnedServerData playerOwnedServerData = ServerDeploymentCoordinator.FindDeployedServer();
		if (playerOwnedServerData == null && !ServerDeploymentCoordinator.isDeployedServerListed)
		{
			return;
		}
		ServerDeploymentCoordinator.isDeployedServerListed = true;
		ServerPhase? serverPhase = (playerOwnedServerData != null) ? new ServerPhase?(playerOwnedServerData.phase) : null;
		if (serverPhase != null)
		{
			ServerPhase valueOrDefault = serverPhase.GetValueOrDefault();
			if (valueOrDefault <= ServerPhase.Registering)
			{
				GlobalStateManager.ServerDeploymentPhase = ServerDeploymentPhase.Starting;
				return;
			}
			if (valueOrDefault == ServerPhase.Running)
			{
				ServerDeploymentCoordinator.OfferJoin();
				return;
			}
		}
		bool flag = GlobalStateManager.ServerDeploymentPhase == ServerDeploymentPhase.Starting;
		ServerDeploymentCoordinator.StopFollowing();
		if (flag)
		{
			EventManager.Trigger<DeployedServerStartFailed>();
		}
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x000195E3 File Offset: 0x000177E3
	private static void OfferJoin()
	{
		if (GlobalStateManager.ServerDeploymentPhase == ServerDeploymentPhase.Ready)
		{
			return;
		}
		GlobalStateManager.ServerDeploymentPhase = ServerDeploymentPhase.Ready;
		ServerDeploymentCoordinator.joinOfferTween = DOVirtual.DelayedCall(10f, new TweenCallback(ServerDeploymentCoordinator.StopFollowing), true);
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x00019610 File Offset: 0x00017810
	private static void StopFollowing()
	{
		Tween tween = ServerDeploymentCoordinator.joinOfferTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		ServerDeploymentCoordinator.joinOfferTween = null;
		ServerDeploymentCoordinator.deployedServerId = null;
		ServerDeploymentCoordinator.isDeployedServerListed = false;
		GlobalStateManager.ServerDeploymentPhase = ServerDeploymentPhase.None;
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x0001963C File Offset: 0x0001783C
	private static PlayerOwnedServerData FindDeployedServer()
	{
		IReadOnlyList<PlayerOwnedServerData> ownedServers = GlobalStateManager.PlayerState.OwnedServers;
		if (ownedServers == null)
		{
			return null;
		}
		return ownedServers.FirstOrDefault((PlayerOwnedServerData server) => server.id == ServerDeploymentCoordinator.deployedServerId);
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x00019680 File Offset: 0x00017880
	private static void OnDedicatedServerRequested(DedicatedServerRequested message)
	{
		ServerDeploymentCoordinator.StopFollowing();
		GlobalStateManager.ServerDeploymentPhase = ServerDeploymentPhase.Starting;
		BackendTransportManager.Send(new PlayerDeployServerRequest
		{
			name = message.Name,
			maxPlayers = message.MaxPlayers,
			password = message.Password,
			probeId = message.ProbeId
		});
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x000196D8 File Offset: 0x000178D8
	private static void OnPlayerDeployServerResponded(PlayerDeployServerResponded message)
	{
		if (!message.Response.success)
		{
			ServerDeploymentCoordinator.StopFollowing();
			EventManager.Trigger<ServerDeployFailed>(new ServerDeployFailed(message.Response.errorData.message));
			return;
		}
		EventManager.Trigger<ServerDeployed>();
		PlayerDeployServerSuccessResponseData data = message.Response.data;
		ServerDeploymentCoordinator.deployedServerId = ((data != null) ? data.serverId : null);
		if (ServerDeploymentCoordinator.deployedServerId == null)
		{
			ServerDeploymentCoordinator.StopFollowing();
			return;
		}
		ServerDeploymentCoordinator.FollowDeployedServer();
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x00019748 File Offset: 0x00017948
	private static void OnPlayerOwnedServersChanged(PlayerOwnedServersChanged message)
	{
		if (ServerDeploymentCoordinator.deployedServerId != null)
		{
			ServerDeploymentCoordinator.FollowDeployedServer();
		}
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x00019758 File Offset: 0x00017958
	private static void OnDeployedServerJoinRequested(DeployedServerJoinRequested message)
	{
		PlayerOwnedServerData playerOwnedServerData = ServerDeploymentCoordinator.FindDeployedServer();
		EndPoint endPoint = (playerOwnedServerData != null) ? playerOwnedServerData.endPoint : null;
		if (GlobalStateManager.ServerDeploymentPhase != ServerDeploymentPhase.Ready || endPoint == null)
		{
			return;
		}
		ServerDeploymentCoordinator.StopFollowing();
		EventManager.Trigger<ServerJoinRequested>(new ServerJoinRequested(endPoint.ipAddress, endPoint.port, null));
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x000197A8 File Offset: 0x000179A8
	private static void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		Connection connection = message.NewConnectionState.Connection;
		EndPoint endPoint = (connection != null) ? connection.EndPoint : null;
		if (endPoint != null)
		{
			EndPoint a = endPoint;
			PlayerOwnedServerData playerOwnedServerData = ServerDeploymentCoordinator.FindDeployedServer();
			if (a == ((playerOwnedServerData != null) ? playerOwnedServerData.endPoint : null))
			{
				ServerDeploymentCoordinator.StopFollowing();
			}
		}
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x000197F8 File Offset: 0x000179F8
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		ServerDeploymentCoordinator.deployedServerId = null;
		ServerDeploymentCoordinator.isDeployedServerListed = false;
		ServerDeploymentCoordinator.joinOfferTween = null;
	}

	// Token: 0x0400040C RID: 1036
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x0400040D RID: 1037
	[AutoStaticsCleanup]
	private static string deployedServerId;

	// Token: 0x0400040E RID: 1038
	[AutoStaticsCleanup]
	private static bool isDeployedServerListed;

	// Token: 0x0400040F RID: 1039
	[AutoStaticsCleanup]
	private static Tween joinOfferTween;

	// Token: 0x04000410 RID: 1040
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(ServerDeploymentCoordinator.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "ServerDeploymentCoordinator");
}
