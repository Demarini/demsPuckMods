using System;

// Token: 0x020003F8 RID: 1016
public class SynchronizedObjectSendPlanner
{
	// Token: 0x06002331 RID: 9009 RVA: 0x00060E5B File Offset: 0x0005F05B
	public void Configure(SynchronizedObjectBandSettings[] lodBands, SynchronizedObjectBandSettings culling, byte noOriginTickRateDivisor, float lodHysteresis, bool useHighPrecisionRotation)
	{
		this.lodSelector.Configure(lodBands, culling, noOriginTickRateDivisor, lodHysteresis, useHighPrecisionRotation);
	}

	// Token: 0x06002332 RID: 9010 RVA: 0x00060E70 File Offset: 0x0005F070
	public void Plan(SynchronizedObjectSnapshot snapshot, SynchronizedPlayerState playerState, uint tickCount, int tickRate, SynchronizedObjectSendBuffers buffers, SynchronizedObjectLodCounts lodCounts)
	{
		this.tickCount = tickCount;
		this.tickRate = tickRate;
		buffers.Clear();
		this.lodSelector.BeginPlayer(playerState.Player);
		for (int i = 0; i < snapshot.Count; i++)
		{
			this.PlanObject(snapshot, i, playerState, buffers, lodCounts);
		}
	}

	// Token: 0x06002333 RID: 9011 RVA: 0x00060EC4 File Offset: 0x0005F0C4
	private void PlanObject(SynchronizedObjectSnapshot snapshot, int index, SynchronizedPlayerState playerState, SynchronizedObjectSendBuffers buffers, SynchronizedObjectLodCounts lodCounts)
	{
		SynchronizedObjectData data = snapshot.GetData(index);
		ulong networkObjectId = (ulong)data.NetworkObjectId;
		SynchronizedObjectSendState sendState = playerState.GetSendState(networkObjectId);
		sendState.LodSelection = this.lodSelector.Select(snapshot.GetPosition(index), sendState.LodSelection, snapshot.GetUsesLod(index), snapshot.GetUsesCulling(index));
		if (lodCounts != null)
		{
			lodCounts.Add(sendState.LodSelection);
		}
		this.PlanSend(data, ref sendState, buffers);
		playerState.SetSendState(networkObjectId, sendState);
	}

	// Token: 0x06002334 RID: 9012 RVA: 0x00060F3C File Offset: 0x0005F13C
	private void PlanSend(SynchronizedObjectData synchronizedObjectData, ref SynchronizedObjectSendState sendState, SynchronizedObjectSendBuffers buffers)
	{
		SynchronizedObjectLodSelection lodSelection = sendState.LodSelection;
		if (this.tickCount % (uint)lodSelection.TickRateDivisor != 0U)
		{
			return;
		}
		synchronizedObjectData = synchronizedObjectData.WithTickRateDivisor(lodSelection.TickRateDivisor);
		bool flag = this.IsFullSendDue(sendState);
		ushort num = flag ? 3071 : synchronizedObjectData.GetChangeMask(sendState.LastSentData, lodSelection.UseHighPrecisionRotation);
		if ((num & 1023) == 0)
		{
			if (!sendState.IsAwake)
			{
				return;
			}
			sendState.IsAwake = false;
			sendState.LastSentData = synchronizedObjectData;
			sendState.HasLastSentData = true;
			buffers.AddReliable(synchronizedObjectData.WithAsleep());
			return;
		}
		else
		{
			SynchronizedObjectData synchronizedObjectData2 = synchronizedObjectData.WithComponentMask(num, lodSelection.UseHighPrecisionRotation);
			if (flag)
			{
				sendState.LastFullSendTick = this.GetFullSendTick(sendState, synchronizedObjectData.NetworkObjectId);
			}
			sendState.LastSentData = (sendState.HasLastSentData ? sendState.LastSentData.Merge(synchronizedObjectData2) : synchronizedObjectData2);
			sendState.HasLastSentData = true;
			sendState.IsAwake = true;
			if (flag)
			{
				buffers.AddReliable(synchronizedObjectData2);
				return;
			}
			buffers.AddDelta(synchronizedObjectData2);
			return;
		}
	}

	// Token: 0x06002335 RID: 9013 RVA: 0x0006102C File Offset: 0x0005F22C
	private bool IsFullSendDue(in SynchronizedObjectSendState sendState)
	{
		return !sendState.HasLastSentData || (sendState.IsAwake && this.tickCount - sendState.LastFullSendTick >= (uint)this.tickRate);
	}

	// Token: 0x06002336 RID: 9014 RVA: 0x0006105A File Offset: 0x0005F25A
	private uint GetFullSendTick(in SynchronizedObjectSendState sendState, ushort networkObjectId)
	{
		if (sendState.HasLastSentData)
		{
			return this.tickCount;
		}
		return this.tickCount - (uint)((int)networkObjectId % this.tickRate);
	}

	// Token: 0x04000E7E RID: 3710
	private SynchronizedObjectLodSelector lodSelector = new SynchronizedObjectLodSelector();

	// Token: 0x04000E7F RID: 3711
	private uint tickCount;

	// Token: 0x04000E80 RID: 3712
	private int tickRate = 1;
}
