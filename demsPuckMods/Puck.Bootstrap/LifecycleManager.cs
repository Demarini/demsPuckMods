using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

public static class LifecycleManager
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("LifecycleManager");

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void SubsystemRegistration()
	{
		LogManager.Initialize();
		DOTween.KillAll();
		Application.quitting += Dispose;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void BeforeSceneLoad()
	{
		TimeManager.Initialize();
		PatchManager.Initialize();
		EventManager.Initialize();
		SaveManager.Initialize();
		InputManager.Initialize();
		MousePollingRateMonitor.Initialize();
		SettingsManager.Initialize();
		MuteListManager.Initialize();
		ApplicationManager.Initialize();
		BackendManager.Initialize();
		ServerBrowserManager.Initialize();
		ItemManager.Initialize();
		CameraManager.Initialize();
		BotManager.Initialize();
		UIHighlightManager.Initialize();
		TutorialManager.Initialize();
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void AfterSceneLoad()
	{
		GameSceneManager.Initialize();
		BackendTransportManager.Initialize();
		SteamManager.Initialize();
		ModManager.Initialize();
		ServerReadinessManager.Initialize();
		RegisterUpdate();
	}

	private static void Update()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		UpdateLogs();
		TimeManager.Update();
		MainThreadDispatcher.Pump();
		ApplicationManager.Update(unscaledDeltaTime);
	}

	private static void UpdateLogs()
	{
		try
		{
			LogManager.Update();
		}
		catch (Exception exception)
		{
			Logger.Exception("LogManager.Update threw an exception", exception);
		}
	}

	public static void Dispose()
	{
		Application.quitting -= Dispose;
		UnregisterUpdate();
		DisposeIsolated(ServerReadinessManager.Dispose);
		DisposeIsolated(ModManager.Dispose);
		DisposeIsolated(SteamManager.Dispose);
		DisposeIsolated(BackendTransportManager.Dispose);
		DisposeIsolated(GameSceneManager.Dispose);
		DisposeIsolated(TutorialManager.Dispose);
		DisposeIsolated(UIHighlightManager.Dispose);
		DisposeIsolated(BotManager.Dispose);
		DisposeIsolated(VideoClipManager.Dispose);
		DisposeIsolated(ModelPreviewManager.Dispose);
		DisposeIsolated(CameraManager.Dispose);
		DisposeIsolated(ItemManager.Dispose);
		DisposeIsolated(ServerBrowserManager.Dispose);
		DisposeIsolated(BackendManager.Dispose);
		DisposeIsolated(ApplicationManager.Dispose);
		DisposeIsolated(MuteListManager.Dispose);
		DisposeIsolated(SettingsManager.Dispose);
		DisposeIsolated(MousePollingRateMonitor.Dispose);
		DisposeIsolated(InputManager.Dispose);
		DisposeIsolated(SaveManager.Dispose);
		DisposeIsolated(EventManager.Dispose);
		DisposeIsolated(PatchManager.Dispose);
		DisposeIsolated(TimeManager.Dispose);
		DOTween.KillAll();
		DisposeIsolated(LogManager.Dispose);
	}

	private static void DisposeIsolated(Action dispose)
	{
		try
		{
			dispose();
		}
		catch (Exception exception)
		{
			Logger.Exception(dispose.Method.DeclaringType.Name + ".Dispose threw an exception", exception);
		}
	}

	private static void RegisterUpdate()
	{
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		if (TryGetUpdateIndex(currentPlayerLoop, out var index))
		{
			List<PlayerLoopSystem> list = new List<PlayerLoopSystem>(currentPlayerLoop.subSystemList[index].subSystemList)
			{
				new PlayerLoopSystem
				{
					type = typeof(LifecycleManager),
					updateDelegate = Update
				}
			};
			currentPlayerLoop.subSystemList[index].subSystemList = list.ToArray();
			PlayerLoop.SetPlayerLoop(currentPlayerLoop);
		}
	}

	private static void UnregisterUpdate()
	{
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		if (TryGetUpdateIndex(currentPlayerLoop, out var index))
		{
			currentPlayerLoop.subSystemList[index].subSystemList = Array.FindAll(currentPlayerLoop.subSystemList[index].subSystemList, (PlayerLoopSystem subSystem) => subSystem.type != typeof(LifecycleManager));
			PlayerLoop.SetPlayerLoop(currentPlayerLoop);
		}
	}

	private static bool TryGetUpdateIndex(PlayerLoopSystem playerLoop, out int index)
	{
		index = Array.FindIndex(playerLoop.subSystemList, (PlayerLoopSystem subSystem) => subSystem.type == typeof(Update));
		return index >= 0;
	}
}
