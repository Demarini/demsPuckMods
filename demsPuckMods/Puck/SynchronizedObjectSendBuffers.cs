using System;
using System.Collections.Generic;

// Token: 0x020003F7 RID: 1015
public class SynchronizedObjectSendBuffers
{
	// Token: 0x06002328 RID: 9000 RVA: 0x00060D79 File Offset: 0x0005EF79
	public void AddDelta(SynchronizedObjectData data)
	{
		this.deltas.Add(data);
	}

	// Token: 0x06002329 RID: 9001 RVA: 0x00060D87 File Offset: 0x0005EF87
	public void AddReliable(SynchronizedObjectData data)
	{
		this.reliables.Add(data);
	}

	// Token: 0x0600232A RID: 9002 RVA: 0x00060D95 File Offset: 0x0005EF95
	public SynchronizedObjectData[] TakeDeltas()
	{
		return this.Take(this.deltas);
	}

	// Token: 0x0600232B RID: 9003 RVA: 0x00060DA3 File Offset: 0x0005EFA3
	public SynchronizedObjectData[] TakeReliables()
	{
		return this.Take(this.reliables);
	}

	// Token: 0x0600232C RID: 9004 RVA: 0x00060DB1 File Offset: 0x0005EFB1
	public void Clear()
	{
		this.deltas.Clear();
		this.reliables.Clear();
	}

	// Token: 0x0600232D RID: 9005 RVA: 0x00060DC9 File Offset: 0x0005EFC9
	public void Reset()
	{
		this.Clear();
		this.resultsByLength.Clear();
	}

	// Token: 0x0600232E RID: 9006 RVA: 0x00060DDC File Offset: 0x0005EFDC
	private SynchronizedObjectData[] Take(List<SynchronizedObjectData> buffer)
	{
		SynchronizedObjectData[] reusableResult = this.GetReusableResult(buffer.Count);
		buffer.CopyTo(reusableResult);
		return reusableResult;
	}

	// Token: 0x0600232F RID: 9007 RVA: 0x00060E00 File Offset: 0x0005F000
	private SynchronizedObjectData[] GetReusableResult(int length)
	{
		SynchronizedObjectData[] array;
		if (!this.resultsByLength.TryGetValue(length, out array))
		{
			array = new SynchronizedObjectData[length];
			this.resultsByLength.Add(length, array);
		}
		return array;
	}

	// Token: 0x04000E7B RID: 3707
	private List<SynchronizedObjectData> deltas = new List<SynchronizedObjectData>();

	// Token: 0x04000E7C RID: 3708
	private List<SynchronizedObjectData> reliables = new List<SynchronizedObjectData>();

	// Token: 0x04000E7D RID: 3709
	private Dictionary<int, SynchronizedObjectData[]> resultsByLength = new Dictionary<int, SynchronizedObjectData[]>();
}
