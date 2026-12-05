using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200004D RID: 77
public static class RinkUtils
{
	// Token: 0x06000218 RID: 536 RVA: 0x00006AB0 File Offset: 0x00004CB0
	public static float GetIceHeight(Vector3 at)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(at + Vector3.up * 1f, Vector3.down, out raycastHit, float.PositiveInfinity, RinkUtils.IceLayers, QueryTriggerInteraction.Ignore))
		{
			return raycastHit.point.y;
		}
		PuckPosition puckPosition = PuckRegistry.GetPuckPosition(GamePhase.Warmup);
		if (!(puckPosition != null))
		{
			return at.y;
		}
		return puckPosition.transform.position.y;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00006B20 File Offset: 0x00004D20
	public static bool TryGetCenterIce(out Vector3 position)
	{
		PuckPosition puckPosition = PuckRegistry.GetPuckPosition(GamePhase.Play);
		position = ((puckPosition != null) ? puckPosition.transform.position : default(Vector3));
		return puckPosition != null;
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00006B60 File Offset: 0x00004D60
	public static void GetPose(PlayerPosition start, Vector2 offset, out Vector3 position, out Quaternion rotation)
	{
		Vector3 position2 = start.transform.position;
		Vector3 normalized = VectorMath.Flatten(start.transform.forward).normalized;
		Vector3 a = Vector3.Cross(Vector3.up, normalized);
		Vector3 vector;
		if (RinkUtils.TryGetCenterIce(out vector))
		{
			position2 = new Vector3(vector.x, position2.y, vector.z);
		}
		else
		{
			RinkUtils.Logger.Warning("No center ice to place a pose from, using " + start.name);
		}
		position = position2 + a * offset.x + normalized * offset.y;
		rotation = Quaternion.LookRotation(normalized, Vector3.up);
	}

	// Token: 0x04000123 RID: 291
	private const float IceSearchHeight = 1f;

	// Token: 0x04000124 RID: 292
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("RinkUtils");

	// Token: 0x04000125 RID: 293
	private static readonly int IceLayers = LayerMask.GetMask(new string[]
	{
		"Ice"
	});
}
