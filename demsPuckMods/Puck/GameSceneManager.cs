using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameSceneManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("GameSceneManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool isInitialSceneLoaded;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		isInitialSceneLoaded = false;
	}, "GameSceneManager");

	public static bool IsNetworkSceneManagerAvailable
	{
		get
		{
			if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
			{
				return NetworkManager.Singleton.IsServer;
			}
			return false;
		}
	}

	public static bool IsClientNetworkSceneManagerAvailable
	{
		get
		{
			if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
			{
				return !NetworkManager.Singleton.IsServer;
			}
			return false;
		}
	}

	public static void Initialize()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
		SceneManager.sceneUnloaded += OnSceneUnloaded;
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		eventListener.Subscribe<Ready>(OnReady);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		eventListener.Subscribe<ClientStarted>(OnClientStarted);
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			LoadScene("locker_room");
		}
	}

	public static void Dispose()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneUnloaded -= OnSceneUnloaded;
		eventListener.Dispose();
	}

	private static void OnServerStarted(ServerStarted message)
	{
		InitializeServer();
	}

	private static void OnReady(Ready message)
	{
		if (message.ServerConfig.level == "default")
		{
			LoadScene("level_default");
		}
	}

	private static void OnServerStopped(ServerStopped message)
	{
		DisposeServer();
	}

	private static void OnClientStarted(ClientStarted message)
	{
		InitializeClient();
	}

	private static void OnClientStopped(ClientStopped message)
	{
		DisposeClient();
		LoadScene("locker_room");
	}

	private static void InitializeServer()
	{
		if (IsNetworkSceneManagerAvailable)
		{
			isInitialSceneLoaded = false;
			NetworkManager.Singleton.SceneManager.OnSceneEvent += Server_OnSceneEvent;
		}
	}

	private static void DisposeServer()
	{
		if (IsNetworkSceneManagerAvailable)
		{
			NetworkManager.Singleton.SceneManager.OnSceneEvent -= Server_OnSceneEvent;
			isInitialSceneLoaded = false;
		}
	}

	private static void InitializeClient()
	{
		if (IsClientNetworkSceneManagerAvailable)
		{
			NetworkManager.Singleton.SceneManager.OnSceneEvent += Client_OnSceneEvent;
		}
	}

	private static void DisposeClient()
	{
		if (IsClientNetworkSceneManagerAvailable)
		{
			NetworkManager.Singleton.SceneManager.OnSceneEvent -= Client_OnSceneEvent;
		}
	}

	public static void LoadScene(string sceneName)
	{
		if (IsNetworkSceneManagerAvailable)
		{
			Logger.Info("Loading server scene " + sceneName);
			NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
		}
		else
		{
			Logger.Info("Loading scene " + sceneName);
			SceneManager.LoadScene(sceneName);
		}
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
	{
		GlobalStateManager.UIPhase = GetUIPhase(scene);
		EventManager.Trigger(new SceneLoaded(scene));
	}

	private static UIPhase GetUIPhase(Scene scene)
	{
		if (!(scene.name == "level_default"))
		{
			return UIPhase.LockerRoom;
		}
		return UIPhase.Playing;
	}

	private static void OnSceneUnloaded(Scene scene)
	{
		EventManager.Trigger(new SceneUnloaded(scene));
	}

	private static void Client_OnSceneEvent(SceneEvent sceneEvent)
	{
		if (sceneEvent.SceneEventType == SceneEventType.Synchronize)
		{
			Client_OnSceneSynchronize();
		}
	}

	private static void Client_OnSceneSynchronize()
	{
		Logger.Info("Client started scene synchronization");
		EventManager.Trigger<ClientSceneSynchronizeStarted>();
	}

	private static void Server_OnSceneEvent(SceneEvent sceneEvent)
	{
		switch (sceneEvent.SceneEventType)
		{
		case SceneEventType.Load:
			Server_OnLoadScene();
			break;
		case SceneEventType.LoadComplete:
			Server_OnClientSceneLoadComplete(sceneEvent.ClientId);
			break;
		case SceneEventType.SynchronizeComplete:
			Server_OnClientSceneSynchronizeComplete(sceneEvent.ClientId);
			break;
		case SceneEventType.UnloadComplete:
			Server_OnClientSceneUnloadComplete(sceneEvent.ClientId);
			break;
		case SceneEventType.LoadEventCompleted:
			Server_OnLoadSceneEventCompleted(sceneEvent.ClientsThatCompleted, sceneEvent.ClientsThatTimedOut);
			break;
		case SceneEventType.Unload:
		case SceneEventType.Synchronize:
		case SceneEventType.ReSynchronize:
		case SceneEventType.UnloadEventCompleted:
			break;
		}
	}

	private static void Server_OnLoadScene()
	{
		Logger.Info("Server started loading scene");
		EventManager.Trigger<ServerSceneLoadStarted>();
	}

	private static void Server_OnClientSceneLoadComplete(ulong clientId)
	{
		Logger.Info($"Client {clientId} completed scene load");
		EventManager.Trigger(new ClientSceneLoadComplete(clientId));
	}

	private static void Server_OnClientSceneUnloadComplete(ulong clientId)
	{
		Logger.Info($"Client {clientId} completed scene unload");
		EventManager.Trigger(new ClientSceneUnloadComplete(clientId));
	}

	private static void Server_OnClientSceneSynchronizeComplete(ulong clientId)
	{
		Logger.Info($"Client {clientId} completed scene synchronization");
		EventManager.Trigger(new ClientSceneSynchronizeComplete(clientId));
	}

	private static void Server_OnLoadSceneEventCompleted(List<ulong> clientsThatCompleted, List<ulong> clientsThatTimedOut)
	{
		Logger.Info("Scene load event completed on server");
		bool isInitialScene = !isInitialSceneLoaded;
		isInitialSceneLoaded = true;
		EventManager.Trigger(new LoadSceneEventCompleted(clientsThatCompleted, clientsThatTimedOut, isInitialScene));
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		isInitialSceneLoaded = false;
	}
}
