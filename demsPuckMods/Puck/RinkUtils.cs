using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class RinkUtils
{
	private const float IceSearchHeight = 1f;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("RinkUtils");

	private static readonly int IceLayers = LayerMask.GetMask("Ice");

	public static float GetIceHeight(Vector3 at)
	{
		if (Physics.Raycast(at + Vector3.up * 1f, Vector3.down, out var hitInfo, float.PositiveInfinity, IceLayers, QueryTriggerInteraction.Ignore))
		{
			return hitInfo.point.y;
		}
		PuckPosition puckPosition = PuckRegistry.GetPuckPosition(GamePhase.Warmup);
		if (!(puckPosition != null))
		{
			return at.y;
		}
		return puckPosition.transform.position.y;
	}

	public static bool TryGetCenterIce(out Vector3 position)
	{
		PuckPosition puckPosition = PuckRegistry.GetPuckPosition(GamePhase.Play);
		position = ((puckPosition != null) ? puckPosition.transform.position : default(Vector3));
		return puckPosition != null;
	}

	public static void GetPose(PlayerPosition start, Vector2 offset, out Vector3 position, out Quaternion rotation)
	{
		Vector3 vector = start.transform.position;
		Vector3 normalized = VectorMath.Flatten(start.transform.forward).normalized;
		Vector3 vector2 = Vector3.Cross(Vector3.up, normalized);
		if (TryGetCenterIce(out var position2))
		{
			vector = new Vector3(position2.x, vector.y, position2.z);
		}
		else
		{
			Logger.Warning("No center ice to place a pose from, using " + start.name);
		}
		position = vector + vector2 * offset.x + normalized * offset.y;
		rotation = Quaternion.LookRotation(normalized, Vector3.up);
	}
}
