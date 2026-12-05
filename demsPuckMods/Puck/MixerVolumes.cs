using System;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000058 RID: 88
public class MixerVolumes
{
	// Token: 0x06000297 RID: 663 RVA: 0x00008009 File Offset: 0x00006209
	public MixerVolumes(AudioMixer mixer)
	{
		this.mixer = mixer;
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00008018 File Offset: 0x00006218
	public void SetGlobalVolume(float volume)
	{
		this.SetVolume("globalVolume", volume);
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00008026 File Offset: 0x00006226
	public void SetAmbientVolume(float volume)
	{
		this.SetVolume("ambientVolume", volume);
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00008034 File Offset: 0x00006234
	public void SetGameVolume(float volume)
	{
		this.SetVolume("gameVolume", volume);
		this.SetVolume("hornVolume", volume);
	}

	// Token: 0x0600029B RID: 667 RVA: 0x0000804E File Offset: 0x0000624E
	public void SetVoiceVolume(float volume)
	{
		this.SetVolume("voiceVolume", volume);
	}

	// Token: 0x0600029C RID: 668 RVA: 0x0000805C File Offset: 0x0000625C
	public void SetUIVolume(float volume)
	{
		this.SetVolume("uiVolume", volume);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x0000806A File Offset: 0x0000626A
	public void SetMusicVolume(float volume)
	{
		this.SetVolume("musicVolume", volume);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00008078 File Offset: 0x00006278
	public void SetSlowMotionLowpassCutoff(float cutoffHz)
	{
		this.mixer.SetFloat("gameLowpassCutoff", cutoffHz);
		this.mixer.SetFloat("ambientLowpassCutoff", cutoffHz);
	}

	// Token: 0x0600029F RID: 671 RVA: 0x0000809E File Offset: 0x0000629E
	public void SetSlowMotionPitch(float pitch)
	{
		this.mixer.SetFloat("gamePitch", pitch);
		this.mixer.SetFloat("ambientPitch", pitch);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x000080C4 File Offset: 0x000062C4
	private void SetVolume(string parameter, float volume)
	{
		this.mixer.SetFloat(parameter, Mathf.Log(volume + 0.001f) * 20f);
	}

	// Token: 0x04000148 RID: 328
	private readonly AudioMixer mixer;
}
