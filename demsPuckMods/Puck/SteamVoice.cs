using System;
using Steamworks;

// Token: 0x020004ED RID: 1261
public static class SteamVoice
{
	// Token: 0x170006F7 RID: 1783
	// (get) Token: 0x06002E09 RID: 11785 RVA: 0x0007761F File Offset: 0x0007581F
	public static bool IsAvailable
	{
		get
		{
			return SteamManager.IsInitialized;
		}
	}

	// Token: 0x06002E0A RID: 11786 RVA: 0x00077626 File Offset: 0x00075826
	public static uint GetOptimalSampleRate()
	{
		if (!SteamVoice.IsAvailable)
		{
			return 0U;
		}
		return SteamUser.GetVoiceOptimalSampleRate();
	}

	// Token: 0x06002E0B RID: 11787 RVA: 0x00077636 File Offset: 0x00075836
	public static void StartRecording()
	{
		if (!SteamVoice.IsAvailable)
		{
			return;
		}
		SteamUser.StartVoiceRecording();
	}

	// Token: 0x06002E0C RID: 11788 RVA: 0x00077645 File Offset: 0x00075845
	public static void StopRecording()
	{
		if (!SteamVoice.IsAvailable)
		{
			return;
		}
		SteamUser.StopVoiceRecording();
	}

	// Token: 0x06002E0D RID: 11789 RVA: 0x00077654 File Offset: 0x00075854
	public static uint ReadVoice(out byte[] voiceData)
	{
		voiceData = null;
		if (!SteamVoice.IsAvailable)
		{
			return 0U;
		}
		uint num;
		SteamUser.GetAvailableVoice(out num);
		if (num == 0U)
		{
			return 0U;
		}
		voiceData = new byte[num];
		uint result;
		SteamUser.GetVoice(true, voiceData, num, out result);
		return result;
	}

	// Token: 0x06002E0E RID: 11790 RVA: 0x00077690 File Offset: 0x00075890
	public static uint Decompress(byte[] compressed, uint length, byte[] destination, uint sampleRate)
	{
		if (!SteamVoice.IsAvailable)
		{
			return 0U;
		}
		uint result;
		SteamUser.DecompressVoice(compressed, length, destination, (uint)destination.Length, out result, sampleRate);
		return result;
	}
}
