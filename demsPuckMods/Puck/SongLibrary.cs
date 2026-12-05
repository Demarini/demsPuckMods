using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000066 RID: 102
public class SongLibrary
{
	// Token: 0x17000092 RID: 146
	// (get) Token: 0x0600033D RID: 829 RVA: 0x0000A196 File Offset: 0x00008396
	public string DirectoryPath { get; }

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x0600033E RID: 830 RVA: 0x0000A19E File Offset: 0x0000839E
	public IReadOnlyList<Song> Songs
	{
		get
		{
			return this.songs;
		}
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x0600033F RID: 831 RVA: 0x0000A1A6 File Offset: 0x000083A6
	public bool HasSongs
	{
		get
		{
			return this.songs.Count > 0;
		}
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x06000340 RID: 832 RVA: 0x0000A1B6 File Offset: 0x000083B6
	// (set) Token: 0x06000341 RID: 833 RVA: 0x0000A1BE File Offset: 0x000083BE
	public int CurrentIndex { get; private set; } = -1;

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x06000342 RID: 834 RVA: 0x0000A1C7 File Offset: 0x000083C7
	public Song CurrentSong
	{
		get
		{
			if (this.CurrentIndex < 0 || this.CurrentIndex >= this.songs.Count)
			{
				return null;
			}
			return this.songs[this.CurrentIndex];
		}
	}

	// Token: 0x06000343 RID: 835 RVA: 0x0000A1F8 File Offset: 0x000083F8
	public SongLibrary()
	{
		this.DirectoryPath = SongLibrary.ResolveDirectoryPath();
		SongLibrary.Logger.Info("Loading songs from " + this.DirectoryPath);
		this.CreateDirectory();
		this.Reload();
		this.Shuffle();
		this.Watch();
	}

	// Token: 0x06000344 RID: 836 RVA: 0x0000A266 File Offset: 0x00008466
	public void Dispose()
	{
		if (this.watcher == null)
		{
			return;
		}
		this.watcher.Dispose();
		this.watcher = null;
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0000A283 File Offset: 0x00008483
	public bool ConsumePendingChanges()
	{
		return Interlocked.Exchange(ref this.pendingChanges, 0) == 1;
	}

	// Token: 0x06000346 RID: 838 RVA: 0x0000A294 File Offset: 0x00008494
	public bool Reload()
	{
		Song currentSong = this.CurrentSong;
		Dictionary<string, Song> dictionary = this.SongsById();
		bool flag = false;
		Dictionary<string, Song> dictionary2 = new Dictionary<string, Song>();
		string[] array = this.ReadSongDirectoryPaths();
		for (int i = 0; i < array.Length; i++)
		{
			Song song = new Song(array[i]);
			if (this.CanBeLoaded(song))
			{
				Song song2 = SongLibrary.ReuseLoadedSong(dictionary, song);
				flag |= (song2 == song);
				dictionary2[song2.Id] = song2;
			}
		}
		foreach (Song song3 in dictionary.Values)
		{
			song3.Dispose();
		}
		this.KeepPlaybackOrder(dictionary2);
		this.CurrentIndex = ((currentSong != null) ? this.songs.IndexOf(currentSong) : -1);
		if (!flag && dictionary.Count == 0)
		{
			return false;
		}
		SongLibrary.Logger.Info(string.Format("Loaded {0} songs", this.songs.Count));
		return true;
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0000A3A0 File Offset: 0x000085A0
	public void Select(int index)
	{
		this.CurrentIndex = index;
	}

	// Token: 0x06000348 RID: 840 RVA: 0x0000A3A9 File Offset: 0x000085A9
	public int NextIndex()
	{
		if (this.CurrentIndex + 1 < this.songs.Count)
		{
			return this.CurrentIndex + 1;
		}
		this.ReshuffleForNextCycle();
		return 0;
	}

	// Token: 0x06000349 RID: 841 RVA: 0x0000A3D0 File Offset: 0x000085D0
	public int FindIndex(string trackId)
	{
		for (int i = 0; i < this.songs.Count; i++)
		{
			if (this.songs[i].Id == trackId)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x0600034A RID: 842 RVA: 0x0000A410 File Offset: 0x00008610
	public Song Find(string trackId)
	{
		int num = this.FindIndex(trackId);
		if (num < 0)
		{
			return null;
		}
		return this.songs[num];
	}

	// Token: 0x0600034B RID: 843 RVA: 0x0000A438 File Offset: 0x00008638
	public List<Song> FindByNeedle(string needle)
	{
		List<Song> list = new List<Song>();
		foreach (Song song in this.songs)
		{
			if (song.Id.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				list.Add(song);
			}
		}
		return list;
	}

	// Token: 0x0600034C RID: 844 RVA: 0x0000A4A4 File Offset: 0x000086A4
	private static string ResolveDirectoryPath()
	{
		string text = CommandLineUtils.GetCommandLineArgument("--musicPath", null) ?? "./Music";
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(text);
		}
		catch (Exception ex)
		{
			SongLibrary.Logger.Error("Could not resolve music path " + text + ": " + ex.Message);
			fullPath = Path.GetFullPath("./Music");
		}
		return fullPath;
	}

	// Token: 0x0600034D RID: 845 RVA: 0x0000A510 File Offset: 0x00008710
	private void KeepPlaybackOrder(Dictionary<string, Song> loadedSongs)
	{
		List<Song> list = new List<Song>(this.songs);
		this.songs.Clear();
		foreach (Song song in list)
		{
			Song item;
			if (loadedSongs.Remove(song.Id, out item))
			{
				this.songs.Add(item);
			}
		}
		foreach (Song item2 in loadedSongs.Values)
		{
			this.songs.Add(item2);
		}
	}

	// Token: 0x0600034E RID: 846 RVA: 0x0000A5D4 File Offset: 0x000087D4
	private static Song ReuseLoadedSong(Dictionary<string, Song> previousSongs, Song song)
	{
		Song song2;
		if (!previousSongs.Remove(song.Id, out song2))
		{
			return song;
		}
		if (song2.HasSameFilesAs(song))
		{
			return song2;
		}
		song2.Dispose();
		return song;
	}

	// Token: 0x0600034F RID: 847 RVA: 0x0000A608 File Offset: 0x00008808
	private Dictionary<string, Song> SongsById()
	{
		Dictionary<string, Song> dictionary = new Dictionary<string, Song>();
		foreach (Song song in this.songs)
		{
			dictionary[song.Id] = song;
		}
		return dictionary;
	}

	// Token: 0x06000350 RID: 848 RVA: 0x0000A668 File Offset: 0x00008868
	private void Watch()
	{
		try
		{
			this.watcher = new FileSystemWatcher(this.DirectoryPath);
			this.watcher.NotifyFilter = (NotifyFilters.DirectoryName | NotifyFilters.FileName);
			this.watcher.IncludeSubdirectories = true;
			this.watcher.Created += new FileSystemEventHandler(this.MarkSongsChanged);
			this.watcher.Deleted += new FileSystemEventHandler(this.MarkSongsChanged);
			this.watcher.Renamed += new RenamedEventHandler(this.MarkSongsChanged);
			this.watcher.Error += new ErrorEventHandler(this.MarkSongsChanged);
			this.watcher.EnableRaisingEvents = true;
			SongLibrary.Logger.Info("Watching songs in " + this.DirectoryPath);
		}
		catch (Exception ex)
		{
			SongLibrary.Logger.Error("Could not watch songs in " + this.DirectoryPath + ": " + ex.Message);
		}
	}

	// Token: 0x06000351 RID: 849 RVA: 0x0000A75C File Offset: 0x0000895C
	private void CreateDirectory()
	{
		try
		{
			Directory.CreateDirectory(this.DirectoryPath);
		}
		catch (Exception ex)
		{
			SongLibrary.Logger.Error("Could not create " + this.DirectoryPath + ": " + ex.Message);
		}
	}

	// Token: 0x06000352 RID: 850 RVA: 0x0000A7B0 File Offset: 0x000089B0
	private string[] ReadSongDirectoryPaths()
	{
		string[] result;
		try
		{
			result = Directory.GetDirectories(this.DirectoryPath);
		}
		catch (Exception ex)
		{
			SongLibrary.Logger.Error("Could not read songs from " + this.DirectoryPath + ": " + ex.Message);
			result = Array.Empty<string>();
		}
		return result;
	}

	// Token: 0x06000353 RID: 851 RVA: 0x0000A80C File Offset: 0x00008A0C
	private bool CanBeLoaded(Song song)
	{
		string text = SongLibrary.RejectionReason(song);
		if (text == null)
		{
			this.rejectedSongIds.Remove(song.Id);
			return true;
		}
		if (this.rejectedSongIds.Add(song.Id))
		{
			SongLibrary.Logger.Warning(text);
		}
		return false;
	}

	// Token: 0x06000354 RID: 852 RVA: 0x0000A858 File Offset: 0x00008A58
	private static string RejectionReason(Song song)
	{
		if (!song.HasAudioFile)
		{
			return "Skipping song " + song.Id + ", it has no audio file";
		}
		if (!StringUtils.FitsInUtf8Bytes(song.Id, FixedString64Bytes.UTF8MaxLengthInBytes))
		{
			return "Skipping song " + song.Id + ", its folder name is longer than " + string.Format("{0} bytes and cannot be synchronized", FixedString64Bytes.UTF8MaxLengthInBytes);
		}
		return null;
	}

	// Token: 0x06000355 RID: 853 RVA: 0x0000A8C0 File Offset: 0x00008AC0
	private void MarkSongsChanged(object sender, EventArgs eventArgs)
	{
		Interlocked.Exchange(ref this.pendingChanges, 1);
	}

	// Token: 0x06000356 RID: 854 RVA: 0x0000A8D0 File Offset: 0x00008AD0
	private void ReshuffleForNextCycle()
	{
		Song currentSong = this.CurrentSong;
		this.Shuffle();
		if (this.songs.Count > 1 && this.songs[0] == currentSong)
		{
			List<Song> list = this.songs;
			List<Song> list2 = this.songs;
			int index = this.songs.Count - 1;
			Song value = this.songs[this.songs.Count - 1];
			Song value2 = this.songs[0];
			list[0] = value;
			list2[index] = value2;
		}
		this.CurrentIndex = this.songs.IndexOf(currentSong);
	}

	// Token: 0x06000357 RID: 855 RVA: 0x0000A96C File Offset: 0x00008B6C
	private void Shuffle()
	{
		for (int i = this.songs.Count - 1; i > 0; i--)
		{
			int num = Random.Range(0, i + 1);
			List<Song> list = this.songs;
			int index = i;
			List<Song> list2 = this.songs;
			int index2 = num;
			Song value = this.songs[num];
			Song value2 = this.songs[i];
			list[index] = value;
			list2[index2] = value2;
		}
	}

	// Token: 0x04000197 RID: 407
	private const string DefaultDirectoryPath = "./Music";

	// Token: 0x04000198 RID: 408
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SongLibrary");

	// Token: 0x0400019B RID: 411
	private readonly List<Song> songs = new List<Song>();

	// Token: 0x0400019C RID: 412
	private readonly HashSet<string> rejectedSongIds = new HashSet<string>();

	// Token: 0x0400019D RID: 413
	private FileSystemWatcher watcher;

	// Token: 0x0400019E RID: 414
	private int pendingChanges;
}
