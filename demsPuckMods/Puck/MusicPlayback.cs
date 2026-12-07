using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class MusicPlayback
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MusicPlayback");

	private readonly AudioManager manager;

	private readonly SongLibrary library;

	private readonly MusicOutput output;

	private readonly SongLoader loader;

	private readonly float fadeInDuration;

	private readonly float fadeOutDuration;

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

	private float Length => output.ClipLength;

	private float Position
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
		loader = manager.gameObject.AddComponent<SongLoader>();
	}

	public void ApplyFade()
	{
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
		if (!ApplicationManager.IsDedicatedGameServer && library.CurrentSong == null)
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
		ClearPlayback();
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
		if (musicState.TrackId.IsEmpty)
		{
			ClearPlayback();
			return;
		}
		int num = library.FindIndex(musicState.TrackId.ToString());
		if (num < 0)
		{
			Logger.Warning($"Server selected track {musicState.TrackId}, which is missing locally");
			ClearPlayback();
		}
		else if (num != library.CurrentIndex || library.CurrentSong?.AudioClip == null)
		{
			SelectServerSong(num, musicState);
		}
		else if (hasNewPosition)
		{
			SeekTo(WrapToClipLength(ServerPosition(musicState)), musicState.IsPlaying);
		}
		else
		{
			SetPlaying(musicState.IsPlaying);
		}
	}

	private float ServerPosition(MusicState musicState)
	{
		if (!musicState.IsPlaying)
		{
			return musicState.Position;
		}
		return musicState.Position + (Time.realtimeSinceStartup - positionReceivedTime);
	}

	private float WrapToClipLength(float position)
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
		SelectLocalSong(library.NextIndex());
	}

	private void Play()
	{
		output.Play();
		ApplyPlaybackState(output.Position, isPlaying: true);
	}

	private void Pause()
	{
		ApplyPlaybackState(Position, isPlaying: false);
	}

	private void SeekTo(float position, bool isPlaying)
	{
		output.SeekTo(position, isPlaying || IsAudible);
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
			OnPlayingChanged(isPlaying);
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

	private void SelectLocalSong(int index)
	{
		if (BeginSongSelection(index))
		{
			loadSongCoroutine = manager.StartCoroutine(ILoadNextPlayableSong());
		}
	}

	private void SelectServerSong(int index, MusicState musicState)
	{
		PublishPlayingChange(musicState.IsPlaying);
		if (BeginSongSelection(index))
		{
			loadSongCoroutine = manager.StartCoroutine(ILoadServerSelectedSong(musicState));
		}
	}

	private bool BeginSongSelection(int index)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return false;
		}
		if (!library.HasSongs)
		{
			return false;
		}
		StopPlayback();
		library.Select(index);
		OnSongChanged(library.CurrentSong);
		return true;
	}

	public void ClearPlayback()
	{
		StopPlayback();
		OnSongChanged(null);
	}

	private void StopPlayback()
	{
		if (loadSongCoroutine != null)
		{
			manager.StopCoroutine(loadSongCoroutine);
		}
		loader.CancelPendingLoad();
		loadSongCoroutine = null;
		CancelScheduledSongEnd();
		pausedPosition = 0f;
		pauseFadeMultiplier = 0f;
		output.Stop();
		library.CurrentSong?.Dispose();
	}

	private IEnumerator ILoadServerSelectedSong(MusicState musicState)
	{
		Song song = library.CurrentSong;
		yield return ILoadSong(song);
		loadSongCoroutine = null;
		if (song.AudioClip == null)
		{
			song.Dispose();
			Logger.Error("Server selected track " + song.Id + ", which could not be loaded");
		}
		else
		{
			output.SetClip(song.AudioClip);
			SeekTo(WrapToClipLength(ServerPosition(musicState)), musicState.IsPlaying);
		}
	}

	private IEnumerator ILoadNextPlayableSong()
	{
		HashSet<Song> attemptedSongs = new HashSet<Song>();
		while (library.CurrentSong != null && attemptedSongs.Add(library.CurrentSong))
		{
			Song song = library.CurrentSong;
			yield return ILoadSong(song);
			if (song.AudioClip != null)
			{
				loadSongCoroutine = null;
				output.SetClip(song.AudioClip);
				if (!isPaused)
				{
					Play();
				}
				yield break;
			}
			song.Dispose();
			library.Select(library.NextIndex());
		}
		loadSongCoroutine = null;
		Logger.Error("No song in " + library.DirectoryPath + " could be loaded");
	}

	private IEnumerator ILoadSong(Song song)
	{
		if (song.HasCoverFile)
		{
			loader.LoadCoverTexture(song);
		}
		OnSongChanged(song);
		yield return loader.ILoadAudioClip(song);
	}

	private void OnSongChanged(Song song)
	{
		GlobalStateManager.MusicPlaybackState = GlobalStateManager.MusicPlaybackState with
		{
			Song = song,
			IsServerDriven = manager.IsServerDriven
		};
		EventManager.Trigger(new MusicSongChanged(song, manager.IsServerDriven));
	}

	private void OnPlayingChanged(bool isPlaying)
	{
		GlobalStateManager.MusicPlaybackState = GlobalStateManager.MusicPlaybackState with
		{
			IsPlaying = isPlaying
		};
		EventManager.Trigger(new MusicPlayingChanged(isPlaying));
	}
}
