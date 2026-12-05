using System;
using Unity.Scripting.LifecycleManagement;

// Token: 0x0200041A RID: 1050
public class BanManager : MonoBehaviourSingleton<BanManager>
{
	// Token: 0x06002431 RID: 9265 RVA: 0x00064264 File Offset: 0x00062464
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(this.OnServerStarted));
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
		this.bannedSteamIds = new ModerationListFile(BanManager.Logger, "banned Steam IDs", "--bannedSteamIdsPath", "./banned_steam_ids.json");
		this.bannedIpAddresses = new ModerationListFile(BanManager.Logger, "banned IP addresses", "--bannedIpAddressesPath", "./banned_ip_addresses.json");
	}

	// Token: 0x06002432 RID: 9266 RVA: 0x000642E3 File Offset: 0x000624E3
	private void UnloadLists()
	{
		this.bannedSteamIds.Unload();
		this.bannedIpAddresses.Unload();
	}

	// Token: 0x06002433 RID: 9267 RVA: 0x000642FB File Offset: 0x000624FB
	public void AddBannedSteamId(string steamId)
	{
		this.bannedSteamIds.Add(new string[]
		{
			steamId
		});
	}

	// Token: 0x06002434 RID: 9268 RVA: 0x00064312 File Offset: 0x00062512
	public void RemoveBannedSteamId(string steamId)
	{
		this.bannedSteamIds.Remove(steamId);
	}

	// Token: 0x06002435 RID: 9269 RVA: 0x00064320 File Offset: 0x00062520
	public bool IsSteamIdBanned(string steamId)
	{
		return this.bannedSteamIds.Contains(steamId);
	}

	// Token: 0x06002436 RID: 9270 RVA: 0x0006432E File Offset: 0x0006252E
	public bool IsIpAddressBanned(string ipAddress)
	{
		return this.bannedIpAddresses.Contains(ipAddress);
	}

	// Token: 0x06002437 RID: 9271 RVA: 0x0006433C File Offset: 0x0006253C
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06002438 RID: 9272 RVA: 0x00064349 File Offset: 0x00062549
	private void OnServerStarted(ServerStarted message)
	{
		this.bannedSteamIds.Load();
		this.bannedIpAddresses.Load();
	}

	// Token: 0x06002439 RID: 9273 RVA: 0x00064361 File Offset: 0x00062561
	private void OnServerStopped(ServerStopped message)
	{
		this.UnloadLists();
	}

	// Token: 0x04000F0F RID: 3855
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BanManager");

	// Token: 0x04000F10 RID: 3856
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000F11 RID: 3857
	private ModerationListFile bannedSteamIds;

	// Token: 0x04000F12 RID: 3858
	private ModerationListFile bannedIpAddresses;
}
