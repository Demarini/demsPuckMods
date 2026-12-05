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

	public static AudioReader Open(string filePath)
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
			return (audioType == AudioType.MPEG) ? CreateMpegReader(fileStream) : CreateOggVorbisReader(fileStream);
		}
		catch (Exception ex)
		{
			fileStream?.Dispose();
			Logger.Error("Could not open " + filePath + ": " + ex.Message);
			return null;
		}
	}

	public static AudioClip CreateAudioClip(string name, AudioReader reader)
	{
		if (reader == null || !reader.IsValid)
		{
			return null;
		}
		return AudioClip.Create(name, reader.SampleCount, reader.Channels, reader.SampleRate, stream: false);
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
		MpegFile mpegFile = new MpegFile(stream);
		return new AudioReader(stream, mpegFile, mpegFile.ReadSamples, mpegFile.Channels, mpegFile.SampleRate, (int)(mpegFile.Length / 4 / mpegFile.Channels));
	}

	private static AudioReader CreateOggVorbisReader(Stream stream)
	{
		VorbisReader vorbisReader = new VorbisReader(stream);
		return new AudioReader(stream, vorbisReader, vorbisReader.ReadSamples, vorbisReader.Channels, vorbisReader.SampleRate, (int)vorbisReader.TotalSamples);
	}
}
