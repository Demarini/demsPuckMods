using System;
using Unity.Scripting.LifecycleManagement;

// Token: 0x0200041E RID: 1054
public class WhitelistManager : MonoBehaviourSingleton<WhitelistManager>
{
	// Token: 0x06002454 RID: 9300 RVA: 0x00064844 File Offset: 0x00062A44
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(this.OnServerStarted));
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
		this.whitelistedSteamIds = new ModerationListFile(WhitelistManager.Logger, "whitelisted Steam IDs", "--whitelistedSteamIdsPath", "./whitelisted_steam_ids.json");
	}

	// Token: 0x06002455 RID: 9301 RVA: 0x000648A4 File Offset: 0x00062AA4
	private void UnloadLists()
	{
		this.whitelistedSteamIds.Unload();
	}

	// Token: 0x06002456 RID: 9302 RVA: 0x000648B1 File Offset: 0x00062AB1
	public void AddWhitelistedSteamIds(params string[] steamIds)
	{
		this.whitelistedSteamIds.Add(steamIds);
	}

	// Token: 0x06002457 RID: 9303 RVA: 0x000648BF File Offset: 0x00062ABF
	public bool IsSteamIdWhitelisted(string steamId)
	{
		return this.whitelistedSteamIds.Contains(steamId);
	}

	// Token: 0x06002458 RID: 9304 RVA: 0x000648CD File Offset: 0x00062ACD
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06002459 RID: 9305 RVA: 0x000648DA File Offset: 0x00062ADA
	private void OnServerStarted(ServerStarted message)
	{
		this.whitelistedSteamIds.Load();
	}

	// Token: 0x0600245A RID: 9306 RVA: 0x000648E7 File Offset: 0x00062AE7
	private void OnServerStopped(ServerStopped message)
	{
		this.UnloadLists();
	}

	// Token: 0x04000F1F RID: 3871
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("WhitelistManager");

	// Token: 0x04000F20 RID: 3872
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000F21 RID: 3873
	private ModerationListFile whitelistedSteamIds;
}
