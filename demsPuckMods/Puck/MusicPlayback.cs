using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class MusicPlayback
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MusicPlayback");

	private readonly AudioManager manager;

	private readonly SongLibrary library;

	private readonly MusicOutput output;

	private readonly SongStream stream = new SongStream();

	private readonly float fadeInDuration;

	private readonly float fadeOutDuration;

	private Song currentSong;

	private bool isPaused;

	private float pauseFadeMultiplier;

	private double songEndDspTime = double.MaxValue;

	private float pausedPosition;

	private uint appliedSequence;

	private uint appliedPositionSequence;

	private float positionReceivedTime;

	private Coroutine loadSongCoroutine;

	private bool IsPlaying
	{
		get
		{
			if (!isPaused)
			{
				return songEndDspTime != double.MaxValue;
			}
			return false;
		}
	}

	private bool IsAudible => pauseFadeMultiplier > 0f;

	private float Length => stream.Length;

	public float Position
	{
		get
		{
			if (!IsPlaying)
			{
				return Mathf.Clamp(pausedPosition, 0f, Length);
			}
			return PlayingPosition;
		}
	}

	private float PlayingPosition => Mathf.Clamp(Length - (float)(songEndDspTime - AudioSettings.dspTime), 0f, Length);

	public MusicPlayback(AudioManager manager, SongLibrary library, float fadeInDuration, float fadeOutDuration)
	{
		GlobalStateManager.MusicPlaybackState = default(MusicPlaybackState);
		this.manager = manager;
		this.library = library;
		this.fadeInDuration = fadeInDuration;
		this.fadeOutDuration = fadeOutDuration;
		output = new MusicOutput(manager.GetComponent<AudioSource>());
	}

	public void Dispose()
	{
		stream.Dispose();
	}

	public void Update()
	{
		stream.DecodeAhead(Position);
		AdvancePauseFade();
		output.SetFadeMultiplier(FadeMultiplier());
		PauseOutputWhenSilent();
	}

	private void AdvancePauseFade()
	{
		float num = (isPaused ? fadeOutDuration : fadeInDuration);
		float target = (isPaused ? 0f : 1f);
		if (num <= 0f)
		{
			pauseFadeMultiplier = target;
		}
		else
		{
			pauseFadeMultiplier = Mathf.MoveTowards(pauseFadeMultiplier, target, Time.unscaledDeltaTime / num);
		}
	}

	private void PauseOutputWhenSilent()
	{
		if (isPaused && !output.IsPaused && !(pauseFadeMultiplier > 0f))
		{
			output.Pause();
		}
	}

	private float FadeMultiplier()
	{
		if (!IsPlaying)
		{
			return pauseFadeMultiplier;
		}
		float a = EdgeFadeMultiplier(PlayingPosition, fadeInDuration);
		float b = EdgeFadeMultiplier((float)(songEndDspTime - AudioSettings.dspTime), fadeOutDuration);
		return Mathf.Min(pauseFadeMultiplier, Mathf.Min(a, b));
	}

	private float EdgeFadeMultiplier(float secondsFromEdge, float fadeDuration)
	{
		if (fadeDuration <= 0f)
		{
			return 1f;
		}
		return Mathf.Clamp01(secondsFromEdge / fadeDuration);
	}

	public bool HasSongEnded()
	{
		if (loadSongCoroutine == null)
		{
			return AudioSettings.dspTime >= songEndDspTime;
		}
		return false;
	}

	public void PublishSongsLoaded()
	{
		GlobalStateManager.MusicPlaybackState = GlobalStateManager.MusicPlaybackState with
		{
			HasSongs = library.HasSongs
		};
		EventManager.Trigger(new MusicSongsLoaded(library.HasSongs));
	}

	public void RefreshAfterLibraryChange()
	{
		bool flag = currentSong != null && library.Find(currentSong.Id) == currentSong;
		if (!(ApplicationManager.IsDedicatedGameServer || flag))
		{
			if (manager.IsServerDriven)
			{
				ApplyMusicState(manager.MusicState.Value);
			}
			else if (library.HasSongs)
			{
				SelectNextSong();
			}
			else
			{
				ClearPlayback();
			}
		}
	}

	public void ResetAppliedState()
	{
		appliedSequence = 0u;
		appliedPositionSequence = 0u;
	}

	public bool TryContinue()
	{
		if (!output.HasClip)
		{
			return false;
		}
		PublishSongChange(currentSong);
		SetPlaying(isPlaying: true);
		return true;
	}

	public void Client_ApplyMusicState(MusicState musicState)
	{
		if (musicState.Sequence != appliedSequence)
		{
			ApplyMusicState(musicState);
		}
	}

	public void Client_ApplyForcedMusicState(MusicState musicState)
	{
		ApplyMusicState(musicState, hasNewPosition: true);
	}

	private void ApplyMusicState(MusicState musicState)
	{
		ApplyMusicState(musicState, musicState.PositionSequence != appliedPositionSequence);
	}

	private void ApplyMusicState(MusicState musicState, bool hasNewPosition)
	{
		if (hasNewPosition || musicState.Sequence != appliedSequence)
		{
			positionReceivedTime = Time.realtimeSinceStartup;
		}
		appliedSequence = musicState.Sequence;
		appliedPositionSequence = musicState.PositionSequence;
		if (musicState.SongId.IsEmpty)
		{
			ClearPlayback();
			return;
		}
		Song song = library.Find(musicState.SongId.ToString());
		if (song == null)
		{
			Logger.Warning($"Server selected song {musicState.SongId}, which is missing locally");
			ClearPlayback();
			return;
		}
		if (hasNewPosition && song == currentSong)
		{
			EventManager.Trigger<MusicSeeked>();
		}
		float position = WrapToLength(ServerPosition(musicState));
		if (song != currentSong || !stream.CanPlayFrom(position))
		{
			SelectServerSong(song, musicState);
			return;
		}
		if (!hasNewPosition)
		{
			SetPlaying(musicState.IsPlaying);
			return;
		}
		pauseFadeMultiplier = 0f;
		SeekTo(position, musicState.IsPlaying);
	}

	private float ServerPosition(MusicState musicState)
	{
		if (!musicState.IsPlaying)
		{
			return musicState.Position;
		}
		return musicState.Position + (Time.realtimeSinceStartup - positionReceivedTime);
	}

	private float WrapToLength(float position)
	{
		if (!(Length > 0f))
		{
			return 0f;
		}
		return Mathf.Repeat(position, Length);
	}

	private void SetPlaying(bool isPlaying)
	{
		if (isPlaying != IsPlaying)
		{
			if (isPlaying)
			{
				Play();
			}
			else
			{
				Pause();
			}
		}
	}

	public void Next()
	{
		if (!manager.IsServerDriven)
		{
			SelectNextSong();
		}
	}

	public void SelectNextSong()
	{
		if (!ApplicationManager.IsDedicatedGameServer && library.HasSongs)
		{
			BeginSongSelection(library.TakeNextSong());
			loadSongCoroutine = manager.StartCoroutine(ILoadNextPlayableSong());
		}
	}

	private void Play()
	{
		SeekTo(Position, isPlaying: true);
	}

	private void Pause()
	{
		ApplyPlaybackState(Position, isPlaying: false);
	}

	private void SeekTo(float position, bool isPlaying)
	{
		output.SeekTo(stream.GetBufferTime(position), isPlaying || IsAudible);
		ApplyPlaybackState(position, isPlaying);
	}

	private void ApplyPlaybackState(float position, bool isPlaying)
	{
		isPaused = !isPlaying;
		if (isPlaying)
		{
			ScheduleSongEnd(position);
		}
		else
		{
			pausedPosition = position;
			CancelScheduledSongEnd();
		}
		PublishPlayingChange(isPlaying);
	}

	private void PublishPlayingChange(bool isPlaying)
	{
		if (isPlaying != GlobalStateManager.MusicPlaybackState.IsPlaying)
		{
			GlobalStateManager.MusicPlaybackState = GlobalStateManager.MusicPlaybackState with
			{
				IsPlaying = isPlaying
			};
			EventManager.Trigger(new MusicPlayingChanged(isPlaying));
		}
	}

	private void ScheduleSongEnd(float fromPosition)
	{
		songEndDspTime = AudioSettings.dspTime + (double)Mathf.Max(Length - fromPosition, 0f);
	}

	private void CancelScheduledSongEnd()
	{
		songEndDspTime = double.MaxValue;
	}

	public void ResumeLocalPlaylist()
	{
		if (TryContinue())
		{
			library.MarkPlayed(currentSong);
			return;
		}
		isPaused = false;
		SelectNextSong();
	}

	public void AttachSpeakers(IReadOnlyList<AudioSource> levelSpeakers)
	{
		float position = Position;
		bool isPlaying = IsPlaying;
		output.AttachSpeakers(levelSpeakers);
		if (output.HasClip)
		{
			SeekTo(position, isPlaying);
		}
	}

	public void DetachSpeakers()
	{
		if (output.HasSpeakers)
		{
			AttachSpeakers(Array.Empty<AudioSource>());
		}
	}

	private void SelectServerSong(Song song, MusicState musicState)
	{
		PublishPlayingChange(musicState.IsPlaying);
		BeginSongSelection(song);
		loadSongCoroutine = manager.StartCoroutine(ILoadServerSelectedSong(musicState));
	}

	private void BeginSongSelection(Song song)
	{
		StopPlayback();
		currentSong = song;
		PublishSongChange(song);
	}

	public void ClearPlayback()
	{
		StopPlayback();
		PublishSongChange(null);
	}

	private void StopPlayback()
	{
		if (loadSongCoroutine != null)
		{
			manager.StopCoroutine(loadSongCoroutine);
		}
		loadSongCoroutine = null;
		stream.Close();
		CancelScheduledSongEnd();
		pausedPosition = 0f;
		pauseFadeMultiplier = 0f;
		output.Stop();
		currentSong?.Dispose();
	}

	private IEnumerator ILoadServerSelectedSong(MusicState musicState)
	{
		Song song = currentSong;
		yield return ILoadSong(song, ServerPosition(musicState));
		loadSongCoroutine = null;
		if (!stream.IsReady)
		{
			song.Dispose();
			Logger.Error("Server selected song " + song.Id + ", which could not be loaded");
		}
		else
		{
			output.SetClip(stream.Buffer);
			SeekTo(WrapToLength(ServerPosition(musicState)), musicState.IsPlaying);
		}
	}

	private IEnumerator ILoadNextPlayableSong()
	{
		HashSet<Song> failedSongs = new HashSet<Song>();
		while (currentSong != null && failedSongs.Count < library.Songs.Count)
		{
			if (!failedSongs.Contains(currentSong))
			{
				yield return ILoadSong(currentSong, 0f);
				if (stream.IsReady)
				{
					loadSongCoroutine = null;
					output.SetClip(stream.Buffer);
					if (!isPaused)
					{
						Play();
					}
					yield break;
				}
				currentSong.Dispose();
				failedSongs.Add(currentSong);
			}
			currentSong = library.TakeNextSong();
		}
		loadSongCoroutine = null;
		Logger.Error("No song in " + library.DirectoryPath + " could be loaded");
	}

	private IEnumerator ILoadSong(Song song, float startPosition)
	{
		song.LoadCover();
		PublishSongChange(song);
		yield return stream.IOpen(song.AudioFilePath, startPosition);
	}

	private void PublishSongChange(Song song)
	{
		GlobalStateManager.MusicPlaybackState = GlobalStateManager.MusicPlaybackState with
		{
			Song = song,
			IsServerDriven = manager.IsServerDriven
		};
		EventManager.Trigger(new MusicSongChanged(song, manager.IsServerDriven));
	}
}
