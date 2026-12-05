using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using Unity.Scripting.LifecycleManagement;

// Token: 0x0200041B RID: 1051
public class ModerationListFile
{
	// Token: 0x14000026 RID: 38
	// (add) Token: 0x0600243C RID: 9276 RVA: 0x00064390 File Offset: 0x00062590
	// (remove) Token: 0x0600243D RID: 9277 RVA: 0x000643C8 File Offset: 0x000625C8
	public event Action Reloaded;

	// Token: 0x0600243E RID: 9278 RVA: 0x000643FD File Offset: 0x000625FD
	public ModerationListFile(Logger logger, string description, string cliArgument, string defaultFilePath)
	{
		this.logger = logger;
		this.description = description;
		this.filePath = Path.GetFullPath(CommandLineUtils.GetCommandLineArgument(cliArgument, null) ?? defaultFilePath);
	}

	// Token: 0x0600243F RID: 9279 RVA: 0x00064438 File Offset: 0x00062638
	public void Load()
	{
		if (!File.Exists(this.filePath))
		{
			this.logger.Warning(this.description + " file not found at " + this.filePath + ", creating default...");
			File.AppendAllText(this.filePath, JsonSerializer.Serialize<List<string>>(new List<string>(), ModerationListFile.JsonOptions));
		}
		this.Read();
		this.Watch();
	}

	// Token: 0x06002440 RID: 9280 RVA: 0x0006449E File Offset: 0x0006269E
	public void Unload()
	{
		this.entries.Clear();
		if (this.watcher == null)
		{
			return;
		}
		this.watcher.Dispose();
		this.watcher = null;
	}

	// Token: 0x06002441 RID: 9281 RVA: 0x000644C6 File Offset: 0x000626C6
	public bool Contains(string entry)
	{
		this.ReloadIfChanged();
		return this.entries.Contains(entry);
	}

	// Token: 0x06002442 RID: 9282 RVA: 0x000644DC File Offset: 0x000626DC
	public void Add(params string[] newEntries)
	{
		this.ReloadIfChanged();
		bool flag = false;
		foreach (string item in newEntries)
		{
			if (!this.entries.Contains(item))
			{
				this.entries.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			this.Save();
		}
	}

	// Token: 0x06002443 RID: 9283 RVA: 0x0006452A File Offset: 0x0006272A
	public void Remove(string entry)
	{
		this.ReloadIfChanged();
		if (this.entries.Remove(entry))
		{
			this.Save();
		}
	}

	// Token: 0x06002444 RID: 9284 RVA: 0x00064548 File Offset: 0x00062748
	private void ReloadIfChanged()
	{
		if (Interlocked.Exchange(ref this.pendingChanges, 0) == 0 || this.watcher == null)
		{
			return;
		}
		this.logger.Info(this.description + " file changed: " + this.filePath);
		this.Read();
		Action reloaded = this.Reloaded;
		if (reloaded == null)
		{
			return;
		}
		reloaded();
	}

	// Token: 0x06002445 RID: 9285 RVA: 0x000645A4 File Offset: 0x000627A4
	private void Read()
	{
		List<string> list;
		if (ConfigUtils.TryLoadFromFile<List<string>>(this.filePath, out list))
		{
			this.entries = (list ?? new List<string>());
			return;
		}
		this.logger.Error("Could not load " + this.description + " (see the error above); keeping the previous list.");
	}

	// Token: 0x06002446 RID: 9286 RVA: 0x000645F1 File Offset: 0x000627F1
	private void Save()
	{
		File.WriteAllText(this.filePath, JsonSerializer.Serialize<List<string>>(this.entries, ModerationListFile.JsonOptions));
	}

	// Token: 0x06002447 RID: 9287 RVA: 0x00064610 File Offset: 0x00062810
	private void Watch()
	{
		if (this.watcher != null)
		{
			return;
		}
		this.watcher = new FileSystemWatcher(Path.GetDirectoryName(this.filePath));
		this.watcher.NotifyFilter = NotifyFilters.LastWrite;
		this.watcher.Filter = Path.GetFileName(this.filePath);
		this.watcher.Changed += this.OnFileChanged;
		this.watcher.EnableRaisingEvents = true;
		this.logger.Info("Watching " + this.description + " file " + this.watcher.Filter);
	}

	// Token: 0x06002448 RID: 9288 RVA: 0x000646AD File Offset: 0x000628AD
	private void OnFileChanged(object sender, FileSystemEventArgs e)
	{
		if (Interlocked.Exchange(ref this.pendingChanges, 1) == 0)
		{
			MainThreadDispatcher.Enqueue(new Action(this.ReloadIfChanged));
		}
	}

	// Token: 0x04000F13 RID: 3859
	[NoAutoStaticsCleanup]
	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	// Token: 0x04000F14 RID: 3860
	private readonly Logger logger;

	// Token: 0x04000F15 RID: 3861
	private readonly string description;

	// Token: 0x04000F16 RID: 3862
	private readonly string filePath;

	// Token: 0x04000F17 RID: 3863
	private List<string> entries = new List<string>();

	// Token: 0x04000F18 RID: 3864
	private FileSystemWatcher watcher;

	// Token: 0x04000F19 RID: 3865
	private int pendingChanges;
}
