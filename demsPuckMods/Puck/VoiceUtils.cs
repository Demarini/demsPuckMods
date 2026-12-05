using System;
using UnityEngine;

// Token: 0x02000540 RID: 1344
public static class VoiceUtils
{
	// Token: 0x06003074 RID: 12404 RVA: 0x0007E727 File Offset: 0x0007C927
	public static bool IsValidSampleRate(uint sampleRate)
	{
		return sampleRate >= 11025U && sampleRate <= 48000U;
	}

	// Token: 0x06003075 RID: 12405 RVA: 0x0007E73E File Offset: 0x0007C93E
	public static bool IsValidPacket(byte[] voiceData)
	{
		return voiceData != null && voiceData.Length != 0 && voiceData.Length <= 8192;
	}

	// Token: 0x06003076 RID: 12406 RVA: 0x0007E758 File Offset: 0x0007C958
	public static float ComputeLevel(byte[] voiceData, uint bytesRead, uint sampleRate, byte[] decompressBuffer)
	{
		if (sampleRate == 0U || decompressBuffer == null)
		{
			return 0f;
		}
		uint num = SteamVoice.Decompress(voiceData, bytesRead, decompressBuffer, sampleRate);
		double num2 = 0.0;
		int num3 = 0;
		int num4 = 0;
		while ((long)(num4 + 1) < (long)((ulong)num))
		{
			float num5 = VoiceUtils.DecodePcm16Sample(decompressBuffer, num4);
			num2 += (double)num5 * (double)num5;
			num3++;
			num4 += 2;
		}
		if (num3 == 0)
		{
			return 0f;
		}
		return Mathf.Clamp01(Mathf.Sqrt((float)(num2 / (double)num3)) * 14f);
	}

	// Token: 0x06003077 RID: 12407 RVA: 0x0007E7CC File Offset: 0x0007C9CC
	public static float DecodePcm16Sample(byte[] buffer, int index)
	{
		return (float)((short)((int)buffer[index] | (int)buffer[index + 1] << 8)) / 32768f;
	}
}
