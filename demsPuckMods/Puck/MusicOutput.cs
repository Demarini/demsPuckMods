using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200005C RID: 92
public class MusicOutput
{
	// Token: 0x1700006C RID: 108
	// (get) Token: 0x060002AB RID: 683 RVA: 0x000084EA File Offset: 0x000066EA
	public float ClipLength
	{
		get
		{
			if (!(this.clip != null))
			{
				return 0f;
			}
			return this.clip.length;
		}
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x060002AC RID: 684 RVA: 0x0000850B File Offset: 0x0000670B
	public bool HasClip
	{
		get
		{
			return this.clip != null;
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x060002AD RID: 685 RVA: 0x00008519 File Offset: 0x00006719
	public bool HasSpeakers
	{
		get
		{
			return this.speakers.Count > 0;
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x060002AE RID: 686 RVA: 0x00008529 File Offset: 0x00006729
	// (set) Token: 0x060002AF RID: 687 RVA: 0x00008531 File Offset: 0x00006731
	public bool IsPaused { get; private set; } = true;

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000853A File Offset: 0x0000673A
	public float Position
	{
		get
		{
			if (!(this.clip != null) || !(this.FirstActiveSource() != null))
			{
				return 0f;
			}
			return this.FirstActiveSource().time;
		}
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0000856C File Offset: 0x0000676C
	public MusicOutput(AudioSource audioSource)
	{
		this.audioSource = audioSource;
		this.RebuildSourceLists();
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x000085CC File Offset: 0x000067CC
	public void AttachSpeakers(IReadOnlyList<AudioSource> levelSpeakers)
	{
		this.ClearSpeakers();
		this.audioSource.Stop();
		foreach (AudioSource audioSource in levelSpeakers)
		{
			if (audioSource != null)
			{
				this.speakers.Add(audioSource);
			}
		}
		this.RebuildSourceLists();
		if (this.clip != null)
		{
			this.SetClip(this.clip);
		}
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00008654 File Offset: 0x00006854
	public void SetClip(AudioClip audioClip)
	{
		this.clip = audioClip;
		foreach (AudioSource audioSource in this.allSources)
		{
			if (audioSource != null)
			{
				audioSource.clip = audioClip;
			}
		}
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x000086B8 File Offset: 0x000068B8
	public void Stop()
	{
		this.clip = null;
		this.IsPaused = true;
		foreach (AudioSource audioSource in this.allSources)
		{
			if (!(audioSource == null))
			{
				audioSource.Stop();
				audioSource.clip = null;
			}
		}
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x00008728 File Offset: 0x00006928
	public void Play()
	{
		this.IsPaused = false;
		foreach (AudioSource audioSource in this.activeSources)
		{
			if (!(audioSource == null))
			{
				audioSource.UnPause();
				if (!audioSource.isPlaying)
				{
					audioSource.Play();
				}
			}
		}
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00008798 File Offset: 0x00006998
	public void Pause()
	{
		this.IsPaused = true;
		foreach (AudioSource audioSource in this.activeSources)
		{
			if (audioSource != null)
			{
				audioSource.Pause();
			}
		}
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x000087FC File Offset: 0x000069FC
	public void SeekTo(float position, bool isPlaying)
	{
		this.IsPaused = !isPlaying;
		if (this.clip == null)
		{
			return;
		}
		foreach (AudioSource audioSource in this.activeSources)
		{
			if (!(audioSource == null))
			{
				audioSource.Play();
				audioSource.time = Mathf.Clamp(position, 0f, Mathf.Max(this.ClipLength - 0.05f, 0f));
				if (!isPlaying)
				{
					audioSource.Pause();
				}
			}
		}
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x000088A0 File Offset: 0x00006AA0
	public void SetFadeMultiplier(float multiplier)
	{
		if (Mathf.Approximately(multiplier, this.appliedFadeMultiplier))
		{
			return;
		}
		foreach (AudioSource audioSource in this.activeSources)
		{
			if (audioSource != null)
			{
				audioSource.volume = this.BaseVolume(audioSource) * multiplier;
			}
		}
		this.appliedFadeMultiplier = multiplier;
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0000891C File Offset: 0x00006B1C
	private void ClearSpeakers()
	{
		foreach (AudioSource audioSource in this.speakers)
		{
			if (!(audioSource == null))
			{
				audioSource.Stop();
				audioSource.clip = null;
			}
		}
		this.RestoreBaseVolumes();
		this.speakers.Clear();
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00008990 File Offset: 0x00006B90
	private float BaseVolume(AudioSource source)
	{
		float volume;
		if (!this.baseVolumesBySource.TryGetValue(source, out volume))
		{
			volume = source.volume;
			this.baseVolumesBySource[source] = volume;
		}
		return volume;
	}

	// Token: 0x060002BB RID: 699 RVA: 0x000089C4 File Offset: 0x00006BC4
	private void RestoreBaseVolumes()
	{
		foreach (KeyValuePair<AudioSource, float> keyValuePair in this.baseVolumesBySource)
		{
			if (keyValuePair.Key != null)
			{
				keyValuePair.Key.volume = keyValuePair.Value;
			}
		}
		this.baseVolumesBySource.Clear();
		this.appliedFadeMultiplier = 1f;
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00008A48 File Offset: 0x00006C48
	private AudioSource FirstActiveSource()
	{
		foreach (AudioSource audioSource in this.activeSources)
		{
			if (audioSource != null)
			{
				return audioSource;
			}
		}
		return null;
	}

	// Token: 0x060002BD RID: 701 RVA: 0x00008AA4 File Offset: 0x00006CA4
	private void RebuildSourceLists()
	{
		this.activeSources.Clear();
		this.allSources.Clear();
		this.allSources.Add(this.audioSource);
		foreach (AudioSource audioSource in this.speakers)
		{
			if (!(audioSource == null))
			{
				this.activeSources.Add(audioSource);
				this.allSources.Add(audioSource);
			}
		}
		if (this.activeSources.Count == 0)
		{
			this.activeSources.Add(this.audioSource);
		}
	}

	// Token: 0x04000150 RID: 336
	private const float SeekEndMargin = 0.05f;

	// Token: 0x04000152 RID: 338
	private readonly AudioSource audioSource;

	// Token: 0x04000153 RID: 339
	private readonly List<AudioSource> speakers = new List<AudioSource>();

	// Token: 0x04000154 RID: 340
	private readonly List<AudioSource> activeSources = new List<AudioSource>();

	// Token: 0x04000155 RID: 341
	private readonly List<AudioSource> allSources = new List<AudioSource>();

	// Token: 0x04000156 RID: 342
	private readonly Dictionary<AudioSource, float> baseVolumesBySource = new Dictionary<AudioSource, float>();

	// Token: 0x04000157 RID: 343
	private AudioClip clip;

	// Token: 0x04000158 RID: 344
	private float appliedFadeMultiplier = 1f;
}
