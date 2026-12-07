using System.Collections.Generic;
using System.Linq;

public class MatchDetails : MatchRecord
{
	public MatchParticipant[] players { get; set; }

	public MatchSkaterStatistics[] skaterStatistics { get; set; }

	public MatchGoalieStatistics[] goalieStatistics { get; set; }

	public MatchSkaterStatistics GetSkaterStatistics(MatchParticipant participant)
	{
		return skaterStatistics.FirstOrDefault((MatchSkaterStatistics statistics) => IsOf(participant, statistics.steamId, statistics.team));
	}

	public MatchGoalieStatistics GetGoalieStatistics(MatchParticipant participant)
	{
		return goalieStatistics.FirstOrDefault((MatchGoalieStatistics statistics) => IsOf(participant, statistics.steamId, statistics.team));
	}

	public int GetGoals(MatchParticipant participant)
	{
		return GetRoleStatistics(participant).Sum((RoleStatistics statistics) => statistics.goals);
	}

	public int GetAssists(MatchParticipant participant)
	{
		return GetRoleStatistics(participant).Sum((RoleStatistics statistics) => statistics.primaryAssists + statistics.secondaryAssists);
	}

	public int GetShotsOnGoal(MatchParticipant participant)
	{
		return GetRoleStatistics(participant).Sum((RoleStatistics statistics) => statistics.shotsOnGoal);
	}

	public int GetSaves(MatchParticipant participant)
	{
		return GetAllGoalieStatistics(participant).Sum((MatchGoalieStatistics statistics) => statistics.saves);
	}

	public int GetGoalsAgainst(MatchParticipant participant)
	{
		return GetAllGoalieStatistics(participant).Sum((MatchGoalieStatistics statistics) => statistics.goalsAgainst);
	}

	private IEnumerable<MatchGoalieStatistics> GetAllGoalieStatistics(MatchParticipant participant)
	{
		return goalieStatistics.Where((MatchGoalieStatistics statistics) => IsOf(participant, statistics.steamId, statistics.team));
	}

	private IEnumerable<RoleStatistics> GetRoleStatistics(MatchParticipant participant)
	{
		return ((IEnumerable<RoleStatistics>)skaterStatistics.Where((MatchSkaterStatistics statistics) => IsOf(participant, statistics.steamId, statistics.team))).Concat((IEnumerable<RoleStatistics>)GetAllGoalieStatistics(participant));
	}

	private static bool IsOf(MatchParticipant participant, string steamId, string team)
	{
		if (participant.steamId == steamId)
		{
			return participant.team == team;
		}
		return false;
	}
}
