using System.Collections.Generic;
using UnityEngine;

public class StopInCircleObjective : TutorialObjective
{
	public float StoppedSpeed { get; }

	public float Radius { get; }

	public StopInCircleObjective(string instruction, float stoppedSpeed, float radius)
		: base(instruction)
	{
		StoppedSpeed = stoppedSpeed;
		Radius = radius;
		base.HasProgressBar = false;
	}

	public bool TryGetCircle(PlayerPosition start, out MarkerArea circle)
	{
		Vector3 position;
		bool flag = RinkUtils.TryGetCenterIce(out position);
		position.y = start.transform.position.y;
		circle = (flag ? MarkerArea.Cylinder(position, Radius) : default(MarkerArea));
		return flag;
	}

	public override void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
		if (TryGetCircle(start, out var circle))
		{
			zones.Add(circle);
		}
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new StopInCircleObjectiveTracker();
	}
}
