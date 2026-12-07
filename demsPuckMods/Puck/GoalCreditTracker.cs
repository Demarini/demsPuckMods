using System.Collections.Generic;

public class GoalCreditTracker
{
	private readonly Dictionary<Puck, List<PlayerSnapshot>> touchers = new Dictionary<Puck, List<PlayerSnapshot>>();

	public void Clear()
	{
		touchers.Clear();
	}

	public void Forget(Puck puck)
	{
		touchers.Remove(puck);
	}

	public void HandleTouch(Puck puck, PlayerSnapshot toucher)
	{
		List<PlayerSnapshot> orAddTouchers = GetOrAddTouchers(puck);
		for (int num = orAddTouchers.Count - 1; num >= 0; num--)
		{
			if (orAddTouchers[num].SteamId == toucher.SteamId)
			{
				orAddTouchers.RemoveAt(num);
			}
		}
		orAddTouchers.Add(toucher);
	}

	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		if (!touchers.TryGetValue(puck, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value[num].Team != controller.Team)
			{
				value.RemoveAt(num);
			}
		}
	}

	public List<PlayerSnapshot> GetGoalCredits(Puck puck, PlayerTeam scoringTeam)
	{
		List<PlayerSnapshot> list = new List<PlayerSnapshot>();
		if (!touchers.TryGetValue(puck, out var value))
		{
			return list;
		}
		int num = value.Count - 1;
		while (num >= 0 && list.Count < 3)
		{
			PlayerSnapshot item = value[num];
			if (item.Team == scoringTeam && (bool)PlayerRegistry.GetPlayerBySteamId(item.SteamId))
			{
				list.Add(item);
			}
			num--;
		}
		return list;
	}

	private List<PlayerSnapshot> GetOrAddTouchers(Puck puck)
	{
		if (!touchers.TryGetValue(puck, out var value))
		{
			value = new List<PlayerSnapshot>();
			touchers.Add(puck, value);
		}
		return value;
	}
}
