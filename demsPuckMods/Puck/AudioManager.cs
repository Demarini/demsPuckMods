using System;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000088 RID: 136
public class AudioManager : MonoBehaviourSingleton<AudioManager>
{
	// Token: 0x060004A8 RID: 1192 RVA: 0x00019ADA File Offset: 0x00017CDA
	public void SetGlobalVolume(float volume)
	{
		this.mixer.SetFloat("globalVolume", Mathf.Log(volume + 0.001f) * 20f);
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x00019AFF File Offset: 0x00017CFF
	public void SetAmbientVolume(float volume)
	{
		this.mixer.SetFloat("ambientVolume", Mathf.Log(volume + 0.001f) * 20f);
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x00019B24 File Offset: 0x00017D24
	public void SetGameVolume(float volume)
	{
		this.mixer.SetFloat("gameVolume", Mathf.Log(volume + 0.001f) * 20f);
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x00019B49 File Offset: 0x00017D49
	public void SetVoiceVolume(float volume)
	{
		this.mixer.SetFloat("voiceVolume", Mathf.Log(volume + 0.001f) * 20f);
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x00019B6E File Offset: 0x00017D6E
	public void SetUIVolume(float volume)
	{
		this.mixer.SetFloat("uiVolume", Mathf.Log(volume + 0.001f) * 20f);
	}

	// Token: 0x040002DF RID: 735
	[Header("References")]
	[SerializeField]
	private AudioMixer mixer;
}
