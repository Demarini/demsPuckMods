using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000419 RID: 1049
public class AdminManager : MonoBehaviourSingleton<AdminManager>
{
	// Token: 0x06002428 RID: 9256 RVA: 0x00064134 File Offset: 0x00062334
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(this.OnServerStarted));
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
		this.adminSteamIds = new ModerationListFile(AdminManager.Logger, "admin Steam IDs", "--adminSteamIdsPath", "./admin_steam_ids.json");
		this.adminSteamIds.Reloaded += this.OnAdminSteamIdsReloaded;
	}

	// Token: 0x06002429 RID: 9257 RVA: 0x000641AB File Offset: 0x000623AB
	private void UnloadLists()
	{
		this.adminSteamIds.Unload();
	}

	// Token: 0x0600242A RID: 9258 RVA: 0x000641B8 File Offset: 0x000623B8
	public bool IsServerAdmin(ulong clientId, string steamId)
	{
		return clientId == 0UL || this.adminSteamIds.Contains(steamId);
	}

	// Token: 0x0600242B RID: 9259 RVA: 0x000641CB File Offset: 0x000623CB
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x0600242C RID: 9260 RVA: 0x000641D8 File Offset: 0x000623D8
	private void OnServerStarted(ServerStarted message)
	{
		this.adminSteamIds.Load();
	}

	// Token: 0x0600242D RID: 9261 RVA: 0x000641E5 File Offset: 0x000623E5
	private void OnServerStopped(ServerStopped message)
	{
		this.UnloadLists();
	}

	// Token: 0x0600242E RID: 9262 RVA: 0x000641F0 File Offset: 0x000623F0
	private void OnAdminSteamIdsReloaded()
	{
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers(false);
		for (int i = 0; i < players.Count; i++)
		{
			players[i].Server_SetIsServerAdmin(this.IsServerAdmin(players[i].OwnerClientId, players[i].SteamId));
		}
	}

	// Token: 0x04000F0C RID: 3852
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("AdminManager");

	// Token: 0x04000F0D RID: 3853
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000F0E RID: 3854
	private ModerationListFile adminSteamIds;
}
