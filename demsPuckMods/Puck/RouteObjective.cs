using System.Collections.Generic;
using UnityEngine;

public class RouteObjective : CheckpointObjective
{
	private readonly IReadOnlyList<Vector2> cones;

	public RouteObjective(string instruction, IReadOnlyList<Vector2> cones, params Vector2[] checkpoints)
		: base(instruction, checkpoints)
	{
		this.cones = cones;
	}

	public override bool TryGetSpawn(PlayerPosition start, out Vector3 position, out Quaternion rotation)
	{
		RinkUtils.GetPose(start, Vector2.zero, out position, out rotation);
		return true;
	}

	public override IReadOnlyList<PropPlacement> GetProps(PlayerPosition start)
	{
		PropPlacement[] array = new PropPlacement[cones.Count];
		for (int i = 0; i < array.Length; i++)
		{
			RinkUtils.GetPose(start, cones[i], out var position, out var rotation);
			array[i] = new PropPlacement(PropType.Cone, position, rotation);
		}
		return array;
	}
}
