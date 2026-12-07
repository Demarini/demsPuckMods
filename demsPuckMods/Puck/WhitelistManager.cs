using Unity.Scripting.LifecycleManagement;

public class WhitelistManager : MonoBehaviourSingleton<WhitelistManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("WhitelistManager");

	private readonly EventListener eventListener = new EventListener();

	private ModerationListFile whitelistedSteamIds;

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		whitelistedSteamIds = new ModerationListFile(Logger, "whitelisted Steam IDs", "--whitelistedSteamIdsPath", "./whitelisted_steam_ids.json");
	}

	private void UnloadLists()
	{
		whitelistedSteamIds.Unload();
	}

	public void AddWhitelistedSteamIds(params string[] steamIds)
	{
		whitelistedSteamIds.Add(steamIds);
	}

	public bool IsSteamIdWhitelisted(string steamId)
	{
		return whitelistedSteamIds.Contains(steamId);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnServerStarted(ServerStarted message)
	{
		whitelistedSteamIds.Load();
	}

	private void OnServerStopped(ServerStopped message)
	{
		UnloadLists();
	}
}
