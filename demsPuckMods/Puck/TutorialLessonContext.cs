using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000532 RID: 1330
public class TutorialLessonContext
{
	// Token: 0x1700073B RID: 1851
	// (get) Token: 0x06002FA6 RID: 12198 RVA: 0x0007BC21 File Offset: 0x00079E21
	public IReadOnlyList<Prop> Props
	{
		get
		{
			return this.props;
		}
	}

	// Token: 0x06002FA7 RID: 12199 RVA: 0x0007BC29 File Offset: 0x00079E29
	public void Clear()
	{
		this.DespawnPucks();
		this.DespawnProps();
	}

	// Token: 0x06002FA8 RID: 12200 RVA: 0x0007BC38 File Offset: 0x00079E38
	public void SpawnPuckAtCenter()
	{
		Vector3 position;
		if (RinkUtils.TryGetCenterIce(out position))
		{
			EventManager.Trigger<PuckSpawnRequested>(new PuckSpawnRequested(position, Quaternion.identity, false, new Action<Puck>(this.pucks.Server_Add)));
		}
	}

	// Token: 0x06002FA9 RID: 12201 RVA: 0x0007BC70 File Offset: 0x00079E70
	public void DespawnPucks()
	{
		this.pucks.Server_DespawnAll();
	}

	// Token: 0x06002FAA RID: 12202 RVA: 0x0007BC7D File Offset: 0x00079E7D
	public void SpawnProp(PropPlacement placement)
	{
		EventManager.Trigger<PropSpawnRequested>(new PropSpawnRequested(placement.Type, placement.Position, placement.Rotation, new Action<Prop>(this.props.Add), null));
	}

	// Token: 0x06002FAB RID: 12203 RVA: 0x0007BCB4 File Offset: 0x00079EB4
	public void DespawnProps()
	{
		for (int i = this.props.Count - 1; i >= 0; i--)
		{
			Prop prop = this.props[i];
			this.props.RemoveAt(i);
			EventManager.Trigger<PropDespawnRequested>(new PropDespawnRequested(prop));
		}
	}

	// Token: 0x04001224 RID: 4644
	private readonly SpawnedPucks pucks = new SpawnedPucks();

	// Token: 0x04001225 RID: 4645
	private readonly List<Prop> props = new List<Prop>();
}
