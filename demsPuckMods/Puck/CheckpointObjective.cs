using System.Collections.Generic;
using UnityEngine;

public class CheckpointObjective : TutorialObjective
{
	private const float OrderOpacityShare = 0.5f;

	private const int VisibleAheadCount = 3;

	public IReadOnlyList<Vector2> Offsets { get; }

	public float? FinalStoppedSpeed { get; init; }

	public float? FinalRadius { get; init; }

	public override int GoalCount => Offsets.Count;

	public override bool HasPath => true;

	public CheckpointObjective(string instruction, params Vector2[] offsets)
		: base(instruction)
	{
		Offsets = offsets;
	}

	public MarkerArea GetCheckpoint(PlayerPosition start, int index)
	{
		RinkUtils.GetPose(start, Offsets[index], out var position, out var _);
		bool flag = index == Offsets.Count - 1 && FinalRadius.HasValue;
		return MarkerArea.Cylinder(position, flag ? FinalRadius.Value : 1.5f);
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new CheckpointObjectiveTracker();
	}

	public override void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
		for (int i = progress.ObjectiveStage; i < Offsets.Count; i++)
		{
			zones.Add(GetCheckpoint(start, i)with
			{
				Opacity = GetOrderOpacity(i - progress.ObjectiveStage)
			});
		}
	}

	private static float GetOrderOpacity(int placeInOrder)
	{
		if (placeInOrder >= 3)
		{
			return 0f;
		}
		return Mathf.Pow(0.5f, placeInOrder);
	}
}
