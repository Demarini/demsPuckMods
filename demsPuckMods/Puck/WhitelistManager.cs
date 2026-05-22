using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// Token: 0x02000131 RID: 305
public class WhitelistManager : MonoBehaviourSingleton<WhitelistManager>
{
	// Token: 0x0600089E RID: 2206 RVA: 0x000291A2 File Offset: 0x000273A2
	public override void Awake()
	{
		base.Awake();
		this.whitelistedSteamIdsFilePath = (Utils.GetCommandLineArgument("--whitelistedSteamIdsPath", null) ?? "./whitelisted_steam_ids.json");
		this.whitelistedSteamIdsFilePath = Path.GetFullPath(this.whitelistedSteamIdsFilePath);
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x000291D5 File Offset: 0x000273D5
	public void Dispose()
	{
		this.whitelistedSteamIds.Clear();
		if (this.whitelistedSteamIdsWatcher != null)
		{
			this.whitelistedSteamIdsWatcher.Dispose();
			this.whitelistedSteamIdsWatcher = null;
		}
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x000291FC File Offset: 0x000273FC
	public void LoadWhitelistedSteamIds()
	{
		if (!File.Exists(this.whitelistedSteamIdsFilePath))
		{
			WhitelistManager.Logger.Warning("Whitelisted Steam IDs file not found at " + this.whitelistedSteamIdsFilePath + ", creating default...");
			File.AppendAllText(this.whitelistedSteamIdsFilePath, JsonSerializer.Serialize<List<string>>(new List<string>(), new JsonSerializerOptions
			{
				WriteIndented = true
			}));
		}
		this.ReadWhitelistedSteamIds();
		this.WatchWhitelistedSteamIds(this.whitelistedSteamIdsFilePath);
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x00029268 File Offset: 0x00027468
	public void SaveWhitelistedSteamIds()
	{
		File.WriteAllText(this.whitelistedSteamIdsFilePath, JsonSerializer.Serialize<List<string>>(this.whitelistedSteamIds, new JsonSerializerOptions
		{
			WriteIndented = true
		}));
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x0002928C File Offset: 0x0002748C
	public void ReadWhitelistedSteamIds()
	{
		string json = File.ReadAllText(this.whitelistedSteamIdsFilePath);
		this.whitelistedSteamIds = JsonSerializer.Deserialize<List<string>>(json, null);
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x000292B4 File Offset: 0x000274B4
	public void WatchWhitelistedSteamIds(string whitelistedSteamIdsFilePath)
	{
		if (this.whitelistedSteamIdsWatcher != null)
		{
			return;
		}
		string fileName = Path.GetFileName(whitelistedSteamIdsFilePath);
		string path = whitelistedSteamIdsFilePath.Replace(fileName, string.Empty);
		this.whitelistedSteamIdsWatcher = new FileSystemWatcher(path);
		this.whitelistedSteamIdsWatcher.NotifyFilter = NotifyFilters.LastWrite;
		this.whitelistedSteamIdsWatcher.Filter = fileName;
		this.whitelistedSteamIdsWatcher.EnableRaisingEvents = true;
		this.whitelistedSteamIdsWatcher.Changed += this.OnWhitelistedSteamIdsFileChanged;
		WhitelistManager.Logger.Info("Watching whitelisted Steam IDs file " + fileName);
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x0002933B File Offset: 0x0002753B
	public void AddWhitelistedSteamId(string steamId)
	{
		if (this.whitelistedSteamIds.Contains(steamId))
		{
			return;
		}
		this.whitelistedSteamIds.Add(steamId);
		this.SaveWhitelistedSteamIds();
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x00029360 File Offset: 0x00027560
	public void AddWhitelistedSteamIds(params string[] steamIds)
	{
		bool flag = false;
		foreach (string item in steamIds)
		{
			if (!this.whitelistedSteamIds.Contains(item))
			{
				this.whitelistedSteamIds.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			this.SaveWhitelistedSteamIds();
		}
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x000293A8 File Offset: 0x000275A8
	public void RemoveWhitelistedSteamId(string steamId)
	{
		if (!this.whitelistedSteamIds.Contains(steamId))
		{
			return;
		}
		this.whitelistedSteamIds.Remove(steamId);
		this.SaveWhitelistedSteamIds();
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x000293CC File Offset: 0x000275CC
	public void RemoveWhitelistedSteamIds(params string[] steamIds)
	{
		bool flag = false;
		foreach (string item in steamIds)
		{
			if (this.whitelistedSteamIds.Contains(item))
			{
				this.whitelistedSteamIds.Remove(item);
				flag = true;
			}
		}
		if (flag)
		{
			this.SaveWhitelistedSteamIds();
		}
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00029415 File Offset: 0x00027615
	public bool IsSteamIdWhitelisted(string steamId)
	{
		return this.whitelistedSteamIds.Contains(steamId);
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x00029424 File Offset: 0x00027624
	private void OnWhitelistedSteamIdsFileChanged(object sender, FileSystemEventArgs e)
	{
		WhitelistManager.Logger.Info("Whitelisted Steam IDs file changed: " + e.FullPath);
		string json = File.ReadAllText(e.FullPath);
		this.whitelistedSteamIds = JsonSerializer.Deserialize<List<string>>(json, null);
	}

	// Token: 0x0400051F RID: 1311
	private static readonly Logger Logger = new Logger("WhitelistManager");

	// Token: 0x04000520 RID: 1312
	private List<string> whitelistedSteamIds = new List<string>();

	// Token: 0x04000521 RID: 1313
	private string whitelistedSteamIdsFilePath;

	// Token: 0x04000522 RID: 1314
	private FileSystemWatcher whitelistedSteamIdsWatcher;
}
