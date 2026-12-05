using System;
using UnityEngine;

// Token: 0x0200053A RID: 1338
public class MicTester : MonoBehaviour
{
	// Token: 0x1700075B RID: 1883
	// (get) Token: 0x0600302F RID: 12335 RVA: 0x0007D4DE File Offset: 0x0007B6DE
	// (set) Token: 0x06003030 RID: 12336 RVA: 0x0007D4E6 File Offset: 0x0007B6E6
	public bool IsActive { get; private set; }

	// Token: 0x1700075C RID: 1884
	// (get) Token: 0x06003031 RID: 12337 RVA: 0x0007D4EF File Offset: 0x0007B6EF
	// (set) Token: 0x06003032 RID: 12338 RVA: 0x0007D4F7 File Offset: 0x0007B6F7
	public float Level { get; private set; }

	// Token: 0x06003033 RID: 12339 RVA: 0x0007D500 File Offset: 0x0007B700
	private void Update()
	{
		if (!this.IsActive)
		{
			return;
		}
		Player localPlayer = PlayerRegistry.LocalPlayer;
		PlayerVoiceRecorder playerVoiceRecorder = localPlayer ? localPlayer.PlayerVoiceRecorder : null;
		if (playerVoiceRecorder != null && playerVoiceRecorder.IsRecording)
		{
			this.ReleaseRecording(true);
			this.meter.Reset();
			this.Level = playerVoiceRecorder.TransmitLevel;
			return;
		}
		if (!this.ownsRecording)
		{
			SteamVoice.StartRecording();
			this.ownsRecording = true;
		}
		bool hasVoice;
		float rawLevel = this.Capture(out hasVoice);
		this.Level = this.meter.Update(rawLevel, hasVoice, Time.deltaTime);
	}

	// Token: 0x06003034 RID: 12340 RVA: 0x0007D596 File Offset: 0x0007B796
	private void OnDestroy()
	{
		this.Stop();
	}

	// Token: 0x06003035 RID: 12341 RVA: 0x0007D59E File Offset: 0x0007B79E
	public void SetActive(bool value)
	{
		if (value)
		{
			this.Begin();
			return;
		}
		this.Stop();
	}

	// Token: 0x06003036 RID: 12342 RVA: 0x0007D5B0 File Offset: 0x0007B7B0
	private void Begin()
	{
		if (this.IsActive || !SteamVoice.IsAvailable)
		{
			return;
		}
		this.IsActive = true;
		this.sampleRate = SteamVoice.GetOptimalSampleRate();
		if (this.sampleRate > 0U)
		{
			this.decompressBuffer = new byte[this.sampleRate * 2U];
		}
	}

	// Token: 0x06003037 RID: 12343 RVA: 0x0007D5F0 File Offset: 0x0007B7F0
	private void Stop()
	{
		if (!this.IsActive)
		{
			return;
		}
		this.IsActive = false;
		this.ReleaseRecording(false);
		this.meter.Reset();
		this.Level = 0f;
	}

	// Token: 0x06003038 RID: 12344 RVA: 0x0007D620 File Offset: 0x0007B820
	private float Capture(out bool hasVoice)
	{
		hasVoice = false;
		byte[] voiceData;
		uint num = SteamVoice.ReadVoice(out voiceData);
		if (num == 0U)
		{
			return 0f;
		}
		hasVoice = true;
		return VoiceUtils.ComputeLevel(voiceData, num, this.sampleRate, this.decompressBuffer);
	}

	// Token: 0x06003039 RID: 12345 RVA: 0x0007D657 File Offset: 0x0007B857
	private void ReleaseRecording(bool playerStillRecording)
	{
		if (this.ownsRecording && !playerStillRecording)
		{
			SteamVoice.StopRecording();
		}
		this.ownsRecording = false;
	}

	// Token: 0x04001249 RID: 4681
	private uint sampleRate;

	// Token: 0x0400124A RID: 4682
	private byte[] decompressBuffer;

	// Token: 0x0400124B RID: 4683
	private bool ownsRecording;

	// Token: 0x0400124C RID: 4684
	private readonly VoiceLevelMeter meter = new VoiceLevelMeter();
}
