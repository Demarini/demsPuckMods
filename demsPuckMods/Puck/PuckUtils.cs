using UnityEngine;

public static class PuckUtils
{
	private const float BladeClearance = 0.15f;

	public static float GetRestHeight(Vector3 above)
	{
		return RinkUtils.GetIceHeight(above) + 0.05f;
	}

	public static void MatchPlayerMotion(Puck puck, Player player)
	{
		Rigidbody rigidbody = player.PlayerBody.Rigidbody;
		puck.Rigidbody.linearVelocity = rigidbody.GetPointVelocity(puck.Rigidbody.position);
		puck.Rigidbody.angularVelocity = rigidbody.angularVelocity;
	}

	public static void MatchPlayerSpawnMotion(Puck puck, Player player, PuckSpawnLocation location)
	{
		if (location == PuckSpawnLocation.InAir)
		{
			puck.Rigidbody.linearVelocity = player.PlayerBody.Rigidbody.linearVelocity;
		}
		else
		{
			MatchPlayerMotion(puck, player);
		}
	}

	public static Vector3 GetSpawnPositionAtStick(Player player, PuckSpawnLocation location)
	{
		if (location == PuckSpawnLocation.InAir)
		{
			return player.Stick.BladeHandlePosition + Vector3.up * 0.5f;
		}
		return GetPositionAtStick(player);
	}

	public static PuckSpawnLocation GetSpawnLocationFromName(string name)
	{
		if (name == "IN AIR")
		{
			return PuckSpawnLocation.InAir;
		}
		return PuckSpawnLocation.OnIce;
	}

	public static string GetNameFromSpawnLocation(PuckSpawnLocation location)
	{
		if (location == PuckSpawnLocation.InAir)
		{
			return "IN AIR";
		}
		return "ON ICE";
	}

	public static Vector3 GetPositionAtStick(Player player)
	{
		Bounds bounds = player.Stick.StickMesh.BladeCollider.bounds;
		Vector3 normalized = VectorMath.Flatten(player.PlayerBody.transform.forward).normalized;
		float magnitude = VectorMath.Flatten(bounds.extents).magnitude;
		Vector3 vector = bounds.center + normalized * (magnitude + 0.15f);
		vector.y = GetRestHeight(vector);
		return vector;
	}
}
