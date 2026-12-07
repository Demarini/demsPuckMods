using UnityEngine;

public class MicTester : MonoBehaviour
{
	private uint sampleRate;

	private byte[] decompressBuffer;

	private bool ownsRecording;

	private readonly VoiceLevelMeter meter = new VoiceLevelMeter();

	public bool IsActive { get; private set; }

	public float Level { get; private set; }

	private void Update()
	{
		if (!IsActive)
		{
			return;
		}
		Player localPlayer = PlayerRegistry.LocalPlayer;
		PlayerVoiceRecorder playerVoiceRecorder = (localPlayer ? localPlayer.PlayerVoiceRecorder : null);
		if (playerVoiceRecorder != null && playerVoiceRecorder.IsRecording)
		{
			ReleaseRecording(playerStillRecording: true);
			meter.Reset();
			Level = playerVoiceRecorder.TransmitLevel;
			return;
		}
		if (!ownsRecording)
		{
			SteamVoice.StartRecording();
			ownsRecording = true;
		}
		bool hasVoice;
		float rawLevel = Capture(out hasVoice);
		Level = meter.Update(rawLevel, hasVoice, Time.deltaTime);
	}

	private void OnDestroy()
	{
		Stop();
	}

	public void SetActive(bool value)
	{
		if (value)
		{
			Begin();
		}
		else
		{
			Stop();
		}
	}

	private void Begin()
	{
		if (!IsActive && SteamVoice.IsAvailable)
		{
			IsActive = true;
			sampleRate = SteamVoice.GetOptimalSampleRate();
			if (sampleRate != 0)
			{
				decompressBuffer = new byte[sampleRate * 2];
			}
		}
	}

	private void Stop()
	{
		if (IsActive)
		{
			IsActive = false;
			ReleaseRecording(playerStillRecording: false);
			meter.Reset();
			Level = 0f;
		}
	}

	private float Capture(out bool hasVoice)
	{
		hasVoice = false;
		byte[] voiceData;
		uint num = SteamVoice.ReadVoice(out voiceData);
		if (num == 0)
		{
			return 0f;
		}
		hasVoice = true;
		return VoiceUtils.ComputeLevel(voiceData, num, sampleRate, decompressBuffer);
	}

	private void ReleaseRecording(bool playerStillRecording)
	{
		if (ownsRecording && !playerStillRecording)
		{
			SteamVoice.StopRecording();
		}
		ownsRecording = false;
	}
}
