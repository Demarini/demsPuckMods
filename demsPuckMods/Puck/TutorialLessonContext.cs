using System.Collections.Generic;
using UnityEngine;

public class TutorialLessonContext
{
	private readonly SpawnedPucks pucks = new SpawnedPucks();

	private readonly List<Prop> props = new List<Prop>();

	public IReadOnlyList<Prop> Props => props;

	public void Clear()
	{
		DespawnPucks();
		DespawnProps();
	}

	public void SpawnPuckAtCenter()
	{
		if (RinkUtils.TryGetCenterIce(out var position))
		{
			EventManager.Trigger(new PuckSpawnRequested(position, Quaternion.identity, IsReplay: false, pucks.Server_Add));
		}
	}

	public void DespawnPucks()
	{
		pucks.Server_DespawnAll();
	}

	public void SpawnProp(PropPlacement placement)
	{
		EventManager.Trigger(new PropSpawnRequested(placement.Type, placement.Position, placement.Rotation, props.Add));
	}

	public void DespawnProps()
	{
		for (int num = props.Count - 1; num >= 0; num--)
		{
			Prop prop = props[num];
			props.RemoveAt(num);
			EventManager.Trigger(new PropDespawnRequested(prop));
		}
	}
}
