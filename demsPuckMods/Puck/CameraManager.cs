using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class CameraManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("CameraManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static List<BaseCamera> cameras = new List<BaseCamera>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static GameCameraType activeCameraType = GameCameraType.None;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ulong? activeCameraOwnerClientId = null;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		activeCameraType = GameCameraType.None;
		activeCameraOwnerClientId = null;
	}, "CameraManager");

	public static void Initialize()
	{
		eventListener.Subscribe<BaseCameraStarted>(OnBaseCameraStarted);
		eventListener.Subscribe<BaseCameraDestroyed>(OnBaseCameraDestroyed);
		eventListener.Subscribe<SceneLoaded>(OnSceneLoaded);
		eventListener.Subscribe<PlayerSpawned>(OnPlayerSpawned);
		eventListener.Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
	}

	public static void Dispose()
	{
		DisableAllCameras();
		cameras.Clear();
		eventListener.Dispose();
	}

	private static void RegisterCamera(BaseCamera camera)
	{
		if (!cameras.Contains(camera))
		{
			cameras.Add(camera);
			EventManager.Trigger(new CameraRegistered(camera));
			if (IsActiveCamera(camera))
			{
				EnableCamera(camera);
			}
		}
	}

	private static void UnregisterCamera(BaseCamera camera)
	{
		if (cameras.Contains(camera))
		{
			cameras.Remove(camera);
		}
		EventManager.Trigger(new CameraUnregistered(camera));
	}

	public static BaseCamera GetActiveCamera()
	{
		return cameras.Find((BaseCamera camera) => IsActiveCamera(camera));
	}

	private static void SetActiveCamera(GameCameraType type, ulong? ownerClientId = null)
	{
		Logger.Info($"Setting active camera to type {type}");
		activeCameraType = type;
		activeCameraOwnerClientId = ownerClientId;
		BaseCamera activeCamera = GetActiveCamera();
		if (activeCamera != null)
		{
			EnableCamera(activeCamera);
		}
	}

	private static bool IsActiveCamera(BaseCamera camera)
	{
		if (activeCameraType == camera.Type)
		{
			if (activeCameraOwnerClientId.HasValue)
			{
				return activeCameraOwnerClientId == camera.OwnerClientId;
			}
			return true;
		}
		return false;
	}

	private static void EnableCamera(BaseCamera camera)
	{
		if (!camera.IsEnabled)
		{
			DisableAllCameras();
			Logger.Info($"Enabling camera of type {camera.Type}");
			camera.Enable();
		}
	}

	private static void DisableCamera(BaseCamera camera)
	{
		if (camera.IsEnabled)
		{
			Logger.Info($"Disabling camera of type {camera.Type}");
			camera.Disable();
		}
	}

	private static void DisableAllCameras()
	{
		foreach (BaseCamera camera in cameras)
		{
			DisableCamera(camera);
		}
	}

	private static void ActivateCameraForPlayerGameState(Player player)
	{
		PlayerGameState gameState = player.GameState;
		switch (gameState.Phase)
		{
		case PlayerPhase.TeamSelect:
			SetActiveCamera(GameCameraType.Cinematic);
			break;
		case PlayerPhase.PositionSelect:
			if (gameState.Team == PlayerTeam.Blue)
			{
				SetActiveCamera(GameCameraType.BluePositionSelection);
			}
			else if (gameState.Team == PlayerTeam.Red)
			{
				SetActiveCamera(GameCameraType.RedPositionSelection);
			}
			else
			{
				SetActiveCamera(GameCameraType.Cinematic);
			}
			break;
		case PlayerPhase.Play:
			SetActiveCamera(GameCameraType.Player, player.OwnerClientId);
			break;
		case PlayerPhase.Replay:
			SetActiveCamera(GameCameraType.Replay);
			break;
		case PlayerPhase.Spectate:
			SetActiveCamera(GameCameraType.Spectator, player.OwnerClientId);
			break;
		default:
			SetActiveCamera(GameCameraType.Cinematic);
			break;
		}
	}

	private static void OnBaseCameraStarted(BaseCameraStarted eventParams)
	{
		RegisterCamera(eventParams.BaseCamera);
	}

	private static void OnBaseCameraDestroyed(BaseCameraDestroyed eventParams)
	{
		UnregisterCamera(eventParams.BaseCamera);
	}

	private static void OnSceneLoaded(SceneLoaded eventParams)
	{
		if (eventParams.Scene.name == "locker_room")
		{
			SetActiveCamera(GameCameraType.LockerRoom);
		}
	}

	private static void OnPlayerSpawned(PlayerSpawned eventParams)
	{
		Player player = eventParams.Player;
		if (player.IsLocalPlayer)
		{
			ActivateCameraForPlayerGameState(player);
		}
	}

	private static void OnPlayerGameStateChanged(PlayerGameStateChanged eventParams)
	{
		Player player = eventParams.Player;
		PlayerGameState oldGameState = eventParams.OldGameState;
		PlayerGameState newGameState = eventParams.NewGameState;
		if (player.IsLocalPlayer && (oldGameState.Phase != newGameState.Phase || oldGameState.Team != newGameState.Team))
		{
			ActivateCameraForPlayerGameState(player);
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		activeCameraType = GameCameraType.None;
		activeCameraOwnerClientId = null;
	}
}
