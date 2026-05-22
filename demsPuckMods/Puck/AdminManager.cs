using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// Token: 0x02000119 RID: 281
public class AdminManager : MonoBehaviourSingleton<AdminManager>
{
	// Token: 0x060007C0 RID: 1984 RVA: 0x000261C8 File Offset: 0x000243C8
	public override void Awake()
	{
		base.Awake();
		this.adminSteamIdsFilePath = (Utils.GetCommandLineArgument("--adminSteamIdsPath", null) ?? "./admin_steam_ids.json");
		this.adminSteamIdsFilePath = Path.GetFullPath(this.adminSteamIdsFilePath);
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x000261FB File Offset: 0x000243FB
	public void Dispose()
	{
		this.adminSteamIds.Clear();
		if (this.adminSteamIdsWatcher != null)
		{
			this.adminSteamIdsWatcher.Dispose();
			this.adminSteamIdsWatcher = null;
		}
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x00026224 File Offset: 0x00024424
	public void LoadAdminSteamIds()
	{
		if (!File.Exists(this.adminSteamIdsFilePath))
		{
			AdminManager.Logger.Warning("Admin steam ids file not found at " + this.adminSteamIdsFilePath + ", creating default...");
			File.AppendAllText(this.adminSteamIdsFilePath, JsonSerializer.Serialize<List<string>>(new List<string>(), new JsonSerializerOptions
			{
				WriteIndented = true
			}));
		}
		this.ReadAdminSteamIds();
		this.WatchAdminSteamIds(this.adminSteamIdsFilePath);
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x00026290 File Offset: 0x00024490
	public void SaveAdminSteamIds()
	{
		File.WriteAllText(this.adminSteamIdsFilePath, JsonSerializer.Serialize<List<string>>(this.adminSteamIds, new JsonSerializerOptions
		{
			WriteIndented = true
		}));
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x000262B4 File Offset: 0x000244B4
	public void ReadAdminSteamIds()
	{
		string json = File.ReadAllText(this.adminSteamIdsFilePath);
		this.adminSteamIds = JsonSerializer.Deserialize<List<string>>(json, null);
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x000262DC File Offset: 0x000244DC
	public void WatchAdminSteamIds(string adminSteamIdsFilePath)
	{
		if (this.adminSteamIdsWatcher != null)
		{
			return;
		}
		string fileName = Path.GetFileName(adminSteamIdsFilePath);
		string path = adminSteamIdsFilePath.Replace(fileName, string.Empty);
		this.adminSteamIdsWatcher = new FileSystemWatcher(path);
		this.adminSteamIdsWatcher.NotifyFilter = NotifyFilters.LastWrite;
		this.adminSteamIdsWatcher.Filter = fileName;
		this.adminSteamIdsWatcher.EnableRaisingEvents = true;
		this.adminSteamIdsWatcher.Changed += this.OnAdminSteamIdsFileChanged;
		AdminManager.Logger.Info("Watching admin Steam IDs file " + fileName);
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x00026364 File Offset: 0x00024564
	private void OnAdminSteamIdsFileChanged(object sender, FileSystemEventArgs e)
	{
		AdminManager.Logger.Info("Admin Steam IDs file changed: " + e.FullPath);
		string json = File.ReadAllText(e.FullPath);
		this.adminSteamIds = JsonSerializer.Deserialize<List<string>>(json, null);
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x000263A4 File Offset: 0x000245A4
	public void AddAdminSteamId(string steamId)
	{
		if (this.adminSteamIds.Contains(steamId))
		{
			return;
		}
		this.adminSteamIds.Add(steamId);
		this.SaveAdminSteamIds();
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x000263C7 File Offset: 0x000245C7
	public void RemoveAdminSteamId(string steamId)
	{
		if (!this.adminSteamIds.Contains(steamId))
		{
			return;
		}
		this.adminSteamIds.Remove(steamId);
		this.SaveAdminSteamIds();
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x000263EB File Offset: 0x000245EB
	public bool IsSteamIdAdmin(string steamId)
	{
		return this.adminSteamIds.Contains(steamId);
	}

	// Token: 0x040004BC RID: 1212
	private static readonly Logger Logger = new Logger("AdminManager");

	// Token: 0x040004BD RID: 1213
	private List<string> adminSteamIds = new List<string>();

	// Token: 0x040004BE RID: 1214
	private string adminSteamIdsFilePath;

	// Token: 0x040004BF RID: 1215
	private FileSystemWatcher adminSteamIdsWatcher;
}
