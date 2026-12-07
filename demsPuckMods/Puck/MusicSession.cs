using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class MusicSession
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MusicSession");

	private readonly FixedStringCache<FixedString64Bytes> trackIdCache = new FixedStringCache<FixedString64Bytes>();

	private readonly AudioManager manager;

	private readonly SongLibrary library;

	private readonly ConcurrentDictionary<string, float> trackLengths = new ConcurrentDictionary<string, float>();

	private float livePosition;

	private readonly object trackLengthMeasurementLock = new object();

	private bool isMeasuringTrackLengths;

	private List<Song> pendingSongsToMeasure;

	public string TrackId => trackIdCache.Get(MusicState.Value.TrackId);

	public bool IsPlaying => MusicState.Value.IsPlaying;

	public bool HasTrack => !string.IsNullOrEmpty(TrackId);

	public float LivePosition => livePosition;

	private NetworkVariable<MusicState> MusicState => manager.MusicState;

	private float TrackLength
	{
		get
		{
			if (!trackLengths.TryGetValue(TrackId, out var value))
			{
				return 0f;
			}
			return value;
		}
	}

	public MusicSession(AudioManager manager, SongLibrary library)
	{
		this.manager = manager;
		this.library = library;
	}

	public void Server_AdvancePosition()
	{
		if (MusicState.Value.IsPlaying && !MusicState.Value.TrackId.IsEmpty)
		{
			livePosition += Time.unscaledDeltaTime;
			float trackLength = TrackLength;
			if (!(trackLength <= 0f) && !(livePosition < trackLength))
			{
				Server_PlayNextTrack();
			}
		}
	}

	public void Server_RefreshAfterLibraryChange()
	{
		if (manager.IsMusicServer)
		{
			Server_MeasureTrackLengths();
			if (HasTrack && library.Find(TrackId) == null)
			{
				Server_PlayNextTrack();
			}
		}
	}

	public void Server_MeasureTrackLengths()
	{
		List<Song> list = new List<Song>(library.Songs);
		lock (trackLengthMeasurementLock)
		{
			pendingSongsToMeasure = list;
			if (isMeasuringTrackLengths)
			{
				return;
			}
			isMeasuringTrackLengths = true;
		}
		Task.Run((Action)MeasurePendingTrackLengths);
	}

	private void MeasurePendingTrackLengths()
	{
		while (true)
		{
			List<Song> list = TakePendingSongsToMeasure();
			if (list == null)
			{
				break;
			}
			MeasureTrackLengths(list);
		}
	}

	private List<Song> TakePendingSongsToMeasure()
	{
		lock (trackLengthMeasurementLock)
		{
			List<Song> list = pendingSongsToMeasure;
			pendingSongsToMeasure = null;
			if (list == null)
			{
				isMeasuringTrackLengths = false;
			}
			return list;
		}
	}

	private void MeasureTrackLengths(List<Song> songsToMeasure)
	{
		try
		{
			foreach (Song item in songsToMeasure)
			{
				MeasureTrackLength(item);
			}
		}
		catch (Exception ex)
		{
			Logger.Error("Could not measure song lengths: " + ex.Message);
		}
	}

	private void MeasureTrackLength(Song song)
	{
		float duration = song.Duration;
		trackLengths[song.Id] = duration;
		if (duration <= 0f)
		{
			Logger.Error("Could not determine the length of song " + song.Id + ", it will not advance automatically");
		}
	}

	public void Server_PlayTrack(string trackId)
	{
		if (manager.IsMusicServer)
		{
			Server_MeasureTrackLengths();
			Server_PublishTrackPosition(trackId, 0f, isPlaying: true);
		}
	}

	public void Server_PlayNextTrack()
	{
		if (library.HasSongs)
		{
			Server_PlayTrack(library.Songs[(library.FindIndex(TrackId) + 1) % library.Songs.Count].Id);
		}
	}

	public void Server_SetPlaying(bool isPlaying)
	{
		if (IsPlaying != isPlaying)
		{
			Server_PublishMusicState(TrackId, livePosition, isPlaying, MusicState.Value.PositionSequence);
		}
	}

	public void Server_Seek(float position)
	{
		Server_PublishTrackPosition(TrackId, ClampToTrackLength(position), IsPlaying);
	}

	private float ClampToTrackLength(float position)
	{
		float trackLength = TrackLength;
		if (trackLength <= 0f)
		{
			return Mathf.Max(position, 0f);
		}
		return Mathf.Clamp(position, 0f, trackLength);
	}

	private void Server_PublishTrackPosition(string trackId, float position, bool isPlaying)
	{
		Server_PublishMusicState(trackId, position, isPlaying, MusicState.Value.PositionSequence + 1);
	}

	private void Server_PublishMusicState(string trackId, float position, bool isPlaying, uint positionSequence)
	{
		if (manager.IsMusicServer)
		{
			livePosition = Mathf.Max(position, 0f);
			MusicState.Value = new MusicState
			{
				TrackId = (trackId ?? string.Empty),
				Position = livePosition,
				IsPlaying = isPlaying,
				Sequence = MusicState.Value.Sequence + 1,
				PositionSequence = positionSequence
			};
		}
	}
}
