using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000062 RID: 98
public class MusicSession
{
	// Token: 0x17000080 RID: 128
	// (get) Token: 0x0600030C RID: 780 RVA: 0x00009831 File Offset: 0x00007A31
	public string TrackId
	{
		get
		{
			return this.trackIdCache.Get(this.MusicState.Value.TrackId);
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x0600030D RID: 781 RVA: 0x0000984E File Offset: 0x00007A4E
	public bool IsPlaying
	{
		get
		{
			return this.MusicState.Value.IsPlaying;
		}
	}

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x0600030E RID: 782 RVA: 0x00009860 File Offset: 0x00007A60
	public bool HasTrack
	{
		get
		{
			return !string.IsNullOrEmpty(this.TrackId);
		}
	}

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x0600030F RID: 783 RVA: 0x00009870 File Offset: 0x00007A70
	public float LivePosition
	{
		get
		{
			return this.livePosition;
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x06000310 RID: 784 RVA: 0x00009878 File Offset: 0x00007A78
	private NetworkVariable<MusicState> MusicState
	{
		get
		{
			return this.manager.MusicState;
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x06000311 RID: 785 RVA: 0x00009888 File Offset: 0x00007A88
	private float TrackLength
	{
		get
		{
			float result;
			if (!this.trackLengths.TryGetValue(this.TrackId, out result))
			{
				return 0f;
			}
			return result;
		}
	}

	// Token: 0x06000312 RID: 786 RVA: 0x000098B1 File Offset: 0x00007AB1
	public MusicSession(AudioManager manager, SongLibrary library)
	{
		this.manager = manager;
		this.library = library;
	}

	// Token: 0x06000313 RID: 787 RVA: 0x000098E8 File Offset: 0x00007AE8
	public void Server_AdvancePosition()
	{
		if (!this.MusicState.Value.IsPlaying || this.MusicState.Value.TrackId.IsEmpty)
		{
			return;
		}
		this.livePosition += Time.unscaledDeltaTime;
		float trackLength = this.TrackLength;
		if (trackLength <= 0f || this.livePosition < trackLength)
		{
			return;
		}
		this.Server_PlayNextTrack();
	}

	// Token: 0x06000314 RID: 788 RVA: 0x00009953 File Offset: 0x00007B53
	public void Server_RefreshAfterLibraryChange()
	{
		if (!this.manager.IsMusicServer)
		{
			return;
		}
		this.Server_MeasureTrackLengths();
		if (this.HasTrack && this.library.Find(this.TrackId) == null)
		{
			this.Server_PlayNextTrack();
		}
	}

	// Token: 0x06000315 RID: 789 RVA: 0x0000998C File Offset: 0x00007B8C
	public void Server_MeasureTrackLengths()
	{
		List<Song> list = new List<Song>(this.library.Songs);
		object obj = this.trackLengthMeasurementLock;
		lock (obj)
		{
			this.pendingSongsToMeasure = list;
			if (this.isMeasuringTrackLengths)
			{
				return;
			}
			this.isMeasuringTrackLengths = true;
		}
		Task.Run(new Action(this.MeasurePendingTrackLengths));
	}

	// Token: 0x06000316 RID: 790 RVA: 0x00009A04 File Offset: 0x00007C04
	private void MeasurePendingTrackLengths()
	{
		for (;;)
		{
			List<Song> list = this.TakePendingSongsToMeasure();
			if (list == null)
			{
				break;
			}
			this.MeasureTrackLengths(list);
		}
	}

	// Token: 0x06000317 RID: 791 RVA: 0x00009A24 File Offset: 0x00007C24
	private List<Song> TakePendingSongsToMeasure()
	{
		object obj = this.trackLengthMeasurementLock;
		List<Song> result;
		lock (obj)
		{
			List<Song> list = this.pendingSongsToMeasure;
			this.pendingSongsToMeasure = null;
			if (list == null)
			{
				this.isMeasuringTrackLengths = false;
			}
			result = list;
		}
		return result;
	}

	// Token: 0x06000318 RID: 792 RVA: 0x00009A78 File Offset: 0x00007C78
	private void MeasureTrackLengths(List<Song> songsToMeasure)
	{
		try
		{
			foreach (Song song in songsToMeasure)
			{
				this.MeasureTrackLength(song);
			}
		}
		catch (Exception ex)
		{
			MusicSession.Logger.Error("Could not measure song lengths: " + ex.Message);
		}
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00009AF4 File Offset: 0x00007CF4
	private void MeasureTrackLength(Song song)
	{
		float duration = song.Duration;
		this.trackLengths[song.Id] = duration;
		if (duration <= 0f)
		{
			MusicSession.Logger.Error("Could not determine the length of song " + song.Id + ", it will not advance automatically");
		}
	}

	// Token: 0x0600031A RID: 794 RVA: 0x00009B41 File Offset: 0x00007D41
	public void Server_PlayTrack(string trackId)
	{
		if (!this.manager.IsMusicServer)
		{
			return;
		}
		this.Server_MeasureTrackLengths();
		this.Server_PublishTrackPosition(trackId, 0f, true);
	}

	// Token: 0x0600031B RID: 795 RVA: 0x00009B64 File Offset: 0x00007D64
	public void Server_PlayNextTrack()
	{
		if (!this.library.HasSongs)
		{
			return;
		}
		this.Server_PlayTrack(this.library.Songs[(this.library.FindIndex(this.TrackId) + 1) % this.library.Songs.Count].Id);
	}

	// Token: 0x0600031C RID: 796 RVA: 0x00009BBE File Offset: 0x00007DBE
	public void Server_SetPlaying(bool isPlaying)
	{
		if (this.IsPlaying == isPlaying)
		{
			return;
		}
		this.Server_PublishMusicState(this.TrackId, this.livePosition, isPlaying, this.MusicState.Value.PositionSequence);
	}

	// Token: 0x0600031D RID: 797 RVA: 0x00009BED File Offset: 0x00007DED
	public void Server_Seek(float position)
	{
		this.Server_PublishTrackPosition(this.TrackId, this.ClampToTrackLength(position), this.IsPlaying);
	}

	// Token: 0x0600031E RID: 798 RVA: 0x00009C08 File Offset: 0x00007E08
	private float ClampToTrackLength(float position)
	{
		float trackLength = this.TrackLength;
		if (trackLength <= 0f)
		{
			return Mathf.Max(position, 0f);
		}
		return Mathf.Clamp(position, 0f, trackLength);
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00009C3C File Offset: 0x00007E3C
	private void Server_PublishTrackPosition(string trackId, float position, bool isPlaying)
	{
		this.Server_PublishMusicState(trackId, position, isPlaying, this.MusicState.Value.PositionSequence + 1U);
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00009C5C File Offset: 0x00007E5C
	private void Server_PublishMusicState(string trackId, float position, bool isPlaying, uint positionSequence)
	{
		if (!this.manager.IsMusicServer)
		{
			return;
		}
		this.livePosition = Mathf.Max(position, 0f);
		this.MusicState.Value = new MusicState
		{
			TrackId = (trackId ?? string.Empty),
			Position = this.livePosition,
			IsPlaying = isPlaying,
			Sequence = this.MusicState.Value.Sequence + 1U,
			PositionSequence = positionSequence
		};
	}

	// Token: 0x0400017A RID: 378
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("MusicSession");

	// Token: 0x0400017B RID: 379
	private readonly FixedStringCache<FixedString64Bytes> trackIdCache = new FixedStringCache<FixedString64Bytes>();

	// Token: 0x0400017C RID: 380
	private readonly AudioManager manager;

	// Token: 0x0400017D RID: 381
	private readonly SongLibrary library;

	// Token: 0x0400017E RID: 382
	private readonly ConcurrentDictionary<string, float> trackLengths = new ConcurrentDictionary<string, float>();

	// Token: 0x0400017F RID: 383
	private float livePosition;

	// Token: 0x04000180 RID: 384
	private readonly object trackLengthMeasurementLock = new object();

	// Token: 0x04000181 RID: 385
	private bool isMeasuringTrackLengths;

	// Token: 0x04000182 RID: 386
	private List<Song> pendingSongsToMeasure;
}
