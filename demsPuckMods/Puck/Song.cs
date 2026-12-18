using System;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class Song
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Song");

	private static readonly string[] CoverExtensions = new string[3] { ".png", ".jpg", ".jpeg" };

	private static readonly string[] ConfigExtensions = new string[1] { ".json" };

	private readonly string configFilePath;

	public string Id { get; }

	public string AudioFilePath { get; }

	public string CoverFilePath { get; }

	public SongConfig Config { get; }

	public Texture2D CoverTexture { get; private set; }

	public string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(Config.name))
			{
				return Config.name;
			}
			return Id;
		}
	}

	public string Artist => Config.artist ?? string.Empty;

	public string Link { get; }

	public float? DropPosition { get; }

	public float Duration { get; private set; }

	public bool HasAudioFile => AudioFilePath != null;

	public bool HasCoverFile => CoverFilePath != null;

	public Song(string directoryPath)
	{
		Id = Path.GetFileName(directoryPath);
		List<string> filePaths = ReadFilePaths(directoryPath);
		AudioFilePath = FindFile(filePaths, AudioUtils.AudioExtensions);
		CoverFilePath = FindFile(filePaths, CoverExtensions);
		configFilePath = FindFile(filePaths, ConfigExtensions);
		Config = LoadConfig(configFilePath) ?? new SongConfig();
		Link = GetOpenableLink(Config.link);
		DropPosition = ParseDropPosition(Config.drop);
		if (!HasAudioFile)
		{
			Duration = Config.length.GetValueOrDefault();
		}
	}

	public bool HasSameFilesAs(Song other)
	{
		if (AudioFilePath == other.AudioFilePath && CoverFilePath == other.CoverFilePath)
		{
			return configFilePath == other.configFilePath;
		}
		return false;
	}

	public void MeasureDuration()
	{
		if (!(Duration > 0f))
		{
			Duration = AudioUtils.ReadDuration(AudioFilePath);
			if (Duration <= 0f)
			{
				Logger.Error("Could not determine the length of song " + Id + ", it will not advance automatically");
			}
		}
	}

	public void LoadCover()
	{
		if (!HasCoverFile)
		{
			return;
		}
		try
		{
			Texture2D texture2D = new Texture2D(2, 2);
			if (texture2D.LoadImage(File.ReadAllBytes(CoverFilePath), markNonReadable: true))
			{
				CoverTexture = texture2D;
			}
			else
			{
				Logger.Error("Failed to load cover for song " + Id);
			}
		}
		catch (Exception ex)
		{
			Logger.Error("Failed to load cover for song " + Id + ": " + ex.Message);
		}
	}

	public void Dispose()
	{
		if (CoverTexture != null)
		{
			UnityEngine.Object.Destroy(CoverTexture);
		}
		CoverTexture = null;
	}

	private static SongConfig LoadConfig(string configFilePath)
	{
		return ConfigUtils.LoadConfigFromFile<SongConfig>(configFilePath, createIfNotExists: false, saveMissingFields: false);
	}

	private string GetOpenableLink(string link)
	{
		if (string.IsNullOrEmpty(link))
		{
			return string.Empty;
		}
		if (UrlUtils.IsWebUrl(link))
		{
			return link;
		}
		Logger.Warning("Ignoring link " + link + " for song " + Id + ", only http and https are allowed");
		return string.Empty;
	}

	private float? ParseDropPosition(string drop)
	{
		if (string.IsNullOrEmpty(drop))
		{
			return null;
		}
		if (TimeUtils.TryParseDuration(drop, out var seconds))
		{
			return seconds;
		}
		Logger.Warning("Ignoring drop " + drop + " for song " + Id + ", only seconds and m:ss are allowed");
		return null;
	}

	private static List<string> ReadFilePaths(string directoryPath)
	{
		List<string> list = new List<string>();
		try
		{
			list.AddRange(Directory.EnumerateFiles(directoryPath, "*", SearchOption.TopDirectoryOnly));
		}
		catch (Exception ex)
		{
			Logger.Error("Could not read files in " + directoryPath + ": " + ex.Message);
			return list;
		}
		list.Sort(StringComparer.Ordinal);
		return list;
	}

	private static string FindFile(List<string> filePaths, ICollection<string> extensions)
	{
		foreach (string filePath in filePaths)
		{
			if (HasExtension(filePath, extensions))
			{
				return filePath;
			}
		}
		return null;
	}

	private static bool HasExtension(string filePath, ICollection<string> extensions)
	{
		string extension = Path.GetExtension(filePath);
		foreach (string extension2 in extensions)
		{
			if (string.Equals(extension, extension2, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
