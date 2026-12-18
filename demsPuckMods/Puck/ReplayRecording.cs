using System.Collections.Generic;
using UnityEngine.Pool;

public class ReplayRecording
{
	public int TickCount;

	private List<ReplayDiscreteEvent> events = new List<ReplayDiscreteEvent>();

	private List<IReplayTrack> tracks = new List<IReplayTrack>();

	public List<ReplayDiscreteEvent> Events => events;

	public int LastTick => TickCount - 1;

	public void AddEvent(int tick, ReplayEventType type, object data)
	{
		events.Insert(GetIndexAfterTick(tick), new ReplayDiscreteEvent
		{
			Tick = tick,
			Type = type,
			Data = data
		});
	}

	public ReplayTrack<TSample> AddTrack<TSample>(int retainedTicks, ObjectPool<TSample[]> chunkPool) where TSample : struct
	{
		ReplayTrack<TSample> replayTrack = new ReplayTrack<TSample>(retainedTicks, chunkPool);
		tracks.Add(replayTrack);
		return replayTrack;
	}

	public void Release()
	{
		for (int i = 0; i < tracks.Count; i++)
		{
			tracks[i].Release();
		}
		tracks.Clear();
		events.Clear();
		TickCount = 0;
	}

	public int GetIndexAtOrAfterTick(int tick)
	{
		for (int i = 0; i < events.Count; i++)
		{
			if (events[i].Tick >= tick)
			{
				return i;
			}
		}
		return events.Count;
	}

	private int GetIndexAfterTick(int tick)
	{
		for (int num = events.Count - 1; num >= 0; num--)
		{
			if (events[num].Tick <= tick)
			{
				return num + 1;
			}
		}
		return 0;
	}
}
