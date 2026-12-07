using UnityEngine;
using UnityEngine.Audio;

public class MixerVolumes
{
	private readonly AudioMixer mixer;

	public MixerVolumes(AudioMixer mixer)
	{
		this.mixer = mixer;
	}

	public void SetGlobalVolume(float volume)
	{
		SetVolume("globalVolume", volume);
	}

	public void SetAmbientVolume(float volume)
	{
		SetVolume("ambientVolume", volume);
	}

	public void SetGameVolume(float volume)
	{
		SetVolume("gameVolume", volume);
		SetVolume("hornVolume", volume);
	}

	public void SetVoiceVolume(float volume)
	{
		SetVolume("voiceVolume", volume);
	}

	public void SetUIVolume(float volume)
	{
		SetVolume("uiVolume", volume);
	}

	public void SetMusicVolume(float volume)
	{
		SetVolume("musicVolume", volume);
	}

	public void SetSlowMotionLowpassCutoff(float cutoffHz)
	{
		mixer.SetFloat("gameLowpassCutoff", cutoffHz);
		mixer.SetFloat("ambientLowpassCutoff", cutoffHz);
	}

	public void SetSlowMotionPitch(float pitch)
	{
		mixer.SetFloat("gamePitch", pitch);
		mixer.SetFloat("ambientPitch", pitch);
	}

	private void SetVolume(string parameter, float volume)
	{
		mixer.SetFloat(parameter, Mathf.Log(volume + 0.001f) * 20f);
	}
}
