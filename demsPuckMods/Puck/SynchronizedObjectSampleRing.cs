using System;

// Token: 0x020003E5 RID: 997
public class SynchronizedObjectSampleRing
{
	// Token: 0x17000572 RID: 1394
	// (get) Token: 0x060022A3 RID: 8867 RVA: 0x0005F267 File Offset: 0x0005D467
	// (set) Token: 0x060022A4 RID: 8868 RVA: 0x0005F26F File Offset: 0x0005D46F
	public int Count { get; private set; }

	// Token: 0x060022A5 RID: 8869 RVA: 0x0005F278 File Offset: 0x0005D478
	public SynchronizedObjectSampleRing(int capacity)
	{
		this.samples = new SynchronizedObjectSample[capacity];
	}

	// Token: 0x17000573 RID: 1395
	public SynchronizedObjectSample this[int index]
	{
		get
		{
			return this.samples[(this.head + index) % this.samples.Length];
		}
	}

	// Token: 0x17000574 RID: 1396
	// (get) Token: 0x060022A7 RID: 8871 RVA: 0x0005F2AA File Offset: 0x0005D4AA
	public SynchronizedObjectSample Newest
	{
		get
		{
			return this[this.Count - 1];
		}
	}

	// Token: 0x17000575 RID: 1397
	// (get) Token: 0x060022A8 RID: 8872 RVA: 0x0005F2BA File Offset: 0x0005D4BA
	public SynchronizedObjectSample Oldest
	{
		get
		{
			return this[0];
		}
	}

	// Token: 0x060022A9 RID: 8873 RVA: 0x0005F2C4 File Offset: 0x0005D4C4
	public void Append(in SynchronizedObjectSample sample)
	{
		this.samples[(this.head + this.Count) % this.samples.Length] = sample;
		if (this.Count < this.samples.Length)
		{
			int count = this.Count;
			this.Count = count + 1;
			return;
		}
		this.head = (this.head + 1) % this.samples.Length;
	}

	// Token: 0x060022AA RID: 8874 RVA: 0x0005F330 File Offset: 0x0005D530
	public void Reset()
	{
		this.head = 0;
		this.Count = 0;
	}

	// Token: 0x04000DFF RID: 3583
	private SynchronizedObjectSample[] samples;

	// Token: 0x04000E00 RID: 3584
	private int head;
}
