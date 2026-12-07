using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public class AdminManager : MonoBehaviourSingleton<AdminManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("AdminManager");

	private readonly EventListener eventListener = new EventListener();

	private ModerationListFile adminSteamIds;

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		adminSteamIds = new ModerationListFile(Logger, "admin Steam IDs", "--adminSteamIdsPath", "./admin_steam_ids.json");
		adminSteamIds.Reloaded += OnAdminSteamIdsReloaded;
	}

	private void UnloadLists()
	{
		adminSteamIds.Unload();
	}

	public bool IsServerAdmin(ulong clientId, string steamId)
	{
		if (clientId != 0L)
		{
			return adminSteamIds.Contains(steamId);
		}
		return true;
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnServerStarted(ServerStarted message)
	{
		adminSteamIds.Load();
	}

	private void OnServerStopped(ServerStopped message)
	{
		UnloadLists();
	}

	private void OnAdminSteamIdsReloaded()
	{
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers();
		for (int i = 0; i < players.Count; i++)
		{
			players[i].Server_SetIsServerAdmin(IsServerAdmin(players[i].OwnerClientId, players[i].SteamId));
		}
	}
}
