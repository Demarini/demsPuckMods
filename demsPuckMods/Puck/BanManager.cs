using Unity.Scripting.LifecycleManagement;

public class BanManager : MonoBehaviourSingleton<BanManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BanManager");

	private readonly EventListener eventListener = new EventListener();

	private ModerationListFile bannedSteamIds;

	private ModerationListFile bannedIpAddresses;

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		bannedSteamIds = new ModerationListFile(Logger, "banned Steam IDs", "--bannedSteamIdsPath", "./banned_steam_ids.json");
		bannedIpAddresses = new ModerationListFile(Logger, "banned IP addresses", "--bannedIpAddressesPath", "./banned_ip_addresses.json");
	}

	private void UnloadLists()
	{
		bannedSteamIds.Unload();
		bannedIpAddresses.Unload();
	}

	public void AddBannedSteamId(string steamId)
	{
		bannedSteamIds.Add(steamId);
	}

	public void RemoveBannedSteamId(string steamId)
	{
		bannedSteamIds.Remove(steamId);
	}

	public bool IsSteamIdBanned(string steamId)
	{
		return bannedSteamIds.Contains(steamId);
	}

	public bool IsIpAddressBanned(string ipAddress)
	{
		return bannedIpAddresses.Contains(ipAddress);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnServerStarted(ServerStarted message)
	{
		bannedSteamIds.Load();
		bannedIpAddresses.Load();
	}

	private void OnServerStopped(ServerStopped message)
	{
		UnloadLists();
	}
}
