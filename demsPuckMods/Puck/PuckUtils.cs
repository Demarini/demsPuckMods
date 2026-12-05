using System;
using UnityEngine;

// Token: 0x020003BE RID: 958
public static class PuckUtils
{
	// Token: 0x060021C1 RID: 8641 RVA: 0x0005B910 File Offset: 0x00059B10
	public static float GetRestHeight(Vector3 above)
	{
		return RinkUtils.GetIceHeight(above) + 0.05f;
	}

	// Token: 0x060021C2 RID: 8642 RVA: 0x0005B920 File Offset: 0x00059B20
	public static void MatchPlayerMotion(Puck puck, Player player)
	{
		Rigidbody rigidbody = player.PlayerBody.Rigidbody;
		puck.Rigidbody.linearVelocity = rigidbody.GetPointVelocity(puck.Rigidbody.position);
		puck.Rigidbody.angularVelocity = rigidbody.angularVelocity;
	}

	// Token: 0x060021C3 RID: 8643 RVA: 0x0005B966 File Offset: 0x00059B66
	public static void MatchPlayerSpawnMotion(Puck puck, Player player, PuckSpawnLocation location)
	{
		if (location == PuckSpawnLocation.InAir)
		{
			puck.Rigidbody.linearVelocity = player.PlayerBody.Rigidbody.linearVelocity;
			return;
		}
		PuckUtils.MatchPlayerMotion(puck, player);
	}

	// Token: 0x060021C4 RID: 8644 RVA: 0x0005B98F File Offset: 0x00059B8F
	public static Vector3 GetSpawnPositionAtStick(Player player, PuckSpawnLocation location)
	{
		if (location == PuckSpawnLocation.InAir)
		{
			return player.Stick.BladeHandlePosition + Vector3.up * 0.5f;
		}
		return PuckUtils.GetPositionAtStick(player);
	}

	// Token: 0x060021C5 RID: 8645 RVA: 0x0005B9BC File Offset: 0x00059BBC
	public static PuckSpawnLocation GetSpawnLocationFromName(string name)
	{
		PuckSpawnLocation result;
		if (name == "IN AIR")
		{
			result = PuckSpawnLocation.InAir;
		}
		else
		{
			result = PuckSpawnLocation.OnIce;
		}
		return result;
	}

	// Token: 0x060021C6 RID: 8646 RVA: 0x0005B9E0 File Offset: 0x00059BE0
	public static string GetNameFromSpawnLocation(PuckSpawnLocation location)
	{
		string result;
		if (location == PuckSpawnLocation.InAir)
		{
			result = "IN AIR";
		}
		else
		{
			result = "ON ICE";
		}
		return result;
	}

	// Token: 0x060021C7 RID: 8647 RVA: 0x0005BA00 File Offset: 0x00059C00
	public static Vector3 GetPositionAtStick(Player player)
	{
		Bounds bounds = player.Stick.StickMesh.BladeCollider.bounds;
		Vector3 normalized = VectorMath.Flatten(player.PlayerBody.transform.forward).normalized;
		float magnitude = VectorMath.Flatten(bounds.extents).magnitude;
		Vector3 vector = bounds.center + normalized * (magnitude + 0.15f);
		vector.y = PuckUtils.GetRestHeight(vector);
		return vector;
	}

	// Token: 0x04000D41 RID: 3393
	private const float BladeClearance = 0.15f;
}
