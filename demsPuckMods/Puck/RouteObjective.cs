using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200050F RID: 1295
public class RouteObjective : CheckpointObjective
{
	// Token: 0x06002ED6 RID: 11990 RVA: 0x00079F4F File Offset: 0x0007814F
	public RouteObjective(string instruction, IReadOnlyList<Vector2> cones, params Vector2[] checkpoints) : base(instruction, checkpoints)
	{
		this.cones = cones;
	}

	// Token: 0x06002ED7 RID: 11991 RVA: 0x00079F60 File Offset: 0x00078160
	public override bool TryGetSpawn(PlayerPosition start, out Vector3 position, out Quaternion rotation)
	{
		RinkUtils.GetPose(start, Vector2.zero, out position, out rotation);
		return true;
	}

	// Token: 0x06002ED8 RID: 11992 RVA: 0x00079F70 File Offset: 0x00078170
	public override IReadOnlyList<PropPlacement> GetProps(PlayerPosition start)
	{
		PropPlacement[] array = new PropPlacement[this.cones.Count];
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 position;
			Quaternion rotation;
			RinkUtils.GetPose(start, this.cones[i], out position, out rotation);
			array[i] = new PropPlacement(PropType.Cone, position, rotation);
		}
		return array;
	}

	// Token: 0x040011D6 RID: 4566
	private readonly IReadOnlyList<Vector2> cones;
}
