using UnityEngine;

public static class PropUtils
{
	private const float SpawnSkinMeters = 0.02f;

	private static readonly int SpawnWallLayers = LayerMask.GetMask("Boards", "Goal Post", "Goal Frame", "Goal Net");

	private static readonly int SpawnObstacleLayers = SpawnWallLayers | LayerMask.GetMask("Prop");

	public static void GetPoseAhead(Player player, float distance, out Vector3 position, out Quaternion rotation)
	{
		Transform transform = player.PlayerBody.transform;
		Vector3 normalized = VectorMath.Flatten(transform.forward).normalized;
		position = transform.position + normalized * distance;
		position.y = RinkUtils.GetIceHeight(position);
		rotation = Quaternion.LookRotation(normalized, Vector3.up);
	}

	public static Vector3 GetClearSpawnPosition(Vector3 origin, Quaternion rotation, float distance, Prop prefab)
	{
		Bounds localBounds = prefab.LocalBounds;
		Vector3 vector = rotation * Vector3.forward;
		for (float num = distance; num >= 0f - localBounds.size.z; num -= 0.1f)
		{
			Vector3 vector2 = origin + vector * num;
			if (IsClearToSpawn(origin, vector2, rotation, localBounds))
			{
				return vector2;
			}
		}
		return origin;
	}

	private static bool IsClearToSpawn(Vector3 origin, Vector3 position, Quaternion rotation, Bounds bounds)
	{
		Vector3 vector = Vector3.up * (bounds.center.y + 0.05f);
		Vector3 center = position + rotation * bounds.center + Vector3.up * 0.05f;
		Vector3 halfExtents = bounds.extents - Vector3.one * 0.02f;
		if (!Physics.Linecast(origin + vector, position + vector, SpawnWallLayers, QueryTriggerInteraction.Ignore))
		{
			return !Physics.CheckBox(center, halfExtents, rotation, SpawnObstacleLayers, QueryTriggerInteraction.Ignore);
		}
		return false;
	}

	public static void GetPoseInView(Player player, float distance, Vector3 heldPoint, out Vector3 position, out Quaternion rotation)
	{
		Transform transform = player.PlayerCamera.transform;
		rotation = Quaternion.LookRotation(VectorMath.Flatten(transform.forward).normalized, Vector3.up);
		position = transform.position + transform.forward * distance - rotation * heldPoint;
	}

	public static void StopOnIce(Rigidbody body)
	{
		body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
		body.angularVelocity = Vector3.zero;
	}
}
