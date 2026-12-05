using System;
using System.Collections.Generic;

// Token: 0x020003CE RID: 974
public class ReplayRecording
{
	// Token: 0x17000562 RID: 1378
	// (get) Token: 0x060021FE RID: 8702 RVA: 0x0005C96F File Offset: 0x0005AB6F
	public List<ReplayDiscreteEvent> Events
	{
		get
		{
			return this.events;
		}
	}

	// Token: 0x17000563 RID: 1379
	// (get) Token: 0x060021FF RID: 8703 RVA: 0x0005C977 File Offset: 0x0005AB77
	public int LastTick
	{
		get
		{
			return this.TickCount - 1;
		}
	}

	// Token: 0x06002200 RID: 8704 RVA: 0x0005C984 File Offset: 0x0005AB84
	public void AddEvent(int tick, ReplayEventType type, object data)
	{
		this.events.Insert(this.GetIndexAfterTick(tick), new ReplayDiscreteEvent
		{
			Tick = tick,
			Type = type,
			Data = data
		});
	}

	// Token: 0x06002201 RID: 8705 RVA: 0x0005C9C4 File Offset: 0x0005ABC4
	public int GetIndexAtOrAfterTick(int tick)
	{
		for (int i = 0; i < this.events.Count; i++)
		{
			if (this.events[i].Tick >= tick)
			{
				return i;
			}
		}
		return this.events.Count;
	}

	// Token: 0x06002202 RID: 8706 RVA: 0x0005CA08 File Offset: 0x0005AC08
	private int GetIndexAfterTick(int tick)
	{
		for (int i = this.events.Count - 1; i >= 0; i--)
		{
			if (this.events[i].Tick <= tick)
			{
				return i + 1;
			}
		}
		return 0;
	}

	// Token: 0x04000D81 RID: 3457
	public int TickCount;

	// Token: 0x04000D82 RID: 3458
	private List<ReplayDiscreteEvent> events = new List<ReplayDiscreteEvent>();
}
