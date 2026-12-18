using System;
using System.Collections.Generic;
using System.IO;
using NLayer;
using NVorbis;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class AudioUtils
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("AudioUtils");

	[NoAutoStaticsCleanup]
	private static readonly Dictionary<string, AudioType> AudioTypesByExtension = new Dictionary<string, AudioType>(StringComparer.OrdinalIgnoreCase)
	{
		{
			".ogg",
			AudioType.OGGVORBIS
		},
		{
			".mp3",
			AudioType.MPEG
		}
	};

	public static ICollection<string> AudioExtensions => AudioTypesByExtension.Keys;

	public static float ReadDuration(string filePath)
	{
		using AudioReader audioReader = Open(filePath);
		return audioReader?.Duration ?? 0f;
	}

	public static AudioReader Open(string filePath, float startPosition = 0f)
	{
		AudioType audioType = GetAudioType(filePath);
		if (audioType == AudioType.UNKNOWN)
		{
			return null;
		}
		FileStream fileStream = null;
		try
		{
			fileStream = File.OpenRead(filePath);
			AudioReader audioReader = ((audioType == AudioType.MPEG) ? CreateMpegReader(fileStream) : CreateOggVorbisReader(fileStream));
			if (audioReader.IsValid)
			{
				audioReader.StartAt(startPosition);
			}
			return audioReader;
		}
		catch (Exception ex)
		{
			fileStream?.Dispose();
			Logger.Error("Could not open " + filePath + ": " + ex.Message);
			return null;
		}
	}

	private static AudioType GetAudioType(string filePath)
	{
		if (filePath == null)
		{
			return AudioType.UNKNOWN;
		}
		if (!AudioTypesByExtension.TryGetValue(Path.GetExtension(filePath), out var value))
		{
			return AudioType.UNKNOWN;
		}
		return value;
	}

	private static AudioReader CreateMpegReader(Stream stream)
	{
		MpegFile file = new MpegFile(stream);
		return new AudioReader(stream, file, file.ReadSamples, delegate(int sample)
		{
			file.Position = (long)sample * (long)file.Channels * 4;
		}, file.Channels, file.SampleRate, (int)(file.Length / 4 / file.Channels));
	}

	private static AudioReader CreateOggVorbisReader(Stream stream)
	{
		VorbisReader reader = new VorbisReader(stream);
		return new AudioReader(stream, reader, reader.ReadSamples, delegate(int sample)
		{
			reader.SeekTo(sample);
		}, reader.Channels, reader.SampleRate, (int)reader.TotalSamples);
	}
}
