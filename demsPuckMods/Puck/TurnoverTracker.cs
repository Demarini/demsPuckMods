using System.Collections.Generic;

public class TurnoverTracker
{
	private readonly record struct Challenge(string ChallengerSteamId, PlayerSnapshot Controller);

	private readonly MatchStatistics statistics;

	private readonly Dictionary<Puck, List<Challenge>> challenges = new Dictionary<Puck, List<Challenge>>();

	public TurnoverTracker(MatchStatistics statistics)
	{
		this.statistics = statistics;
	}

	public void Clear()
	{
		challenges.Clear();
	}

	public void Forget(Puck puck)
	{
		challenges.Remove(puck);
	}

	public void HandleStickTouch(Puck puck, PlayerSnapshot toucher)
	{
		Player controller = puck.Controller;
		if ((bool)controller && controller.Team != toucher.Team)
		{
			GetOrAddChallenges(puck).Add(new Challenge(toucher.SteamId, PlayerSnapshot.From(controller)));
		}
	}

	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		if (!challenges.Remove(puck, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].ChallengerSteamId == controller.SteamId)
			{
				statistics.RecordTakeaway(controller, value[i].Controller);
				break;
			}
		}
	}

	private List<Challenge> GetOrAddChallenges(Puck puck)
	{
		if (!challenges.TryGetValue(puck, out var value))
		{
			value = new List<Challenge>();
			challenges.Add(puck, value);
		}
		return value;
	}
}
