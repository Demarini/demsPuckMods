using System;
using System.Collections.Generic;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000065 RID: 101
public class Song
{
	// Token: 0x17000089 RID: 137
	// (get) Token: 0x0600032B RID: 811 RVA: 0x00009E06 File Offset: 0x00008006
	public string Id { get; }

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x0600032C RID: 812 RVA: 0x00009E0E File Offset: 0x0000800E
	public string AudioFilePath { get; }

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x0600032D RID: 813 RVA: 0x00009E16 File Offset: 0x00008016
	public string CoverFilePath { get; }

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x0600032E RID: 814 RVA: 0x00009E1E File Offset: 0x0000801E
	public string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(this.config.name))
			{
				return this.config.name;
			}
			return this.Id;
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x0600032F RID: 815 RVA: 0x00009E44 File Offset: 0x00008044
	public string Artist
	{
		get
		{
			return this.config.artist ?? string.Empty;
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x06000330 RID: 816 RVA: 0x00009E5A File Offset: 0x0000805A
	public string Link { get; }

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x06000331 RID: 817 RVA: 0x00009E62 File Offset: 0x00008062
	public float Duration
	{
		get
		{
			if (this.duration <= 0f)
			{
				this.duration = AudioUtils.ReadDuration(this.AudioFilePath);
			}
			return this.duration;
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x06000332 RID: 818 RVA: 0x00009E88 File Offset: 0x00008088
	public bool HasAudioFile
	{
		get
		{
			return this.AudioFilePath != null;
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x06000333 RID: 819 RVA: 0x00009E93 File Offset: 0x00008093
	public bool HasCoverFile
	{
		get
		{
			return this.CoverFilePath != null;
		}
	}

	// Token: 0x06000334 RID: 820 RVA: 0x00009EA0 File Offset: 0x000080A0
	public Song(string directoryPath)
	{
		this.Id = Path.GetFileName(directoryPath);
		List<string> filePaths = Song.ReadFilePaths(directoryPath);
		this.AudioFilePath = Song.FindFile(filePaths, AudioUtils.AudioExtensions);
		this.CoverFilePath = Song.FindFile(filePaths, Song.CoverExtensions);
		this.configFilePath = Song.FindFile(filePaths, Song.ConfigExtensions);
		this.config = (Song.LoadConfig(this.configFilePath) ?? new SongConfig());
		this.Link = this.GetOpenableLink(this.config.link);
	}

	// Token: 0x06000335 RID: 821 RVA: 0x00009F2A File Offset: 0x0000812A
	public bool HasSameFilesAs(Song other)
	{
		return this.AudioFilePath == other.AudioFilePath && this.CoverFilePath == other.CoverFilePath && this.configFilePath == other.configFilePath;
	}

	// Token: 0x06000336 RID: 822 RVA: 0x00009F68 File Offset: 0x00008168
	public void Dispose()
	{
		if (this.AudioClip != null)
		{
			Object.Destroy(this.AudioClip);
		}
		if (this.CoverTexture != null)
		{
			Object.Destroy(this.CoverTexture);
		}
		this.AudioClip = null;
		this.CoverTexture = null;
	}

	// Token: 0x06000337 RID: 823 RVA: 0x00009FB5 File Offset: 0x000081B5
	private static SongConfig LoadConfig(string configFilePath)
	{
		return ConfigUtils.LoadConfigFromFile<SongConfig>(configFilePath, false, false);
	}

	// Token: 0x06000338 RID: 824 RVA: 0x00009FC0 File Offset: 0x000081C0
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
		Song.Logger.Warning(string.Concat(new string[]
		{
			"Ignoring link ",
			link,
			" for song ",
			this.Id,
			", only http and https are allowed"
		}));
		return string.Empty;
	}

	// Token: 0x06000339 RID: 825 RVA: 0x0000A024 File Offset: 0x00008224
	private static List<string> ReadFilePaths(string directoryPath)
	{
		List<string> list = new List<string>();
		try
		{
			list.AddRange(Directory.EnumerateFiles(directoryPath, "*", SearchOption.TopDirectoryOnly));
		}
		catch (Exception ex)
		{
			Song.Logger.Error("Could not read files in " + directoryPath + ": " + ex.Message);
			return list;
		}
		list.Sort(StringComparer.Ordinal);
		return list;
	}

	// Token: 0x0600033A RID: 826 RVA: 0x0000A090 File Offset: 0x00008290
	private static string FindFile(List<string> filePaths, ICollection<string> extensions)
	{
		foreach (string text in filePaths)
		{
			if (Song.HasExtension(text, extensions))
			{
				return text;
			}
		}
		return null;
	}

	// Token: 0x0600033B RID: 827 RVA: 0x0000A0E8 File Offset: 0x000082E8
	private static bool HasExtension(string filePath, ICollection<string> extensions)
	{
		string extension = Path.GetExtension(filePath);
		foreach (string b in extensions)
		{
			if (string.Equals(extension, b, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0400018B RID: 395
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("Song");

	// Token: 0x0400018C RID: 396
	private static readonly string[] CoverExtensions = new string[]
	{
		".png",
		".jpg",
		".jpeg"
	};

	// Token: 0x0400018D RID: 397
	private static readonly string[] ConfigExtensions = new string[]
	{
		".json"
	};

	// Token: 0x04000191 RID: 401
	public AudioClip AudioClip;

	// Token: 0x04000192 RID: 402
	public Texture2D CoverTexture;

	// Token: 0x04000194 RID: 404
	private readonly string configFilePath;

	// Token: 0x04000195 RID: 405
	private readonly SongConfig config;

	// Token: 0x04000196 RID: 406
	private float duration;
}
