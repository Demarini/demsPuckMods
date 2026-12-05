using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020003D2 RID: 978
public class ReplayTrack<TSample> where TSample : struct
{
	// Token: 0x17000564 RID: 1380
	// (get) Token: 0x06002204 RID: 8708 RVA: 0x0005CA59 File Offset: 0x0005AC59
	private int EndTick
	{
		get
		{
			return this.startTick + this.count - 1;
		}
	}

	// Token: 0x06002205 RID: 8709 RVA: 0x0005CA6A File Offset: 0x0005AC6A
	public ReplayTrack(int retainedTicks)
	{
		this.retainedChunks = ReplayTrack<!0>.GetChunksAlwaysCoveringAtLeast(retainedTicks);
	}

	// Token: 0x06002206 RID: 8710 RVA: 0x0005CA89 File Offset: 0x0005AC89
	private static int GetChunksAlwaysCoveringAtLeast(int retainedTicks)
	{
		if (retainedTicks <= 0)
		{
			return 0;
		}
		return Mathf.CeilToInt((float)retainedTicks / 1024f) + 1;
	}

	// Token: 0x06002207 RID: 8711 RVA: 0x0005CAA0 File Offset: 0x0005ACA0
	public void Append(int tick, in TSample sample)
	{
		if (this.count == 0)
		{
			this.startTick = tick;
			this.Store(0, sample);
			this.count = 1;
			return;
		}
		if (tick <= this.EndTick)
		{
			return;
		}
		this.RepeatLastSampleUntil(tick);
		this.Store(this.count, sample);
		this.count++;
		this.DropExpiredChunks();
	}

	// Token: 0x06002208 RID: 8712 RVA: 0x0005CAFE File Offset: 0x0005ACFE
	public bool TryGetAtOrBefore(int tick, out TSample sample)
	{
		if (this.count == 0 || tick < this.startTick)
		{
			sample = default(!0);
			return false;
		}
		sample = this.Read(Mathf.Min(tick - this.startTick, this.count - 1));
		return true;
	}

	// Token: 0x06002209 RID: 8713 RVA: 0x0005CB3C File Offset: 0x0005AD3C
	private void RepeatLastSampleUntil(int tick)
	{
		if (this.EndTick >= tick - 1)
		{
			return;
		}
		TSample tsample = this.Read(this.count - 1);
		while (this.EndTick < tick - 1)
		{
			this.Store(this.count, tsample);
			this.count++;
		}
	}

	// Token: 0x0600220A RID: 8714 RVA: 0x0005CB90 File Offset: 0x0005AD90
	private void Store(int index, in TSample sample)
	{
		while (index >= this.chunks.Count * 1024)
		{
			this.chunks.Add(this.TakeChunk());
		}
		this.chunks[index / 1024][index % 1024] = sample;
	}

	// Token: 0x0600220B RID: 8715 RVA: 0x0005CBE8 File Offset: 0x0005ADE8
	private TSample[] TakeChunk()
	{
		TSample[] result = this.spareChunk ?? new !0[1024];
		this.spareChunk = null;
		return result;
	}

	// Token: 0x0600220C RID: 8716 RVA: 0x0005CC05 File Offset: 0x0005AE05
	private TSample Read(int index)
	{
		return this.chunks[index / 1024][index % 1024];
	}

	// Token: 0x0600220D RID: 8717 RVA: 0x0005CC28 File Offset: 0x0005AE28
	private void DropExpiredChunks()
	{
		if (this.retainedChunks <= 0)
		{
			return;
		}
		while (this.chunks.Count > this.retainedChunks)
		{
			this.spareChunk = this.chunks[0];
			this.chunks.RemoveAt(0);
			this.startTick += 1024;
			this.count -= 1024;
		}
	}

	// Token: 0x04000D8E RID: 3470
	private const int ChunkSamples = 1024;

	// Token: 0x04000D8F RID: 3471
	private List<TSample[]> chunks = new List<!0[]>();

	// Token: 0x04000D90 RID: 3472
	private TSample[] spareChunk;

	// Token: 0x04000D91 RID: 3473
	private int retainedChunks;

	// Token: 0x04000D92 RID: 3474
	private int startTick;

	// Token: 0x04000D93 RID: 3475
	private int count;
}
