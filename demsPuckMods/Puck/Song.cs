using System;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class Song
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Song");

	private static readonly string[] CoverExtensions = new string[3] { ".png", ".jpg", ".jpeg" };

	private static readonly string[] ConfigExtensions = new string[1] { ".json" };

	public AudioClip AudioClip;

	public Texture2D CoverTexture;

	private readonly string configFilePath;

	private readonly SongConfig config;

	private float duration;

	public string Id { get; }

	public string AudioFilePath { get; }

	public string CoverFilePath { get; }

	public string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(config.name))
			{
				return config.name;
			}
			return Id;
		}
	}

	public string Artist => config.artist ?? string.Empty;

	public string Link { get; }

	public float Duration
	{
		get
		{
			if (duration <= 0f)
			{
				duration = AudioUtils.ReadDuration(AudioFilePath);
			}
			return duration;
		}
	}

	public bool HasAudioFile => AudioFilePath != null;

	public bool HasCoverFile => CoverFilePath != null;

	public Song(string directoryPath)
	{
		Id = Path.GetFileName(directoryPath);
		List<string> filePaths = ReadFilePaths(directoryPath);
		AudioFilePath = FindFile(filePaths, AudioUtils.AudioExtensions);
		CoverFilePath = FindFile(filePaths, CoverExtensions);
		configFilePath = FindFile(filePaths, ConfigExtensions);
		config = LoadConfig(configFilePath) ?? new SongConfig();
		Link = GetOpenableLink(config.link);
	}

	public bool HasSameFilesAs(Song other)
	{
		if (AudioFilePath == other.AudioFilePath && CoverFilePath == other.CoverFilePath)
		{
			return configFilePath == other.configFilePath;
		}
		return false;
	}

	public void Dispose()
	{
		if (AudioClip != null)
		{
			UnityEngine.Object.Destroy(AudioClip);
		}
		if (CoverTexture != null)
		{
			UnityEngine.Object.Destroy(CoverTexture);
		}
		AudioClip = null;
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
