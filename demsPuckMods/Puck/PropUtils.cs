using System;
using UnityEngine;

// Token: 0x0200039E RID: 926
public static class PropUtils
{
	// Token: 0x0600205F RID: 8287 RVA: 0x00057510 File Offset: 0x00055710
	public static void GetPoseAhead(Player player, float distance, out Vector3 position, out Quaternion rotation)
	{
		Transform transform = player.PlayerBody.transform;
		Vector3 normalized = VectorMath.Flatten(transform.forward).normalized;
		position = transform.position + normalized * distance;
		position.y = RinkUtils.GetIceHeight(position);
		rotation = Quaternion.LookRotation(normalized, Vector3.up);
	}

	// Token: 0x06002060 RID: 8288 RVA: 0x00057578 File Offset: 0x00055778
	public static Vector3 GetClearSpawnPosition(Vector3 origin, Quaternion rotation, float distance, Prop prefab)
	{
		Bounds localBounds = prefab.LocalBounds;
		Vector3 a = rotation * Vector3.forward;
		for (float num = distance; num > 0f; num -= 0.1f)
		{
			Vector3 vector = origin + a * num;
			if (PropUtils.IsClearToSpawn(origin, vector, rotation, localBounds))
			{
				return vector;
			}
		}
		return origin;
	}

	// Token: 0x06002061 RID: 8289 RVA: 0x000575C8 File Offset: 0x000557C8
	private static bool IsClearToSpawn(Vector3 origin, Vector3 position, Quaternion rotation, Bounds bounds)
	{
		Vector3 b = Vector3.up * (bounds.center.y + 0.05f);
		Vector3 center = position + rotation * bounds.center + Vector3.up * 0.05f;
		Vector3 halfExtents = bounds.extents - Vector3.one * 0.02f;
		return !Physics.Linecast(origin + b, position + b, PropUtils.SpawnWallLayers, QueryTriggerInteraction.Ignore) && !Physics.CheckBox(center, halfExtents, rotation, PropUtils.SpawnObstacleLayers, QueryTriggerInteraction.Ignore);
	}

	// Token: 0x06002062 RID: 8290 RVA: 0x00057664 File Offset: 0x00055864
	public static void GetPoseInView(Player player, float distance, Vector3 heldPoint, out Vector3 position, out Quaternion rotation)
	{
		Transform transform = player.PlayerCamera.transform;
		rotation = Quaternion.LookRotation(VectorMath.Flatten(transform.forward).normalized, Vector3.up);
		position = transform.position + transform.forward * distance - rotation * heldPoint;
	}

	// Token: 0x06002063 RID: 8291 RVA: 0x000576D0 File Offset: 0x000558D0
	public static void StopOnIce(Rigidbody body)
	{
		body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
		body.angularVelocity = Vector3.zero;
	}

	// Token: 0x04000C77 RID: 3191
	private const float SpawnSkinMeters = 0.02f;

	// Token: 0x04000C78 RID: 3192
	private static readonly int SpawnWallLayers = LayerMask.GetMask(new string[]
	{
		"Boards",
		"Goal Post",
		"Goal Frame",
		"Goal Net"
	});

	// Token: 0x04000C79 RID: 3193
	private static readonly int SpawnObstacleLayers = PropUtils.SpawnWallLayers | LayerMask.GetMask(new string[]
	{
		"Prop"
	});
}
