public class SynchronizedObjectSendPlanner
{
	private SynchronizedObjectLodSelector lodSelector = new SynchronizedObjectLodSelector();

	private uint tickCount;

	private int tickRate = 1;

	public void Configure(SynchronizedObjectBandSettings[] lodBands, SynchronizedObjectBandSettings culling, byte noOriginTickRateDivisor, float lodHysteresis, bool useHighPrecisionRotation)
	{
		lodSelector.Configure(lodBands, culling, noOriginTickRateDivisor, lodHysteresis, useHighPrecisionRotation);
	}

	public void Plan(SynchronizedObjectSnapshot snapshot, SynchronizedPlayerState playerState, uint tickCount, int tickRate, SynchronizedObjectSendBuffers buffers, SynchronizedObjectLodCounts lodCounts)
	{
		this.tickCount = tickCount;
		this.tickRate = tickRate;
		buffers.Clear();
		lodSelector.BeginPlayer(playerState.Player);
		for (int i = 0; i < snapshot.Count; i++)
		{
			PlanObject(snapshot, i, playerState, buffers, lodCounts);
		}
	}

	private void PlanObject(SynchronizedObjectSnapshot snapshot, int index, SynchronizedPlayerState playerState, SynchronizedObjectSendBuffers buffers, SynchronizedObjectLodCounts lodCounts)
	{
		SynchronizedObjectDecodedData decodedData = snapshot.GetDecodedData(index);
		SynchronizedObjectSendState orAddSendState = playerState.GetOrAddSendState(decodedData.Data.NetworkObjectId);
		orAddSendState.LodSelection = lodSelector.Select(snapshot.GetPosition(index), orAddSendState.LodSelection, snapshot.GetUsesLod(index), snapshot.GetUsesCulling(index));
		lodCounts?.Add(in orAddSendState.LodSelection);
		PlanSend(decodedData, orAddSendState, buffers);
	}

	private void PlanSend(SynchronizedObjectDecodedData current, SynchronizedObjectSendState sendState, SynchronizedObjectSendBuffers buffers)
	{
		SynchronizedObjectLodSelection lodSelection = sendState.LodSelection;
		if (tickCount % lodSelection.TickRateDivisor != 0)
		{
			return;
		}
		current = current.WithTickRateDivisor(lodSelection.TickRateDivisor);
		bool flag = IsFullSendDue(sendState);
		ushort num = (ushort)(flag ? 3071 : current.GetChangeMask(in sendState.LastSentData, lodSelection.UseHighPrecisionRotation));
		if ((num & 0x3FF) == 0)
		{
			if (sendState.IsAwake)
			{
				sendState.IsAwake = false;
				sendState.LastSentData = current;
				sendState.HasLastSentData = true;
				buffers.AddReliable(current.Data.WithAsleep());
			}
			return;
		}
		SynchronizedObjectDecodedData changes = current.WithComponentMask(num, lodSelection.UseHighPrecisionRotation);
		if (flag)
		{
			sendState.LastFullSendTick = tickCount - tickCount % (uint)tickRate;
		}
		sendState.LastSentData = (sendState.HasLastSentData ? sendState.LastSentData.Merge(in changes) : changes);
		sendState.HasLastSentData = true;
		sendState.IsAwake = true;
		if (flag)
		{
			buffers.AddReliable(changes.Data);
		}
		else
		{
			buffers.AddDelta(changes.Data);
		}
	}

	private bool IsFullSendDue(SynchronizedObjectSendState sendState)
	{
		if (!sendState.HasLastSentData)
		{
			return true;
		}
		if (!sendState.IsAwake)
		{
			return false;
		}
		return tickCount - sendState.LastFullSendTick >= (uint)tickRate;
	}
}
