using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ReplayTrack<TSample> : IReplayTrack where TSample : struct
{
	private const int ChunkSamples = 1024;

	private readonly ObjectPool<TSample[]> chunkPool;

	private List<TSample[]> chunks = new List<TSample[]>();

	private int retainedChunks;

	private int startTick;

	private int count;

	private int EndTick => startTick + count - 1;

	public static ObjectPool<TSample[]> CreateChunkPool()
	{
		return new ObjectPool<TSample[]>(() => new TSample[1024]);
	}

	public ReplayTrack(int retainedTicks, ObjectPool<TSample[]> chunkPool)
	{
		this.chunkPool = chunkPool;
		retainedChunks = GetChunksAlwaysCoveringAtLeast(retainedTicks);
	}

	public void Release()
	{
		for (int i = 0; i < chunks.Count; i++)
		{
			chunkPool.Release(chunks[i]);
		}
		chunks.Clear();
		startTick = 0;
		count = 0;
	}

	private static int GetChunksAlwaysCoveringAtLeast(int retainedTicks)
	{
		if (retainedTicks <= 0)
		{
			return 0;
		}
		return Mathf.CeilToInt((float)retainedTicks / 1024f) + 1;
	}

	public void Append(int tick, in TSample sample)
	{
		if (count == 0)
		{
			startTick = tick;
			Store(0, in sample);
			count = 1;
		}
		else if (tick > EndTick)
		{
			RepeatLastSampleUntil(tick);
			Store(count, in sample);
			count++;
			DropExpiredChunks();
		}
	}

	public bool TryGetAtOrBefore(int tick, out TSample sample)
	{
		if (count == 0 || tick < startTick)
		{
			sample = default(TSample);
			return false;
		}
		sample = Read(Mathf.Min(tick - startTick, count - 1));
		return true;
	}

	private void RepeatLastSampleUntil(int tick)
	{
		if (EndTick < tick - 1)
		{
			TSample sample = Read(count - 1);
			while (EndTick < tick - 1)
			{
				Store(count, in sample);
				count++;
			}
		}
	}

	private void Store(int index, in TSample sample)
	{
		while (index >= chunks.Count * 1024)
		{
			chunks.Add(chunkPool.Get());
		}
		chunks[index / 1024][index % 1024] = sample;
	}

	private TSample Read(int index)
	{
		return chunks[index / 1024][index % 1024];
	}

	private void DropExpiredChunks()
	{
		if (retainedChunks > 0)
		{
			while (chunks.Count > retainedChunks)
			{
				chunkPool.Release(chunks[0]);
				chunks.RemoveAt(0);
				startTick += 1024;
				count -= 1024;
			}
		}
	}
}
