using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class SongLibrary
{
	private const string DefaultDirectoryPath = "./Music";

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SongLibrary");

	private readonly List<Song> songs = new List<Song>();

	private readonly HashSet<string> rejectedSongIds = new HashSet<string>();

	private int playedCount;

	private FileSystemWatcher watcher;

	private int pendingChanges;

	public string DirectoryPath { get; }

	public IReadOnlyList<Song> Songs => songs;

	public bool HasSongs => songs.Count > 0;

	public Song NextSong
	{
		get
		{
			if (!HasSongs)
			{
				return null;
			}
			return songs[playedCount];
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
		StartNewRoundWhenAllPlayed();
		if (!flag && dictionary.Count == 0)
		{
			return false;
		}
		Logger.Info($"Loaded {songs.Count} songs");
		return true;
	}

	public Song TakeNextSong()
	{
		Song nextSong = NextSong;
		if (nextSong != null)
		{
			MarkPlayed(nextSong);
		}
		return nextSong;
	}

	public void MarkPlayed(Song song)
	{
		int num = songs.IndexOf(song);
		songs.RemoveAt(num);
		if (num < playedCount)
		{
			playedCount--;
		}
		songs.Insert(playedCount, song);
		playedCount++;
		StartNewRoundWhenAllPlayed();
	}

	public Song FindNextSongWithDrop(Song currentSong)
	{
		return songs.Skip(playedCount).Concat(songs.Take(playedCount)).FirstOrDefault((Song song) => song != currentSong && song.DropPosition.HasValue);
	}

	public Song Find(string songId)
	{
		foreach (Song song in songs)
		{
			if (song.Id == songId)
			{
				return song;
			}
		}
		return null;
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
		int num = playedCount;
		songs.Clear();
		playedCount = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (loadedSongs.Remove(list[i].Id, out var value))
			{
				songs.Add(value);
				if (i < num)
				{
					playedCount++;
				}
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
		bool flag = !ApplicationManager.IsDedicatedGameServer;
		if (!song.HasAudioFile && (flag || song.Duration <= 0f))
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

	private void StartNewRoundWhenAllPlayed()
	{
		if (HasSongs && playedCount >= songs.Count)
		{
			Song song = songs[songs.Count - 1];
			Shuffle();
			if (songs[0] == song)
			{
				List<Song> list = songs;
				List<Song> list2 = songs;
				int index = songs.Count - 1;
				Song value = songs[songs.Count - 1];
				Song value2 = songs[0];
				list[0] = value;
				list2[index] = value2;
			}
			playedCount = 0;
		}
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
