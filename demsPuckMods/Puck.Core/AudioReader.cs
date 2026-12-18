using System;
using System.IO;
using UnityEngine;

public class AudioReader : IDisposable
{
	private const float ChunkDurationSeconds = 1f;

	private readonly Stream stream;

	private readonly IDisposable decoder;

	private readonly Func<float[], int, int, int> decodeSamples;

	private readonly Action<int> seekToSample;

	private float[] chunkBuffer;

	public int Channels { get; }

	public int SampleRate { get; }

	public int SampleCount { get; }

	public int NextSample { get; private set; }

	public bool IsValid
	{
		get
		{
			if (Channels > 0 && SampleRate > 0)
			{
				return SampleCount > 0;
			}
			return false;
		}
	}

	public bool IsComplete { get; private set; }

	public float Duration
	{
		get
		{
			if (!IsValid)
			{
				return 0f;
			}
			return (float)SampleCount / (float)SampleRate;
		}
	}

	public AudioReader(Stream stream, IDisposable decoder, Func<float[], int, int, int> decodeSamples, Action<int> seekToSample, int channels, int sampleRate, int sampleCount)
	{
		this.stream = stream;
		this.decoder = decoder;
		this.decodeSamples = decodeSamples;
		this.seekToSample = seekToSample;
		Channels = channels;
		SampleRate = sampleRate;
		SampleCount = sampleCount;
	}

	public void StartAt(float position)
	{
		NextSample = (int)(Mathf.Repeat(position, Duration) * (float)SampleRate);
		seekToSample(NextSample);
	}

	public AudioChunk ReadChunk()
	{
		int nextSample = NextSample;
		int num = ReadSamples(ResizedChunkBuffer());
		NextSample += num / Channels;
		IsComplete = num < chunkBuffer.Length || NextSample >= SampleCount;
		if (num < chunkBuffer.Length)
		{
			Array.Resize(ref chunkBuffer, num);
		}
		return new AudioChunk
		{
			Samples = chunkBuffer,
			SampleOffset = nextSample
		};
	}

	public void Dispose()
	{
		decoder.Dispose();
		stream?.Dispose();
	}

	private float[] ResizedChunkBuffer()
	{
		int num = Math.Min((int)((float)SampleRate * 1f), SampleCount - NextSample) * Channels;
		if (chunkBuffer == null || chunkBuffer.Length != num)
		{
			chunkBuffer = new float[num];
		}
		return chunkBuffer;
	}

	private int ReadSamples(float[] samples)
	{
		int i;
		int num;
		for (i = 0; i < samples.Length; i += num)
		{
			num = decodeSamples(samples, i, samples.Length - i);
			if (num <= 0)
			{
				break;
			}
		}
		return i;
	}
}
