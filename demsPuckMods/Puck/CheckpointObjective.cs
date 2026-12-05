using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000502 RID: 1282
public class CheckpointObjective : TutorialObjective
{
	// Token: 0x1700070F RID: 1807
	// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x000799A1 File Offset: 0x00077BA1
	public IReadOnlyList<Vector2> Offsets { get; }

	// Token: 0x17000710 RID: 1808
	// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x000799A9 File Offset: 0x00077BA9
	// (set) Token: 0x06002EA8 RID: 11944 RVA: 0x000799B1 File Offset: 0x00077BB1
	public float? FinalStoppedSpeed { get; set; }

	// Token: 0x17000711 RID: 1809
	// (get) Token: 0x06002EA9 RID: 11945 RVA: 0x000799BA File Offset: 0x00077BBA
	// (set) Token: 0x06002EAA RID: 11946 RVA: 0x000799C2 File Offset: 0x00077BC2
	public float? FinalRadius { get; set; }

	// Token: 0x06002EAB RID: 11947 RVA: 0x000799CB File Offset: 0x00077BCB
	public CheckpointObjective(string instruction, params Vector2[] offsets) : base(instruction)
	{
		this.Offsets = offsets;
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x000799DC File Offset: 0x00077BDC
	public MarkerArea GetCheckpoint(PlayerPosition start, int index)
	{
		Vector3 position;
		Quaternion quaternion;
		RinkUtils.GetPose(start, this.Offsets[index], out position, out quaternion);
		bool flag = index == this.Offsets.Count - 1 && this.FinalRadius != null;
		return MarkerArea.Cylinder(position, flag ? this.FinalRadius.Value : 1.5f);
	}

	// Token: 0x17000712 RID: 1810
	// (get) Token: 0x06002EAD RID: 11949 RVA: 0x00079A3F File Offset: 0x00077C3F
	public override int GoalCount
	{
		get
		{
			return this.Offsets.Count;
		}
	}

	// Token: 0x17000713 RID: 1811
	// (get) Token: 0x06002EAE RID: 11950 RVA: 0x000154F1 File Offset: 0x000136F1
	public override bool HasPath
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x00079A4C File Offset: 0x00077C4C
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new CheckpointObjectiveTracker();
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x00079A54 File Offset: 0x00077C54
	public override void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
		for (int i = (int)progress.ObjectiveStage; i < this.Offsets.Count; i++)
		{
			MarkerArea checkpoint = this.GetCheckpoint(start, i);
			checkpoint.Opacity = CheckpointObjective.GetOrderOpacity(i - (int)progress.ObjectiveStage);
			zones.Add(checkpoint);
		}
	}

	// Token: 0x06002EB1 RID: 11953 RVA: 0x00079AA0 File Offset: 0x00077CA0
	private static float GetOrderOpacity(int placeInOrder)
	{
		if (placeInOrder >= 3)
		{
			return 0f;
		}
		return Mathf.Pow(0.5f, (float)placeInOrder);
	}

	// Token: 0x040011C9 RID: 4553
	private const float OrderOpacityShare = 0.5f;

	// Token: 0x040011CA RID: 4554
	private const int VisibleAheadCount = 3;
}
