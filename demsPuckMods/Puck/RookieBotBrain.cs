using System;
using UnityEngine;

// Token: 0x0200030B RID: 779
public class RookieBotBrain : BotBrain
{
	// Token: 0x060019B1 RID: 6577 RVA: 0x00040FD8 File Offset: 0x0003F1D8
	public override void Tick(in BotContext context, BotInputDriver driver)
	{
		Player player = driver.Player;
		PlayerBody playerBody = player.PlayerBody;
		if (!playerBody)
		{
			return;
		}
		Puck targetPuck = context.TargetPuck;
		Vector3 position = playerBody.transform.position;
		Vector3 vector = context.HasHomePosition ? context.HomePosition : position;
		Vector3 vector2 = targetPuck ? targetPuck.transform.position : vector;
		Vector3 vector3;
		if (player.Role == PlayerRole.Goalie)
		{
			vector3 = RookieBotBrain.CreasePositionShadowingPuck(vector, vector2);
		}
		else if (context.IsClosestTeammateToPuck || !context.HasHomePosition)
		{
			vector3 = vector2;
		}
		else
		{
			vector3 = RookieBotBrain.SupportPositionTowardPuck(vector, vector2, context.Seed);
		}
		Vector3 vector4 = vector3 - position;
		vector4.y = 0f;
		Vector3 toPuck = vector2 - position;
		toPuck.y = 0f;
		float magnitude = vector4.magnitude;
		if (magnitude < 1.5f)
		{
			driver.HoldFacing(vector2);
		}
		else
		{
			driver.MoveToward(vector3, magnitude > 8f);
		}
		driver.AimStickAt(targetPuck, toPuck, toPuck.magnitude);
	}

	// Token: 0x060019B2 RID: 6578 RVA: 0x000410E4 File Offset: 0x0003F2E4
	private static Vector3 CreasePositionShadowingPuck(Vector3 homePosition, Vector3 puckPosition)
	{
		Vector3 result = homePosition;
		result.x += Mathf.Clamp(puckPosition.x - homePosition.x, -1.5f, 1.5f);
		return result;
	}

	// Token: 0x060019B3 RID: 6579 RVA: 0x0004111C File Offset: 0x0003F31C
	private static Vector3 SupportPositionTowardPuck(Vector3 homePosition, Vector3 puckPosition, float seed)
	{
		Vector3 b = new Vector3(Mathf.Sin(seed * 7f), 0f, Mathf.Cos(seed * 7f)) * 2f;
		return Vector3.Lerp(homePosition, puckPosition, 0.35f) + b;
	}
}
