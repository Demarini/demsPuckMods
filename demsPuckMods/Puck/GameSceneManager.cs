using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000018 RID: 24
public static class GameSceneManager
{
	// Token: 0x17000016 RID: 22
	// (get) Token: 0x060000A5 RID: 165 RVA: 0x00003B32 File Offset: 0x00001D32
	public static bool IsNetworkSceneManagerAvailable
	{
		get
		{
			return NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null && NetworkManager.Singleton.IsServer;
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x060000A6 RID: 166 RVA: 0x00003B59 File Offset: 0x00001D59
	public static bool IsClientNetworkSceneManagerAvailable
	{
		get
		{
			return NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null && !NetworkManager.Singleton.IsServer;
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00003B84 File Offset: 0x00001D84
	public static void Initialize()
	{
		SceneManager.sceneLoaded += GameSceneManager.OnSceneLoaded;
		SceneManager.sceneUnloaded += GameSceneManager.OnSceneUnloaded;
		GameSceneManager.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(GameSceneManager.OnServerStarted));
		GameSceneManager.eventListener.Subscribe<Ready>(new Action<Ready>(GameSceneManager.OnReady));
		GameSceneManager.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(GameSceneManager.OnServerStopped));
		GameSceneManager.eventListener.Subscribe<ClientStarted>(new Action<ClientStarted>(GameSceneManager.OnClientStarted));
		GameSceneManager.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(GameSceneManager.OnClientStopped));
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			GameSceneManager.LoadScene("locker_room");
		}
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00003C32 File Offset: 0x00001E32
	public static void Dispose()
	{
		SceneManager.sceneLoaded -= GameSceneManager.OnSceneLoaded;
		SceneManager.sceneUnloaded -= GameSceneManager.OnSceneUnloaded;
		GameSceneManager.eventListener.Dispose();
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00003C60 File Offset: 0x00001E60
	private static void OnServerStarted(ServerStarted message)
	{
		GameSceneManager.InitializeServer();
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00003C67 File Offset: 0x00001E67
	private static void OnReady(Ready message)
	{
		if (message.ServerConfig.level == "default")
		{
			GameSceneManager.LoadScene("level_default");
		}
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00003C8B File Offset: 0x00001E8B
	private static void OnServerStopped(ServerStopped message)
	{
		GameSceneManager.DisposeServer();
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00003C92 File Offset: 0x00001E92
	private static void OnClientStarted(ClientStarted message)
	{
		GameSceneManager.InitializeClient();
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00003C99 File Offset: 0x00001E99
	private static void OnClientStopped(ClientStopped message)
	{
		GameSceneManager.DisposeClient();
		GameSceneManager.LoadScene("locker_room");
	}

	// Token: 0x060000AE RID: 174 RVA: 0x00003CAA File Offset: 0x00001EAA
	private static void InitializeServer()
	{
		if (!GameSceneManager.IsNetworkSceneManagerAvailable)
		{
			return;
		}
		GameSceneManager.isInitialSceneLoaded = false;
		NetworkManager.Singleton.SceneManager.OnSceneEvent += GameSceneManager.Server_OnSceneEvent;
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00003CD5 File Offset: 0x00001ED5
	private static void DisposeServer()
	{
		if (!GameSceneManager.IsNetworkSceneManagerAvailable)
		{
			return;
		}
		NetworkManager.Singleton.SceneManager.OnSceneEvent -= GameSceneManager.Server_OnSceneEvent;
		GameSceneManager.isInitialSceneLoaded = false;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00003D00 File Offset: 0x00001F00
	private static void InitializeClient()
	{
		if (!GameSceneManager.IsClientNetworkSceneManagerAvailable)
		{
			return;
		}
		NetworkManager.Singleton.SceneManager.OnSceneEvent += GameSceneManager.Client_OnSceneEvent;
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00003D25 File Offset: 0x00001F25
	private static void DisposeClient()
	{
		if (!GameSceneManager.IsClientNetworkSceneManagerAvailable)
		{
			return;
		}
		NetworkManager.Singleton.SceneManager.OnSceneEvent -= GameSceneManager.Client_OnSceneEvent;
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00003D4C File Offset: 0x00001F4C
	public static void LoadScene(string sceneName)
	{
		if (GameSceneManager.IsNetworkSceneManagerAvailable)
		{
			GameSceneManager.Logger.Info("Loading server scene " + sceneName);
			NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
			return;
		}
		GameSceneManager.Logger.Info("Loading scene " + sceneName);
		SceneManager.LoadScene(sceneName);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00003DA3 File Offset: 0x00001FA3
	private static void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
	{
		GlobalStateManager.UIPhase = GameSceneManager.GetUIPhase(scene);
		EventManager.Trigger<SceneLoaded>(new SceneLoaded(scene));
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00003DBB File Offset: 0x00001FBB
	private static UIPhase GetUIPhase(Scene scene)
	{
		if (!(scene.name == "level_default"))
		{
			return UIPhase.LockerRoom;
		}
		return UIPhase.Playing;
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00003DD3 File Offset: 0x00001FD3
	private static void OnSceneUnloaded(Scene scene)
	{
		EventManager.Trigger<SceneUnloaded>(new SceneUnloaded(scene));
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00003DE0 File Offset: 0x00001FE0
	private static void Client_OnSceneEvent(SceneEvent sceneEvent)
	{
		if (sceneEvent.SceneEventType == SceneEventType.Synchronize)
		{
			GameSceneManager.Client_OnSceneSynchronize();
		}
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00003DF0 File Offset: 0x00001FF0
	private static void Client_OnSceneSynchronize()
	{
		GameSceneManager.Logger.Info("Client started scene synchronization");
		EventManager.Trigger<ClientSceneSynchronizeStarted>();
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00003E08 File Offset: 0x00002008
	private static void Server_OnSceneEvent(SceneEvent sceneEvent)
	{
		switch (sceneEvent.SceneEventType)
		{
		case SceneEventType.Load:
			GameSceneManager.Server_OnLoadScene();
			return;
		case SceneEventType.Unload:
		case SceneEventType.Synchronize:
		case SceneEventType.ReSynchronize:
		case SceneEventType.UnloadEventCompleted:
			break;
		case SceneEventType.LoadEventCompleted:
			GameSceneManager.Server_OnLoadSceneEventCompleted(sceneEvent.ClientsThatCompleted, sceneEvent.ClientsThatTimedOut);
			break;
		case SceneEventType.LoadComplete:
			GameSceneManager.Server_OnClientSceneLoadComplete(sceneEvent.ClientId);
			return;
		case SceneEventType.UnloadComplete:
			GameSceneManager.Server_OnClientSceneUnloadComplete(sceneEvent.ClientId);
			return;
		case SceneEventType.SynchronizeComplete:
			GameSceneManager.Server_OnClientSceneSynchronizeComplete(sceneEvent.ClientId);
			return;
		default:
			return;
		}
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00003E82 File Offset: 0x00002082
	private static void Server_OnLoadScene()
	{
		GameSceneManager.Logger.Info("Server started loading scene");
		EventManager.Trigger<ServerSceneLoadStarted>();
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00003E98 File Offset: 0x00002098
	private static void Server_OnClientSceneLoadComplete(ulong clientId)
	{
		GameSceneManager.Logger.Info(string.Format("Client {0} completed scene load", clientId));
		EventManager.Trigger<ClientSceneLoadComplete>(new ClientSceneLoadComplete(clientId));
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00003EBF File Offset: 0x000020BF
	private static void Server_OnClientSceneUnloadComplete(ulong clientId)
	{
		GameSceneManager.Logger.Info(string.Format("Client {0} completed scene unload", clientId));
		EventManager.Trigger<ClientSceneUnloadComplete>(new ClientSceneUnloadComplete(clientId));
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00003EE6 File Offset: 0x000020E6
	private static void Server_OnClientSceneSynchronizeComplete(ulong clientId)
	{
		GameSceneManager.Logger.Info(string.Format("Client {0} completed scene synchronization", clientId));
		EventManager.Trigger<ClientSceneSynchronizeComplete>(new ClientSceneSynchronizeComplete(clientId));
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00003F10 File Offset: 0x00002110
	private static void Server_OnLoadSceneEventCompleted(List<ulong> clientsThatCompleted, List<ulong> clientsThatTimedOut)
	{
		GameSceneManager.Logger.Info("Scene load event completed on server");
		bool isInitialScene = !GameSceneManager.isInitialSceneLoaded;
		GameSceneManager.isInitialSceneLoaded = true;
		EventManager.Trigger<LoadSceneEventCompleted>(new LoadSceneEventCompleted(clientsThatCompleted, clientsThatTimedOut, isInitialScene));
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00003F48 File Offset: 0x00002148
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		GameSceneManager.isInitialSceneLoaded = false;
	}

	// Token: 0x04000042 RID: 66
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("GameSceneManager");

	// Token: 0x04000043 RID: 67
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000044 RID: 68
	[AutoStaticsCleanup]
	private static bool isInitialSceneLoaded;

	// Token: 0x04000045 RID: 69
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(GameSceneManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "GameSceneManager");
}
