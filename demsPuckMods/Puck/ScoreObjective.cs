using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000513 RID: 1299
public class ScoreObjective : TutorialObjective
{
	// Token: 0x06002EEE RID: 12014 RVA: 0x00079C9E File Offset: 0x00077E9E
	public ScoreObjective(string instruction) : base(instruction)
	{
		base.HasProgressBar = false;
	}

	// Token: 0x1700071F RID: 1823
	// (get) Token: 0x06002EEF RID: 12015 RVA: 0x000154F1 File Offset: 0x000136F1
	public override bool SoundsGoalHorn
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002EF0 RID: 12016 RVA: 0x0007A434 File Offset: 0x00078634
	private static bool TryGetGoalMouth(PlayerTeam team, out MarkerArea mouth)
	{
		Goal goal = GoalRegistry.GetGoal(team);
		mouth = default(MarkerArea);
		if (goal == null)
		{
			return false;
		}
		MarkerArea markerArea = MarkerArea.FromBounds(goal.MouthBounds, 0.2f);
		markerArea.Color = new Color?(PlayerUtils.GetTeamColor(team));
		mouth = markerArea;
		return true;
	}

	// Token: 0x06002EF1 RID: 12017 RVA: 0x0007A488 File Offset: 0x00078688
	public override void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
		MarkerArea item;
		if (ScoreObjective.TryGetGoalMouth(PlayerTeam.Blue, out item))
		{
			zones.Add(item);
		}
		MarkerArea item2;
		if (ScoreObjective.TryGetGoalMouth(PlayerTeam.Red, out item2))
		{
			zones.Add(item2);
		}
	}

	// Token: 0x06002EF2 RID: 12018 RVA: 0x0007A4B7 File Offset: 0x000786B7
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new ScoreObjectiveTracker();
	}

	// Token: 0x040011E2 RID: 4578
	private const float MinimumMarkerDepth = 0.2f;
}
