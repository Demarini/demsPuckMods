using System;
using System.Collections.Generic;

// Token: 0x02000262 RID: 610
public class GoalCreditTracker
{
	// Token: 0x06001361 RID: 4961 RVA: 0x0002D9C7 File Offset: 0x0002BBC7
	public void Clear()
	{
		this.touchers.Clear();
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x0002D9D4 File Offset: 0x0002BBD4
	public void Forget(Puck puck)
	{
		this.touchers.Remove(puck);
	}

	// Token: 0x06001363 RID: 4963 RVA: 0x0002D9E4 File Offset: 0x0002BBE4
	public void HandleTouch(Puck puck, PlayerSnapshot toucher)
	{
		List<PlayerSnapshot> orAddTouchers = this.GetOrAddTouchers(puck);
		for (int i = orAddTouchers.Count - 1; i >= 0; i--)
		{
			if (orAddTouchers[i].SteamId == toucher.SteamId)
			{
				orAddTouchers.RemoveAt(i);
			}
		}
		orAddTouchers.Add(toucher);
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x0002DA38 File Offset: 0x0002BC38
	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		List<PlayerSnapshot> list;
		if (!this.touchers.TryGetValue(puck, out list))
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (list[i].Team != controller.Team)
			{
				list.RemoveAt(i);
			}
		}
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x0002DA88 File Offset: 0x0002BC88
	public List<PlayerSnapshot> GetGoalCredits(Puck puck, PlayerTeam scoringTeam)
	{
		List<PlayerSnapshot> list = new List<PlayerSnapshot>();
		List<PlayerSnapshot> list2;
		if (!this.touchers.TryGetValue(puck, out list2))
		{
			return list;
		}
		int num = list2.Count - 1;
		while (num >= 0 && list.Count < 3)
		{
			PlayerSnapshot item = list2[num];
			if (item.Team == scoringTeam && PlayerRegistry.GetPlayerBySteamId(item.SteamId))
			{
				list.Add(item);
			}
			num--;
		}
		return list;
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x0002DAF8 File Offset: 0x0002BCF8
	private List<PlayerSnapshot> GetOrAddTouchers(Puck puck)
	{
		List<PlayerSnapshot> list;
		if (!this.touchers.TryGetValue(puck, out list))
		{
			list = new List<PlayerSnapshot>();
			this.touchers.Add(puck, list);
		}
		return list;
	}

	// Token: 0x040006F5 RID: 1781
	private readonly Dictionary<Puck, List<PlayerSnapshot>> touchers = new Dictionary<Puck, List<PlayerSnapshot>>();
}
