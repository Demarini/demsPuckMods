using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000509 RID: 1289
public class PuckCarryObjective : TutorialObjective
{
	// Token: 0x06002EC4 RID: 11972 RVA: 0x00079D2A File Offset: 0x00077F2A
	public PuckCarryObjective(string instruction, float zoneNearDistance, float zoneFarDistance, float zoneWidth) : base(instruction)
	{
		this.zoneNearDistance = zoneNearDistance;
		this.zoneFarDistance = zoneFarDistance;
		this.zoneWidth = zoneWidth;
		base.HasProgressBar = false;
	}

	// Token: 0x17000718 RID: 1816
	// (get) Token: 0x06002EC5 RID: 11973 RVA: 0x000154F1 File Offset: 0x000136F1
	public override bool ResetsPuck
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002EC6 RID: 11974 RVA: 0x00079D50 File Offset: 0x00077F50
	public MarkerArea GetZone(PlayerPosition start, bool isOwnZone)
	{
		float depth = this.zoneFarDistance - this.zoneNearDistance;
		float num = (this.zoneNearDistance + this.zoneFarDistance) * 0.5f;
		PlayerTeam team = isOwnZone ? start.Team : (PlayerUtils.GetOpposingTeam(start.Team) ?? start.Team);
		Vector3 position;
		Quaternion rotation;
		RinkUtils.GetPose(start, new Vector2(0f, isOwnZone ? (-num) : num), out position, out rotation);
		MarkerArea result = MarkerArea.Box(position, rotation * Vector3.forward, this.zoneWidth, depth);
		result.Color = new Color?(PlayerUtils.GetTeamColor(team));
		return result;
	}

	// Token: 0x06002EC7 RID: 11975 RVA: 0x00079DFB File Offset: 0x00077FFB
	public override void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
		zones.Add(this.GetZone(start, true));
		zones.Add(this.GetZone(start, false));
	}

	// Token: 0x06002EC8 RID: 11976 RVA: 0x00079E19 File Offset: 0x00078019
	public override bool TryGetSpawn(PlayerPosition start, out Vector3 position, out Quaternion rotation)
	{
		position = start.transform.position;
		rotation = start.transform.rotation;
		return true;
	}

	// Token: 0x06002EC9 RID: 11977 RVA: 0x00079E3E File Offset: 0x0007803E
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new PuckCarryObjectiveTracker();
	}

	// Token: 0x040011D3 RID: 4563
	private readonly float zoneNearDistance;

	// Token: 0x040011D4 RID: 4564
	private readonly float zoneFarDistance;

	// Token: 0x040011D5 RID: 4565
	private readonly float zoneWidth;
}
