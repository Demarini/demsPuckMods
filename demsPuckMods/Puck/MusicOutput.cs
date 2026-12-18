using System.Collections.Generic;
using UnityEngine;

public class MusicOutput
{
	private readonly AudioSource audioSource;

	private readonly List<AudioSource> speakers = new List<AudioSource>();

	private readonly List<AudioSource> activeSources = new List<AudioSource>();

	private readonly List<AudioSource> allSources = new List<AudioSource>();

	private readonly Dictionary<AudioSource, float> baseVolumesBySource = new Dictionary<AudioSource, float>();

	private AudioClip clip;

	private float appliedFadeMultiplier = 1f;

	public bool HasClip => clip != null;

	public bool HasSpeakers => speakers.Count > 0;

	public bool IsPaused { get; private set; } = true;

	public MusicOutput(AudioSource audioSource)
	{
		this.audioSource = audioSource;
		RebuildSourceLists();
	}

	public void AttachSpeakers(IReadOnlyList<AudioSource> levelSpeakers)
	{
		ClearSpeakers();
		audioSource.Stop();
		foreach (AudioSource levelSpeaker in levelSpeakers)
		{
			if (levelSpeaker != null)
			{
				speakers.Add(levelSpeaker);
			}
		}
		RebuildSourceLists();
		if (clip != null)
		{
			SetClip(clip);
		}
	}

	public void SetClip(AudioClip audioClip)
	{
		clip = audioClip;
		foreach (AudioSource allSource in allSources)
		{
			if (!(allSource == null))
			{
				allSource.clip = audioClip;
				allSource.loop = true;
			}
		}
	}

	public void Stop()
	{
		clip = null;
		IsPaused = true;
		foreach (AudioSource allSource in allSources)
		{
			if (!(allSource == null))
			{
				allSource.Stop();
				allSource.clip = null;
			}
		}
	}

	public void Pause()
	{
		IsPaused = true;
		foreach (AudioSource activeSource in activeSources)
		{
			if (activeSource != null)
			{
				activeSource.Pause();
			}
		}
	}

	public void SeekTo(float clipTime, bool isPlaying)
	{
		IsPaused = !isPlaying;
		if (clip == null)
		{
			return;
		}
		foreach (AudioSource activeSource in activeSources)
		{
			if (!(activeSource == null))
			{
				activeSource.Play();
				activeSource.time = clipTime;
				if (!isPlaying)
				{
					activeSource.Pause();
				}
			}
		}
	}

	public void SetFadeMultiplier(float multiplier)
	{
		if (Mathf.Approximately(multiplier, appliedFadeMultiplier))
		{
			return;
		}
		foreach (AudioSource activeSource in activeSources)
		{
			if (activeSource != null)
			{
				activeSource.volume = BaseVolume(activeSource) * multiplier;
			}
		}
		appliedFadeMultiplier = multiplier;
	}

	private void ClearSpeakers()
	{
		foreach (AudioSource speaker in speakers)
		{
			if (!(speaker == null))
			{
				speaker.Stop();
				speaker.clip = null;
			}
		}
		RestoreBaseVolumes();
		speakers.Clear();
	}

	private float BaseVolume(AudioSource source)
	{
		if (!baseVolumesBySource.TryGetValue(source, out var value))
		{
			value = source.volume;
			baseVolumesBySource[source] = value;
		}
		return value;
	}

	private void RestoreBaseVolumes()
	{
		foreach (KeyValuePair<AudioSource, float> item in baseVolumesBySource)
		{
			if (item.Key != null)
			{
				item.Key.volume = item.Value;
			}
		}
		baseVolumesBySource.Clear();
		appliedFadeMultiplier = 1f;
	}

	private void RebuildSourceLists()
	{
		activeSources.Clear();
		allSources.Clear();
		allSources.Add(audioSource);
		foreach (AudioSource speaker in speakers)
		{
			if (!(speaker == null))
			{
				activeSources.Add(speaker);
				allSources.Add(speaker);
			}
		}
		if (activeSources.Count == 0)
		{
			activeSources.Add(audioSource);
		}
	}
}
