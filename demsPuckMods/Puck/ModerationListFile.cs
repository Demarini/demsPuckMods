using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using Unity.Scripting.LifecycleManagement;

public class ModerationListFile
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private readonly Logger logger;

	private readonly string description;

	private readonly string filePath;

	private List<string> entries = new List<string>();

	private FileSystemWatcher watcher;

	private int pendingChanges;

	public event Action Reloaded;

	public ModerationListFile(Logger logger, string description, string cliArgument, string defaultFilePath)
	{
		this.logger = logger;
		this.description = description;
		filePath = Path.GetFullPath(CommandLineUtils.GetCommandLineArgument(cliArgument) ?? defaultFilePath);
	}

	public void Load()
	{
		if (!File.Exists(filePath))
		{
			logger.Warning(description + " file not found at " + filePath + ", creating default...");
			File.AppendAllText(filePath, JsonSerializer.Serialize(new List<string>(), JsonOptions));
		}
		Read();
		Watch();
	}

	public void Unload()
	{
		entries.Clear();
		if (watcher != null)
		{
			watcher.Dispose();
			watcher = null;
		}
	}

	public bool Contains(string entry)
	{
		ReloadIfChanged();
		return entries.Contains(entry);
	}

	public void Add(params string[] newEntries)
	{
		ReloadIfChanged();
		bool flag = false;
		foreach (string item in newEntries)
		{
			if (!entries.Contains(item))
			{
				entries.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			Save();
		}
	}

	public void Remove(string entry)
	{
		ReloadIfChanged();
		if (entries.Remove(entry))
		{
			Save();
		}
	}

	private void ReloadIfChanged()
	{
		if (Interlocked.Exchange(ref pendingChanges, 0) != 0 && watcher != null)
		{
			logger.Info(description + " file changed: " + filePath);
			Read();
			this.Reloaded?.Invoke();
		}
	}

	private void Read()
	{
		if (ConfigUtils.TryLoadFromFile<List<string>>(filePath, out var result))
		{
			entries = result ?? new List<string>();
		}
		else
		{
			logger.Error("Could not load " + description + " (see the error above); keeping the previous list.");
		}
	}

	private void Save()
	{
		File.WriteAllText(filePath, JsonSerializer.Serialize(entries, JsonOptions));
	}

	private void Watch()
	{
		if (watcher == null)
		{
			watcher = new FileSystemWatcher(Path.GetDirectoryName(filePath));
			watcher.NotifyFilter = NotifyFilters.LastWrite;
			watcher.Filter = Path.GetFileName(filePath);
			watcher.Changed += OnFileChanged;
			watcher.EnableRaisingEvents = true;
			logger.Info("Watching " + description + " file " + watcher.Filter);
		}
	}

	private void OnFileChanged(object sender, FileSystemEventArgs e)
	{
		if (Interlocked.Exchange(ref pendingChanges, 1) == 0)
		{
			MainThreadDispatcher.Enqueue(ReloadIfChanged);
		}
	}
}
