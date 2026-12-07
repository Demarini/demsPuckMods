using UnityEngine;

public static class VoiceUtils
{
	public static bool IsValidSampleRate(uint sampleRate)
	{
		if (sampleRate >= 11025)
		{
			return sampleRate <= 48000;
		}
		return false;
	}

	public static bool IsValidPacket(byte[] voiceData)
	{
		if (voiceData != null && voiceData.Length != 0)
		{
			return voiceData.Length <= 8192;
		}
		return false;
	}

	public static float ComputeLevel(byte[] voiceData, uint bytesRead, uint sampleRate, byte[] decompressBuffer)
	{
		if (sampleRate == 0 || decompressBuffer == null)
		{
			return 0f;
		}
		uint num = SteamVoice.Decompress(voiceData, bytesRead, decompressBuffer, sampleRate);
		double num2 = 0.0;
		int num3 = 0;
		for (int i = 0; i + 1 < num; i += 2)
		{
			float num4 = DecodePcm16Sample(decompressBuffer, i);
			num2 += (double)num4 * (double)num4;
			num3++;
		}
		if (num3 == 0)
		{
			return 0f;
		}
		return Mathf.Clamp01(Mathf.Sqrt((float)(num2 / (double)num3)) * 14f);
	}

	public static float DecodePcm16Sample(byte[] buffer, int index)
	{
		return (float)(short)(buffer[index] | (buffer[index + 1] << 8)) / 32768f;
	}
}
