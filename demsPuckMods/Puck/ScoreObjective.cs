using System.Collections.Generic;

public class ScoreObjective : TutorialObjective
{
	private const float MinimumMarkerDepth = 0.2f;

	public override bool SoundsGoalHorn => true;

	public ScoreObjective(string instruction)
		: base(instruction)
	{
		base.HasProgressBar = false;
	}

	private static bool TryGetGoalMouth(PlayerTeam team, out MarkerArea mouth)
	{
		Goal goal = GoalRegistry.GetGoal(team);
		mouth = default(MarkerArea);
		if (goal == null)
		{
			return false;
		}
		mouth = MarkerArea.FromBounds(goal.MouthBounds, 0.2f)with
		{
			Color = PlayerUtils.GetTeamColor(team)
		};
		return true;
	}

	public override void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
		if (TryGetGoalMouth(PlayerTeam.Blue, out var mouth))
		{
			zones.Add(mouth);
		}
		if (TryGetGoalMouth(PlayerTeam.Red, out var mouth2))
		{
			zones.Add(mouth2);
		}
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new ScoreObjectiveTracker();
	}
}
