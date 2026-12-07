using System.Collections.Generic;
using UnityEngine;

public class PuckCarryObjective : TutorialObjective
{
	private readonly float zoneNearDistance;

	private readonly float zoneFarDistance;

	private readonly float zoneWidth;

	public override bool ResetsPuck => true;

	public PuckCarryObjective(string instruction, float zoneNearDistance, float zoneFarDistance, float zoneWidth)
		: base(instruction)
	{
		this.zoneNearDistance = zoneNearDistance;
		this.zoneFarDistance = zoneFarDistance;
		this.zoneWidth = zoneWidth;
		base.HasProgressBar = false;
	}

	public MarkerArea GetZone(PlayerPosition start, bool isOwnZone)
	{
		float depth = zoneFarDistance - zoneNearDistance;
		float num = (zoneNearDistance + zoneFarDistance) * 0.5f;
		PlayerTeam team = (isOwnZone ? start.Team : (PlayerUtils.GetOpposingTeam(start.Team) ?? start.Team));
		RinkUtils.GetPose(start, new Vector2(0f, isOwnZone ? (0f - num) : num), out var position, out var rotation);
		return MarkerArea.Box(position, rotation * Vector3.forward, zoneWidth, depth)with
		{
			Color = PlayerUtils.GetTeamColor(team)
		};
	}

	public override void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
		zones.Add(GetZone(start, isOwnZone: true));
		zones.Add(GetZone(start, isOwnZone: false));
	}

	public override bool TryGetSpawn(PlayerPosition start, out Vector3 position, out Quaternion rotation)
	{
		position = start.transform.position;
		rotation = start.transform.rotation;
		return true;
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new PuckCarryObjectiveTracker();
	}
}
