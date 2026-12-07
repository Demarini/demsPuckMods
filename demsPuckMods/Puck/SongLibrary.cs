using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class SongLibrary
{
	private const string DefaultDirectoryPath = "./Music";

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SongLibrary");

	private readonly List<Song> songs = new List<Song>();

	private readonly HashSet<string> rejectedSongIds = new HashSet<string>();

	private FileSystemWatcher watcher;

	private int pendingChanges;

	public string DirectoryPath { get; }

	public IReadOnlyList<Song> Songs => songs;

	public bool HasSongs => songs.Count > 0;

	public int CurrentIndex { get; private set; } = -1;

	public Song CurrentSong
	{
		get
		{
			if (CurrentIndex < 0 || CurrentIndex >= songs.Count)
			{
				return null;
			}
			return songs[CurrentIndex];
		}
	}

	public SongLibrary()
	{
		DirectoryPath = ResolveDirectoryPath();
		Logger.Info("Loading songs from " + DirectoryPath);
		CreateDirectory();
		Reload();
		Shuffle();
		Watch();
	}

	public void Dispose()
	{
		if (watcher != null)
		{
			watcher.Dispose();
			watcher = null;
		}
	}

	public bool ConsumePendingChanges()
	{
		return Interlocked.Exchange(ref pendingChanges, 0) == 1;
	}

	public bool Reload()
	{
		Song currentSong = CurrentSong;
		Dictionary<string, Song> dictionary = SongsById();
		bool flag = false;
		Dictionary<string, Song> dictionary2 = new Dictionary<string, Song>();
		string[] array = ReadSongDirectoryPaths();
		for (int i = 0; i < array.Length; i++)
		{
			Song song = new Song(array[i]);
			if (CanBeLoaded(song))
			{
				Song song2 = ReuseLoadedSong(dictionary, song);
				flag = flag || song2 == song;
				dictionary2[song2.Id] = song2;
			}
		}
		foreach (Song value in dictionary.Values)
		{
			value.Dispose();
		}
		KeepPlaybackOrder(dictionary2);
		CurrentIndex = ((currentSong != null) ? songs.IndexOf(currentSong) : (-1));
		if (!flag && dictionary.Count == 0)
		{
			return false;
		}
		Logger.Info($"Loaded {songs.Count} songs");
		return true;
	}

	public void Select(int index)
	{
		CurrentIndex = index;
	}

	public int NextIndex()
	{
		if (CurrentIndex + 1 < songs.Count)
		{
			return CurrentIndex + 1;
		}
		ReshuffleForNextCycle();
		return 0;
	}

	public int FindIndex(string trackId)
	{
		for (int i = 0; i < songs.Count; i++)
		{
			if (songs[i].Id == trackId)
			{
				return i;
			}
		}
		return -1;
	}

	public Song Find(string trackId)
	{
		int num = FindIndex(trackId);
		if (num < 0)
		{
			return null;
		}
		return songs[num];
	}

	public List<Song> FindByNeedle(string needle)
	{
		List<Song> list = new List<Song>();
		foreach (Song song in songs)
		{
			if (song.Id.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				list.Add(song);
			}
		}
		return list;
	}

	private static string ResolveDirectoryPath()
	{
		string text = CommandLineUtils.GetCommandLineArgument("--musicPath") ?? "./Music";
		try
		{
			return Path.GetFullPath(text);
		}
		catch (Exception ex)
		{
			Logger.Error("Could not resolve music path " + text + ": " + ex.Message);
			return Path.GetFullPath("./Music");
		}
	}

	private void KeepPlaybackOrder(Dictionary<string, Song> loadedSongs)
	{
		List<Song> list = new List<Song>(songs);
		songs.Clear();
		foreach (Song item in list)
		{
			if (loadedSongs.Remove(item.Id, out var value))
			{
				songs.Add(value);
			}
		}
		foreach (Song value2 in loadedSongs.Values)
		{
			songs.Add(value2);
		}
	}

	private static Song ReuseLoadedSong(Dictionary<string, Song> previousSongs, Song song)
	{
		if (!previousSongs.Remove(song.Id, out var value))
		{
			return song;
		}
		if (value.HasSameFilesAs(song))
		{
			return value;
		}
		value.Dispose();
		return song;
	}

	private Dictionary<string, Song> SongsById()
	{
		Dictionary<string, Song> dictionary = new Dictionary<string, Song>();
		foreach (Song song in songs)
		{
			dictionary[song.Id] = song;
		}
		return dictionary;
	}

	private void Watch()
	{
		try
		{
			watcher = new FileSystemWatcher(DirectoryPath);
			watcher.NotifyFilter = NotifyFilters.DirectoryName | NotifyFilters.FileName;
			watcher.IncludeSubdirectories = true;
			watcher.Created += MarkSongsChanged;
			watcher.Deleted += MarkSongsChanged;
			watcher.Renamed += MarkSongsChanged;
			watcher.Error += MarkSongsChanged;
			watcher.EnableRaisingEvents = true;
			Logger.Info("Watching songs in " + DirectoryPath);
		}
		catch (Exception ex)
		{
			Logger.Error("Could not watch songs in " + DirectoryPath + ": " + ex.Message);
		}
	}

	private void CreateDirectory()
	{
		try
		{
			Directory.CreateDirectory(DirectoryPath);
		}
		catch (Exception ex)
		{
			Logger.Error("Could not create " + DirectoryPath + ": " + ex.Message);
		}
	}

	private string[] ReadSongDirectoryPaths()
	{
		try
		{
			return Directory.GetDirectories(DirectoryPath);
		}
		catch (Exception ex)
		{
			Logger.Error("Could not read songs from " + DirectoryPath + ": " + ex.Message);
			return Array.Empty<string>();
		}
	}

	private bool CanBeLoaded(Song song)
	{
		string text = RejectionReason(song);
		if (text == null)
		{
			rejectedSongIds.Remove(song.Id);
			return true;
		}
		if (rejectedSongIds.Add(song.Id))
		{
			Logger.Warning(text);
		}
		return false;
	}

	private static string RejectionReason(Song song)
	{
		if (!song.HasAudioFile)
		{
			return "Skipping song " + song.Id + ", it has no audio file";
		}
		if (!StringUtils.FitsInUtf8Bytes(song.Id, FixedString64Bytes.UTF8MaxLengthInBytes))
		{
			return "Skipping song " + song.Id + ", its folder name is longer than " + $"{FixedString64Bytes.UTF8MaxLengthInBytes} bytes and cannot be synchronized";
		}
		return null;
	}

	private void MarkSongsChanged(object sender, EventArgs eventArgs)
	{
		Interlocked.Exchange(ref pendingChanges, 1);
	}

	private void ReshuffleForNextCycle()
	{
		Song currentSong = CurrentSong;
		Shuffle();
		if (songs.Count > 1 && songs[0] == currentSong)
		{
			List<Song> list = songs;
			List<Song> list2 = songs;
			int index = songs.Count - 1;
			Song value = songs[songs.Count - 1];
			Song value2 = songs[0];
			list[0] = value;
			list2[index] = value2;
		}
		CurrentIndex = songs.IndexOf(currentSong);
	}

	private void Shuffle()
	{
		for (int num = songs.Count - 1; num > 0; num--)
		{
			int num2 = UnityEngine.Random.Range(0, num + 1);
			List<Song> list = songs;
			int index = num;
			List<Song> list2 = songs;
			int index2 = num2;
			Song value = songs[num2];
			Song value2 = songs[num];
			list[index] = value;
			list2[index2] = value2;
		}
	}
}
