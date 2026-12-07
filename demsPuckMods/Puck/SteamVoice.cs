using Steamworks;

public static class SteamVoice
{
	public static bool IsAvailable => SteamManager.IsInitialized;

	public static uint GetOptimalSampleRate()
	{
		if (!IsAvailable)
		{
			return 0u;
		}
		return SteamUser.GetVoiceOptimalSampleRate();
	}

	public static void StartRecording()
	{
		if (IsAvailable)
		{
			SteamUser.StartVoiceRecording();
		}
	}

	public static void StopRecording()
	{
		if (IsAvailable)
		{
			SteamUser.StopVoiceRecording();
		}
	}

	public static uint ReadVoice(out byte[] voiceData)
	{
		voiceData = null;
		if (!IsAvailable)
		{
			return 0u;
		}
		SteamUser.GetAvailableVoice(out var pcbCompressed);
		if (pcbCompressed == 0)
		{
			return 0u;
		}
		voiceData = new byte[pcbCompressed];
		SteamUser.GetVoice(bWantCompressed: true, voiceData, pcbCompressed, out var nBytesWritten);
		return nBytesWritten;
	}

	public static uint Decompress(byte[] compressed, uint length, byte[] destination, uint sampleRate)
	{
		if (!IsAvailable)
		{
			return 0u;
		}
		SteamUser.DecompressVoice(compressed, length, destination, (uint)destination.Length, out var nBytesWritten, sampleRate);
		return nBytesWritten;
	}
}
