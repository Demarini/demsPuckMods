using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020001B7 RID: 439
public static class CameraManager
{
	// Token: 0x06000CCB RID: 3275 RVA: 0x0001B678 File Offset: 0x00019878
	public static void Initialize()
	{
		CameraManager.eventListener.Subscribe<BaseCameraStarted>(new Action<BaseCameraStarted>(CameraManager.OnBaseCameraStarted));
		CameraManager.eventListener.Subscribe<BaseCameraDestroyed>(new Action<BaseCameraDestroyed>(CameraManager.OnBaseCameraDestroyed));
		CameraManager.eventListener.Subscribe<SceneLoaded>(new Action<SceneLoaded>(CameraManager.OnSceneLoaded));
		CameraManager.eventListener.Subscribe<PlayerSpawned>(new Action<PlayerSpawned>(CameraManager.OnPlayerSpawned));
		CameraManager.eventListener.Subscribe<PlayerGameStateChanged>(new Action<PlayerGameStateChanged>(CameraManager.OnPlayerGameStateChanged));
	}

	// Token: 0x06000CCC RID: 3276 RVA: 0x0001B6F3 File Offset: 0x000198F3
	public static void Dispose()
	{
		CameraManager.DisableAllCameras();
		CameraManager.cameras.Clear();
		CameraManager.eventListener.Dispose();
	}

	// Token: 0x06000CCD RID: 3277 RVA: 0x0001B70E File Offset: 0x0001990E
	private static void RegisterCamera(BaseCamera camera)
	{
		if (CameraManager.cameras.Contains(camera))
		{
			return;
		}
		CameraManager.cameras.Add(camera);
		EventManager.Trigger<CameraRegistered>(new CameraRegistered(camera));
		if (CameraManager.IsActiveCamera(camera))
		{
			CameraManager.EnableCamera(camera);
		}
	}

	// Token: 0x06000CCE RID: 3278 RVA: 0x0001B742 File Offset: 0x00019942
	private static void UnregisterCamera(BaseCamera camera)
	{
		if (CameraManager.cameras.Contains(camera))
		{
			CameraManager.cameras.Remove(camera);
		}
		EventManager.Trigger<CameraUnregistered>(new CameraUnregistered(camera));
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x0001B768 File Offset: 0x00019968
	public static BaseCamera GetActiveCamera()
	{
		return CameraManager.cameras.Find((BaseCamera camera) => CameraManager.IsActiveCamera(camera));
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x0001B794 File Offset: 0x00019994
	private static void SetActiveCamera(GameCameraType type, ulong? ownerClientId = null)
	{
		CameraManager.Logger.Info(string.Format("Setting active camera to type {0}", type));
		CameraManager.activeCameraType = type;
		CameraManager.activeCameraOwnerClientId = ownerClientId;
		BaseCamera activeCamera = CameraManager.GetActiveCamera();
		if (activeCamera != null)
		{
			CameraManager.EnableCamera(activeCamera);
		}
	}

	// Token: 0x06000CD1 RID: 3281 RVA: 0x0001B7DC File Offset: 0x000199DC
	private static bool IsActiveCamera(BaseCamera camera)
	{
		if (CameraManager.activeCameraType != camera.Type)
		{
			return false;
		}
		if (CameraManager.activeCameraOwnerClientId != null)
		{
			ulong? num = CameraManager.activeCameraOwnerClientId;
			ulong ownerClientId = camera.OwnerClientId;
			return num.GetValueOrDefault() == ownerClientId & num != null;
		}
		return true;
	}

	// Token: 0x06000CD2 RID: 3282 RVA: 0x0001B825 File Offset: 0x00019A25
	private static void EnableCamera(BaseCamera camera)
	{
		if (camera.IsEnabled)
		{
			return;
		}
		CameraManager.DisableAllCameras();
		CameraManager.Logger.Info(string.Format("Enabling camera of type {0}", camera.Type));
		camera.Enable();
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x0001B85B File Offset: 0x00019A5B
	private static void DisableCamera(BaseCamera camera)
	{
		if (!camera.IsEnabled)
		{
			return;
		}
		CameraManager.Logger.Info(string.Format("Disabling camera of type {0}", camera.Type));
		camera.Disable();
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x0001B88C File Offset: 0x00019A8C
	private static void DisableAllCameras()
	{
		foreach (BaseCamera camera in CameraManager.cameras)
		{
			CameraManager.DisableCamera(camera);
		}
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x0001B8DC File Offset: 0x00019ADC
	private static void ActivateCameraForPlayerGameState(Player player)
	{
		PlayerGameState gameState = player.GameState;
		switch (gameState.Phase)
		{
		case PlayerPhase.TeamSelect:
			CameraManager.SetActiveCamera(GameCameraType.Cinematic, null);
			return;
		case PlayerPhase.PositionSelect:
			if (gameState.Team == PlayerTeam.Blue)
			{
				CameraManager.SetActiveCamera(GameCameraType.BluePositionSelection, null);
				return;
			}
			if (gameState.Team == PlayerTeam.Red)
			{
				CameraManager.SetActiveCamera(GameCameraType.RedPositionSelection, null);
				return;
			}
			CameraManager.SetActiveCamera(GameCameraType.Cinematic, null);
			return;
		case PlayerPhase.Play:
			CameraManager.SetActiveCamera(GameCameraType.Player, new ulong?(player.OwnerClientId));
			return;
		case PlayerPhase.Replay:
			CameraManager.SetActiveCamera(GameCameraType.Replay, null);
			return;
		case PlayerPhase.Spectate:
			CameraManager.SetActiveCamera(GameCameraType.Spectator, new ulong?(player.OwnerClientId));
			return;
		default:
			CameraManager.SetActiveCamera(GameCameraType.Cinematic, null);
			return;
		}
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x0001B9AD File Offset: 0x00019BAD
	private static void OnBaseCameraStarted(BaseCameraStarted eventParams)
	{
		CameraManager.RegisterCamera(eventParams.BaseCamera);
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x0001B9BB File Offset: 0x00019BBB
	private static void OnBaseCameraDestroyed(BaseCameraDestroyed eventParams)
	{
		CameraManager.UnregisterCamera(eventParams.BaseCamera);
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x0001B9CC File Offset: 0x00019BCC
	private static void OnSceneLoaded(SceneLoaded eventParams)
	{
		if (eventParams.Scene.name == "locker_room")
		{
			CameraManager.SetActiveCamera(GameCameraType.LockerRoom, null);
		}
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x0001BA04 File Offset: 0x00019C04
	private static void OnPlayerSpawned(PlayerSpawned eventParams)
	{
		Player player = eventParams.Player;
		if (!player.IsLocalPlayer)
		{
			return;
		}
		CameraManager.ActivateCameraForPlayerGameState(player);
	}

	// Token: 0x06000CDA RID: 3290 RVA: 0x0001BA28 File Offset: 0x00019C28
	private static void OnPlayerGameStateChanged(PlayerGameStateChanged eventParams)
	{
		Player player = eventParams.Player;
		PlayerGameState oldGameState = eventParams.OldGameState;
		PlayerGameState newGameState = eventParams.NewGameState;
		if (!player.IsLocalPlayer)
		{
			return;
		}
		if (oldGameState.Phase == newGameState.Phase && oldGameState.Team == newGameState.Team)
		{
			return;
		}
		CameraManager.ActivateCameraForPlayerGameState(player);
	}

	// Token: 0x06000CDB RID: 3291 RVA: 0x0001BA79 File Offset: 0x00019C79
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		CameraManager.activeCameraType = GameCameraType.None;
		CameraManager.activeCameraOwnerClientId = null;
	}

	// Token: 0x0400046B RID: 1131
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("CameraManager");

	// Token: 0x0400046C RID: 1132
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x0400046D RID: 1133
	[NoAutoStaticsCleanup]
	private static List<BaseCamera> cameras = new List<BaseCamera>();

	// Token: 0x0400046E RID: 1134
	[AutoStaticsCleanup]
	private static GameCameraType activeCameraType = GameCameraType.None;

	// Token: 0x0400046F RID: 1135
	[AutoStaticsCleanup]
	private static ulong? activeCameraOwnerClientId = null;

	// Token: 0x04000470 RID: 1136
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(CameraManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "CameraManager");
}
