using System;
using System.Collections;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class SongStream
{
	public const string BufferName = "Music";

	private const int BufferSeconds = 15;

	private const float DecodeAheadSeconds = 10f;

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SongStream");

	private Task<AudioReader> openTask;

	private AudioReader reader;

	private Task<AudioChunk> chunkTask;

	private bool isDecoding;

	private int startSample;

	private int decodedSample;

	public AudioClip Buffer { get; private set; }

	public float Length
	{
		get
		{
			if (reader == null)
			{
				return 0f;
			}
			return reader.Duration;
		}
	}

	public bool IsReady
	{
		get
		{
			if (reader != null)
			{
				return decodedSample > startSample;
			}
			return false;
		}
	}

	public IEnumerator IOpen(string filePath, float position)
	{
		Close();
		Task<AudioReader> task = (openTask = Task.Run(() => AudioUtils.Open(filePath, position)));
		while (!task.IsCompleted)
		{
			yield return null;
		}
		openTask = null;
		reader = task.Result;
		if (reader != null && reader.IsValid)
		{
			startSample = reader.NextSample;
			decodedSample = startSample;
			isDecoding = true;
			PrepareBuffer();
			while (isDecoding && !IsReady)
			{
				DecodeAhead(position);
				yield return null;
			}
		}
	}

	public void DecodeAhead(float position)
	{
		if (chunkTask != null && chunkTask.IsCompleted)
		{
			WriteDecodedChunk();
		}
		bool flag = isDecoding && decodedSample < GetSample(position + 10f);
		if (chunkTask == null && flag)
		{
			chunkTask = Task.Run((Func<AudioChunk>)reader.ReadChunk);
		}
	}

	public bool CanPlayFrom(float position)
	{
		if (!IsReady)
		{
			return false;
		}
		int sample = GetSample(position);
		if (sample >= Mathf.Max(startSample, decodedSample - Buffer.samples))
		{
			return sample <= decodedSample;
		}
		return false;
	}

	public float GetBufferTime(float position)
	{
		return Mathf.Repeat(position - (float)startSample / (float)reader.SampleRate, 15f);
	}

	public void Close()
	{
		openTask?.ContinueWith(delegate(Task<AudioReader> task)
		{
			task.Result?.Dispose();
		}, TaskContinuationOptions.OnlyOnRanToCompletion);
		AudioReader closingReader = reader;
		if (chunkTask != null)
		{
			chunkTask.ContinueWith(delegate
			{
				closingReader.Dispose();
			});
		}
		else
		{
			closingReader?.Dispose();
		}
		openTask = null;
		reader = null;
		chunkTask = null;
		isDecoding = false;
	}

	public void Dispose()
	{
		Close();
		if (Buffer != null)
		{
			UnityEngine.Object.Destroy(Buffer);
		}
	}

	private void PrepareBuffer()
	{
		if (!(Buffer != null) || Buffer.channels != reader.Channels || Buffer.frequency != reader.SampleRate)
		{
			if (Buffer != null)
			{
				UnityEngine.Object.Destroy(Buffer);
			}
			Buffer = AudioClip.Create("Music", 15 * reader.SampleRate, reader.Channels, reader.SampleRate, stream: false);
		}
	}

	private void WriteDecodedChunk()
	{
		Task<AudioChunk> task = chunkTask;
		chunkTask = null;
		if (task.IsFaulted)
		{
			Logger.Error("Failed to decode audio: " + task.Exception?.GetBaseException().Message);
			isDecoding = false;
			Buffer.SetData(new float[Buffer.samples * Buffer.channels], 0);
			return;
		}
		AudioChunk result = task.Result;
		if (result.Samples.Length != 0)
		{
			Buffer.SetData(result.Samples, (result.SampleOffset - startSample) % Buffer.samples);
		}
		decodedSample = reader.NextSample;
		isDecoding = !reader.IsComplete;
	}

	private int GetSample(float position)
	{
		return (int)(position * (float)reader.SampleRate);
	}
}
