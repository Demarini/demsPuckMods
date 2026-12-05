using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200005D RID: 93
public class MusicPlayback
{
	// Token: 0x17000071 RID: 113
	// (get) Token: 0x060002BE RID: 702 RVA: 0x00008B58 File Offset: 0x00006D58
	private bool IsPlaying
	{
		get
		{
			return !this.isPaused && this.songEndDspTime != double.MaxValue;
		}
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x060002BF RID: 703 RVA: 0x00008B78 File Offset: 0x00006D78
	private bool IsAudible
	{
		get
		{
			return this.pauseFadeMultiplier > 0f;
		}
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x060002C0 RID: 704 RVA: 0x00008B87 File Offset: 0x00006D87
	private float Length
	{
		get
		{
			return this.output.ClipLength;
		}
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x060002C1 RID: 705 RVA: 0x00008B94 File Offset: 0x00006D94
	private float Position
	{
		get
		{
			if (!this.IsPlaying)
			{
				return Mathf.Clamp(this.pausedPosition, 0f, this.Length);
			}
			return this.PlayingPosition;
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x060002C2 RID: 706 RVA: 0x00008BBB File Offset: 0x00006DBB
	private float PlayingPosition
	{
		get
		{
			return Mathf.Clamp(this.Length - (float)(this.songEndDspTime - AudioSettings.dspTime), 0f, this.Length);
		}
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00008BE4 File Offset: 0x00006DE4
	public MusicPlayback(AudioManager manager, SongLibrary library, float fadeInDuration, float fadeOutDuration)
	{
		GlobalStateManager.MusicPlaybackState = default(MusicPlaybackState);
		this.manager = manager;
		this.library = library;
		this.fadeInDuration = fadeInDuration;
		this.fadeOutDuration = fadeOutDuration;
		this.output = new MusicOutput(manager.GetComponent<AudioSource>());
		this.loader = manager.gameObject.AddComponent<SongLoader>();
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x00008C53 File Offset: 0x00006E53
	public void ApplyFade()
	{
		this.AdvancePauseFade();
		this.output.SetFadeMultiplier(this.FadeMultiplier());
		this.PauseOutputWhenSilent();
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x00008C74 File Offset: 0x00006E74
	private void AdvancePauseFade()
	{
		float num = this.isPaused ? this.fadeOutDuration : this.fadeInDuration;
		float target = this.isPaused ? 0f : 1f;
		if (num <= 0f)
		{
			this.pauseFadeMultiplier = target;
			return;
		}
		this.pauseFadeMultiplier = Mathf.MoveTowards(this.pauseFadeMultiplier, target, Time.unscaledDeltaTime / num);
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00008CD6 File Offset: 0x00006ED6
	private void PauseOutputWhenSilent()
	{
		if (!this.isPaused || this.output.IsPaused || this.pauseFadeMultiplier > 0f)
		{
			return;
		}
		this.output.Pause();
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00008D08 File Offset: 0x00006F08
	private float FadeMultiplier()
	{
		if (!this.IsPlaying)
		{
			return this.pauseFadeMultiplier;
		}
		float a = this.EdgeFadeMultiplier(this.PlayingPosition, this.fadeInDuration);
		float b = this.EdgeFadeMultiplier((float)(this.songEndDspTime - AudioSettings.dspTime), this.fadeOutDuration);
		return Mathf.Min(this.pauseFadeMultiplier, Mathf.Min(a, b));
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00008D63 File Offset: 0x00006F63
	private float EdgeFadeMultiplier(float secondsFromEdge, float fadeDuration)
	{
		if (fadeDuration <= 0f)
		{
			return 1f;
		}
		return Mathf.Clamp01(secondsFromEdge / fadeDuration);
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x00008D7B File Offset: 0x00006F7B
	public bool HasSongEnded()
	{
		return this.loadSongCoroutine == null && AudioSettings.dspTime >= this.songEndDspTime;
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00008D98 File Offset: 0x00006F98
	public void PublishSongsLoaded()
	{
		MusicPlaybackState musicPlaybackState = GlobalStateManager.MusicPlaybackState;
		musicPlaybackState.HasSongs = this.library.HasSongs;
		GlobalStateManager.MusicPlaybackState = musicPlaybackState;
		EventManager.Trigger<MusicSongsLoaded>(new MusicSongsLoaded(this.library.HasSongs));
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00008DD8 File Offset: 0x00006FD8
	public void RefreshAfterLibraryChange()
	{
		if (ApplicationManager.IsDedicatedGameServer || this.library.CurrentSong != null)
		{
			return;
		}
		if (this.manager.IsServerDriven)
		{
			this.ApplyMusicState(this.manager.MusicState.Value);
			return;
		}
		if (this.library.HasSongs)
		{
			this.SelectNextSong();
			return;
		}
		this.ClearPlayback();
	}

	// Token: 0x060002CC RID: 716 RVA: 0x00008E38 File Offset: 0x00007038
	public void ResetAppliedState()
	{
		this.appliedSequence = 0U;
		this.appliedPositionSequence = 0U;
		this.ClearPlayback();
	}

	// Token: 0x060002CD RID: 717 RVA: 0x00008E4E File Offset: 0x0000704E
	public void Client_ApplyMusicState(MusicState musicState)
	{
		if (musicState.Sequence == this.appliedSequence)
		{
			return;
		}
		this.ApplyMusicState(musicState);
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00008E66 File Offset: 0x00007066
	public void Client_ApplyForcedMusicState(MusicState musicState)
	{
		this.ApplyMusicState(musicState, true);
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00008E70 File Offset: 0x00007070
	private void ApplyMusicState(MusicState musicState)
	{
		this.ApplyMusicState(musicState, musicState.PositionSequence != this.appliedPositionSequence);
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00008E8C File Offset: 0x0000708C
	private void ApplyMusicState(MusicState musicState, bool hasNewPosition)
	{
		if (hasNewPosition || musicState.Sequence != this.appliedSequence)
		{
			this.positionReceivedTime = Time.realtimeSinceStartup;
		}
		this.appliedSequence = musicState.Sequence;
		this.appliedPositionSequence = musicState.PositionSequence;
		if (musicState.TrackId.IsEmpty)
		{
			this.ClearPlayback();
			return;
		}
		int num = this.library.FindIndex(musicState.TrackId.ToString());
		if (num < 0)
		{
			MusicPlayback.Logger.Warning(string.Format("Server selected track {0}, which is missing locally", musicState.TrackId));
			this.ClearPlayback();
			return;
		}
		if (num == this.library.CurrentIndex)
		{
			Song currentSong = this.library.CurrentSong;
			if (!(((currentSong != null) ? currentSong.AudioClip : null) == null))
			{
				if (hasNewPosition)
				{
					this.SeekTo(this.WrapToClipLength(this.ServerPosition(musicState)), musicState.IsPlaying);
					return;
				}
				this.SetPlaying(musicState.IsPlaying);
				return;
			}
		}
		this.SelectServerSong(num, musicState);
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00008F89 File Offset: 0x00007189
	private float ServerPosition(MusicState musicState)
	{
		if (!musicState.IsPlaying)
		{
			return musicState.Position;
		}
		return musicState.Position + (Time.realtimeSinceStartup - this.positionReceivedTime);
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x00008FAD File Offset: 0x000071AD
	private float WrapToClipLength(float position)
	{
		if (this.Length <= 0f)
		{
			return 0f;
		}
		return Mathf.Repeat(position, this.Length);
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00008FCE File Offset: 0x000071CE
	private void SetPlaying(bool isPlaying)
	{
		if (isPlaying == this.IsPlaying)
		{
			return;
		}
		if (isPlaying)
		{
			this.Play();
			return;
		}
		this.Pause();
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00008FEA File Offset: 0x000071EA
	public void Next()
	{
		if (this.manager.IsServerDriven)
		{
			return;
		}
		this.SelectNextSong();
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00009000 File Offset: 0x00007200
	public void SelectNextSong()
	{
		this.SelectLocalSong(this.library.NextIndex());
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00009013 File Offset: 0x00007213
	private void Play()
	{
		this.output.Play();
		this.ApplyPlaybackState(this.output.Position, true);
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00009032 File Offset: 0x00007232
	private void Pause()
	{
		this.ApplyPlaybackState(this.Position, false);
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00009041 File Offset: 0x00007241
	private void SeekTo(float position, bool isPlaying)
	{
		this.output.SeekTo(position, isPlaying || this.IsAudible);
		this.ApplyPlaybackState(position, isPlaying);
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x00009063 File Offset: 0x00007263
	private void ApplyPlaybackState(float position, bool isPlaying)
	{
		this.isPaused = !isPlaying;
		if (isPlaying)
		{
			this.ScheduleSongEnd(position);
		}
		else
		{
			this.pausedPosition = position;
			this.CancelScheduledSongEnd();
		}
		this.PublishPlayingChange(isPlaying);
	}

	// Token: 0x060002DA RID: 730 RVA: 0x00009090 File Offset: 0x00007290
	private void PublishPlayingChange(bool isPlaying)
	{
		if (isPlaying == GlobalStateManager.MusicPlaybackState.IsPlaying)
		{
			return;
		}
		this.OnPlayingChanged(isPlaying);
	}

	// Token: 0x060002DB RID: 731 RVA: 0x000090B5 File Offset: 0x000072B5
	private void ScheduleSongEnd(float fromPosition)
	{
		this.songEndDspTime = AudioSettings.dspTime + (double)Mathf.Max(this.Length - fromPosition, 0f);
	}

	// Token: 0x060002DC RID: 732 RVA: 0x000090D6 File Offset: 0x000072D6
	private void CancelScheduledSongEnd()
	{
		this.songEndDspTime = double.MaxValue;
	}

	// Token: 0x060002DD RID: 733 RVA: 0x000090E7 File Offset: 0x000072E7
	public void ResumeLocalPlaylist()
	{
		this.isPaused = false;
		this.SelectNextSong();
	}

	// Token: 0x060002DE RID: 734 RVA: 0x000090F8 File Offset: 0x000072F8
	public void AttachSpeakers(IReadOnlyList<AudioSource> levelSpeakers)
	{
		float position = this.Position;
		bool isPlaying = this.IsPlaying;
		this.output.AttachSpeakers(levelSpeakers);
		if (this.output.HasClip)
		{
			this.SeekTo(position, isPlaying);
		}
	}

	// Token: 0x060002DF RID: 735 RVA: 0x00009134 File Offset: 0x00007334
	public void DetachSpeakers()
	{
		if (!this.output.HasSpeakers)
		{
			return;
		}
		this.AttachSpeakers(Array.Empty<AudioSource>());
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0000914F File Offset: 0x0000734F
	private void SelectLocalSong(int index)
	{
		if (!this.BeginSongSelection(index))
		{
			return;
		}
		this.loadSongCoroutine = this.manager.StartCoroutine(this.ILoadNextPlayableSong());
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x00009172 File Offset: 0x00007372
	private void SelectServerSong(int index, MusicState musicState)
	{
		this.PublishPlayingChange(musicState.IsPlaying);
		if (!this.BeginSongSelection(index))
		{
			return;
		}
		this.loadSongCoroutine = this.manager.StartCoroutine(this.ILoadServerSelectedSong(musicState));
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x000091A2 File Offset: 0x000073A2
	private bool BeginSongSelection(int index)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return false;
		}
		if (!this.library.HasSongs)
		{
			return false;
		}
		this.StopPlayback();
		this.library.Select(index);
		this.OnSongChanged(this.library.CurrentSong);
		return true;
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x000091E0 File Offset: 0x000073E0
	public void ClearPlayback()
	{
		this.StopPlayback();
		this.OnSongChanged(null);
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x000091F0 File Offset: 0x000073F0
	private void StopPlayback()
	{
		if (this.loadSongCoroutine != null)
		{
			this.manager.StopCoroutine(this.loadSongCoroutine);
		}
		this.loader.CancelPendingLoad();
		this.loadSongCoroutine = null;
		this.CancelScheduledSongEnd();
		this.pausedPosition = 0f;
		this.pauseFadeMultiplier = 0f;
		this.output.Stop();
		Song currentSong = this.library.CurrentSong;
		if (currentSong == null)
		{
			return;
		}
		currentSong.Dispose();
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00009264 File Offset: 0x00007464
	private IEnumerator ILoadServerSelectedSong(MusicState musicState)
	{
		Song song = this.library.CurrentSong;
		yield return this.ILoadSong(song);
		this.loadSongCoroutine = null;
		if (song.AudioClip == null)
		{
			song.Dispose();
			MusicPlayback.Logger.Error("Server selected track " + song.Id + ", which could not be loaded");
			yield break;
		}
		this.output.SetClip(song.AudioClip);
		this.SeekTo(this.WrapToClipLength(this.ServerPosition(musicState)), musicState.IsPlaying);
		yield break;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x0000927A File Offset: 0x0000747A
	private IEnumerator ILoadNextPlayableSong()
	{
		HashSet<Song> attemptedSongs = new HashSet<Song>();
		while (this.library.CurrentSong != null && attemptedSongs.Add(this.library.CurrentSong))
		{
			Song song = this.library.CurrentSong;
			yield return this.ILoadSong(song);
			if (song.AudioClip != null)
			{
				this.loadSongCoroutine = null;
				this.output.SetClip(song.AudioClip);
				if (!this.isPaused)
				{
					this.Play();
				}
				yield break;
			}
			song.Dispose();
			this.library.Select(this.library.NextIndex());
			song = null;
		}
		this.loadSongCoroutine = null;
		MusicPlayback.Logger.Error("No song in " + this.library.DirectoryPath + " could be loaded");
		yield break;
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x00009289 File Offset: 0x00007489
	private IEnumerator ILoadSong(Song song)
	{
		if (song.HasCoverFile)
		{
			this.loader.LoadCoverTexture(song);
		}
		this.OnSongChanged(song);
		yield return this.loader.ILoadAudioClip(song);
		yield break;
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x000092A0 File Offset: 0x000074A0
	private void OnSongChanged(Song song)
	{
		MusicPlaybackState musicPlaybackState = GlobalStateManager.MusicPlaybackState;
		musicPlaybackState.Song = song;
		musicPlaybackState.IsServerDriven = this.manager.IsServerDriven;
		GlobalStateManager.MusicPlaybackState = musicPlaybackState;
		EventManager.Trigger<MusicSongChanged>(new MusicSongChanged(song, this.manager.IsServerDriven));
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x000092EC File Offset: 0x000074EC
	private void OnPlayingChanged(bool isPlaying)
	{
		MusicPlaybackState musicPlaybackState = GlobalStateManager.MusicPlaybackState;
		musicPlaybackState.IsPlaying = isPlaying;
		GlobalStateManager.MusicPlaybackState = musicPlaybackState;
		EventManager.Trigger<MusicPlayingChanged>(new MusicPlayingChanged(isPlaying));
	}

	// Token: 0x04000159 RID: 345
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("MusicPlayback");

	// Token: 0x0400015A RID: 346
	private readonly AudioManager manager;

	// Token: 0x0400015B RID: 347
	private readonly SongLibrary library;

	// Token: 0x0400015C RID: 348
	private readonly MusicOutput output;

	// Token: 0x0400015D RID: 349
	private readonly SongLoader loader;

	// Token: 0x0400015E RID: 350
	private readonly float fadeInDuration;

	// Token: 0x0400015F RID: 351
	private readonly float fadeOutDuration;

	// Token: 0x04000160 RID: 352
	private bool isPaused;

	// Token: 0x04000161 RID: 353
	private float pauseFadeMultiplier;

	// Token: 0x04000162 RID: 354
	private double songEndDspTime = double.MaxValue;

	// Token: 0x04000163 RID: 355
	private float pausedPosition;

	// Token: 0x04000164 RID: 356
	private uint appliedSequence;

	// Token: 0x04000165 RID: 357
	private uint appliedPositionSequence;

	// Token: 0x04000166 RID: 358
	private float positionReceivedTime;

	// Token: 0x04000167 RID: 359
	private Coroutine loadSongCoroutine;
}
