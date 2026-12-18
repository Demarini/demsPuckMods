using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class MusicSession
{
	private readonly FixedStringCache<FixedString64Bytes> songIdCache = new FixedStringCache<FixedString64Bytes>();

	private readonly AudioManager manager;

	private readonly SongLibrary library;

	private bool isHeld;

	public string SongId => songIdCache.Get(MusicState.Value.SongId);

	public bool IsPlaying => MusicState.Value.IsPlaying;

	public bool HasSong => !string.IsNullOrEmpty(SongId);

	public float LivePosition { get; private set; }

	private NetworkVariable<MusicState> MusicState => manager.MusicState;

	private Song CurrentSong => library.Find(SongId);

	private float SongLength
	{
		get
		{
			Song currentSong = CurrentSong;
			if (currentSong == null || !(currentSong.Duration > 0f))
			{
				return float.PositiveInfinity;
			}
			return CurrentSong.Duration;
		}
	}

	private float SecondsLeft => SongLength - LivePosition;

	public MusicSession(AudioManager manager, SongLibrary library)
	{
		this.manager = manager;
		this.library = library;
	}

	public void Reset()
	{
		LivePosition = 0f;
		isHeld = false;
	}

	public void Server_AdvancePosition()
	{
		if (IsPlaying && HasSong)
		{
			LivePosition += TimeManager.AppDeltaTime;
			if (SecondsLeft <= 0f)
			{
				Server_PlayNextSong();
			}
		}
	}

	public void Server_RefreshAfterLibraryChange()
	{
		if (!manager.IsMusicServer)
		{
			return;
		}
		Server_MeasureSongs();
		if (HasSong && CurrentSong == null)
		{
			if (IsPlaying)
			{
				Server_PlayNextSong();
			}
			else
			{
				Server_PublishSongPosition(string.Empty, 0f, isPlaying: false);
			}
		}
	}

	public void Server_MeasureSongs()
	{
		List<Song> songs = new List<Song>(library.Songs);
		Task.Run(delegate
		{
			songs.ForEach(delegate(Song song)
			{
				song.MeasureDuration();
			});
		});
	}

	public void Server_Continue(string songId, float position)
	{
		Server_PublishMusicState(songId, position, isPlaying: true, MusicState.Value.PositionSequence);
	}

	public void Server_Hold()
	{
		isHeld = true;
		Server_SetPlaying(isPlaying: false);
	}

	public void Server_ResumeForBreak(float breakSeconds)
	{
		if (!isHeld && !IsPlaying)
		{
			if (HasSong && SecondsLeft > breakSeconds)
			{
				Server_SetPlaying(isPlaying: true);
			}
			else
			{
				Server_PlayNextSong();
			}
		}
	}

	public bool Server_TryPlayDrop(float secondsUntilDrop)
	{
		Song song = FindSongWithDropAhead();
		if (isHeld || IsPlaying || song == null)
		{
			return false;
		}
		if (song != CurrentSong)
		{
			library.MarkPlayed(song);
		}
		Server_PublishSongPosition(song.Id, song.DropPosition.Value - secondsUntilDrop, isPlaying: true);
		return true;
	}

	public void Server_PlaySong(Song song)
	{
		if (manager.IsMusicServer)
		{
			library.MarkPlayed(song);
			Server_MeasureSongs();
			Server_PublishSongPosition(song.Id, 0f, isPlaying: true);
		}
	}

	public void Server_PlayNextSong()
	{
		if (library.HasSongs)
		{
			Server_PlaySong(library.NextSong);
		}
	}

	public void Server_SetPlaying(bool isPlaying)
	{
		if (IsPlaying != isPlaying)
		{
			Server_PublishMusicState(SongId, LivePosition, isPlaying, MusicState.Value.PositionSequence);
		}
	}

	public void Server_Seek(float position)
	{
		Server_PublishSongPosition(SongId, Mathf.Min(position, SongLength), IsPlaying);
	}

	private Song FindSongWithDropAhead()
	{
		Song currentSong = CurrentSong;
		if (!(LivePosition < currentSong?.DropPosition))
		{
			return library.FindNextSongWithDrop(currentSong);
		}
		return currentSong;
	}

	private void Server_PublishSongPosition(string songId, float position, bool isPlaying)
	{
		Server_PublishMusicState(songId, position, isPlaying, MusicState.Value.PositionSequence + 1);
	}

	private void Server_PublishMusicState(string songId, float position, bool isPlaying, uint positionSequence)
	{
		if (manager.IsMusicServer)
		{
			if (isPlaying)
			{
				isHeld = false;
			}
			LivePosition = Mathf.Max(position, 0f);
			MusicState.Value = new MusicState
			{
				SongId = songId,
				Position = LivePosition,
				IsPlaying = isPlaying,
				Sequence = MusicState.Value.Sequence + 1,
				PositionSequence = positionSequence
			};
		}
	}
}
