using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200051A RID: 1306
public class StopInCircleObjective : TutorialObjective
{
	// Token: 0x17000722 RID: 1826
	// (get) Token: 0x06002F05 RID: 12037 RVA: 0x0007A6A8 File Offset: 0x000788A8
	public float StoppedSpeed { get; }

	// Token: 0x17000723 RID: 1827
	// (get) Token: 0x06002F06 RID: 12038 RVA: 0x0007A6B0 File Offset: 0x000788B0
	public float Radius { get; }

	// Token: 0x06002F07 RID: 12039 RVA: 0x0007A6B8 File Offset: 0x000788B8
	public StopInCircleObjective(string instruction, float stoppedSpeed, float radius) : base(instruction)
	{
		this.StoppedSpeed = stoppedSpeed;
		this.Radius = radius;
		base.HasProgressBar = false;
	}

	// Token: 0x06002F08 RID: 12040 RVA: 0x0007A6D8 File Offset: 0x000788D8
	public bool TryGetCircle(PlayerPosition start, out MarkerArea circle)
	{
		Vector3 position;
		bool flag = RinkUtils.TryGetCenterIce(out position);
		position.y = start.transform.position.y;
		circle = (flag ? MarkerArea.Cylinder(position, this.Radius) : default(MarkerArea));
		return flag;
	}

	// Token: 0x06002F09 RID: 12041 RVA: 0x0007A728 File Offset: 0x00078928
	public override void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
		MarkerArea item;
		if (this.TryGetCircle(start, out item))
		{
			zones.Add(item);
		}
	}

	// Token: 0x06002F0A RID: 12042 RVA: 0x0007A747 File Offset: 0x00078947
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new StopInCircleObjectiveTracker();
	}
}
