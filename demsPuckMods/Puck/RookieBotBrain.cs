using UnityEngine;

public class RookieBotBrain : BotBrain
{
	public override void Tick(in BotContext context, BotInputDriver driver)
	{
		Player player = driver.Player;
		PlayerBody playerBody = player.PlayerBody;
		if ((bool)playerBody)
		{
			Puck targetPuck = context.TargetPuck;
			Vector3 position = playerBody.transform.position;
			Vector3 vector = (context.HasHomePosition ? context.HomePosition : position);
			Vector3 vector2 = (targetPuck ? targetPuck.transform.position : vector);
			Vector3 vector3 = ((player.Role == PlayerRole.Goalie) ? CreasePositionShadowingPuck(vector, vector2) : ((!context.IsClosestTeammateToPuck && context.HasHomePosition) ? SupportPositionTowardPuck(vector, vector2, context.Seed) : vector2));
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
	}

	private static Vector3 CreasePositionShadowingPuck(Vector3 homePosition, Vector3 puckPosition)
	{
		Vector3 result = homePosition;
		result.x += Mathf.Clamp(puckPosition.x - homePosition.x, -1.5f, 1.5f);
		return result;
	}

	private static Vector3 SupportPositionTowardPuck(Vector3 homePosition, Vector3 puckPosition, float seed)
	{
		Vector3 vector = new Vector3(Mathf.Sin(seed * 7f), 0f, Mathf.Cos(seed * 7f)) * 2f;
		return Vector3.Lerp(homePosition, puckPosition, 0.35f) + vector;
	}
}
