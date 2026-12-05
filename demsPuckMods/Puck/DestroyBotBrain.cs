using System;
using UnityEngine;

// Token: 0x02000309 RID: 777
public class DestroyBotBrain : BotBrain
{
	// Token: 0x060019AC RID: 6572 RVA: 0x00040DA4 File Offset: 0x0003EFA4
	public override void Tick(in BotContext context, BotInputDriver driver)
	{
		PlayerBody playerBody = driver.Player.PlayerBody;
		PlayerBody targetPlayerBody = context.TargetPlayerBody;
		if (!playerBody)
		{
			return;
		}
		if (!targetPlayerBody)
		{
			driver.HoldFacing(playerBody.transform.position + playerBody.transform.forward);
			return;
		}
		if (!this.isInitialized)
		{
			this.EnterPhase(DestroyBotBrain.Phase.Retreat);
			this.isInitialized = true;
		}
		Vector3 position = playerBody.transform.position;
		Vector3 position2 = targetPlayerBody.transform.position;
		Vector3 vector = position2 - position;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		DestroyBotBrain.Phase phase = this.phase;
		if (phase == DestroyBotBrain.Phase.Retreat)
		{
			this.TickRetreat(driver, position, position2, magnitude);
			return;
		}
		if (phase != DestroyBotBrain.Phase.Charge)
		{
			return;
		}
		this.TickCharge(driver, playerBody, position2, magnitude);
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x00040E6C File Offset: 0x0003F06C
	private void TickRetreat(BotInputDriver driver, Vector3 botPosition, Vector3 targetPosition, float distance)
	{
		if (!this.hasRetreatDirection)
		{
			Vector3 vector = botPosition - targetPosition;
			vector.y = 0f;
			this.retreatDirection = ((vector.sqrMagnitude > 0.01f) ? vector.normalized : Vector3.forward);
			this.hasRetreatDirection = true;
		}
		driver.MoveToward(botPosition + this.retreatDirection * 8f, true);
		if (distance >= 26f || Time.fixedTime - this.phaseStartTime >= 4f)
		{
			this.EnterPhase(DestroyBotBrain.Phase.Charge);
		}
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x00040F00 File Offset: 0x0003F100
	private void TickCharge(BotInputDriver driver, PlayerBody body, Vector3 targetPosition, float distance)
	{
		driver.MoveToward(targetPosition, true);
		this.closestApproachThisCharge = Mathf.Min(this.closestApproachThisCharge, distance);
		if (!this.hasJumpedThisCharge && distance <= 2f && body.IsGrounded)
		{
			driver.Jump();
			this.hasJumpedThisCharge = true;
		}
		bool flag = this.closestApproachThisCharge <= 1.4f;
		bool flag2 = distance > 3f;
		if ((flag && flag2) || Time.fixedTime - this.phaseStartTime >= 8f)
		{
			this.EnterPhase(DestroyBotBrain.Phase.Retreat);
		}
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x00040F86 File Offset: 0x0003F186
	private void EnterPhase(DestroyBotBrain.Phase newPhase)
	{
		this.phase = newPhase;
		this.phaseStartTime = Time.fixedTime;
		if (newPhase == DestroyBotBrain.Phase.Retreat)
		{
			this.hasRetreatDirection = false;
		}
		if (newPhase == DestroyBotBrain.Phase.Charge)
		{
			this.hasJumpedThisCharge = false;
			this.closestApproachThisCharge = float.MaxValue;
		}
	}

	// Token: 0x040009D9 RID: 2521
	private const float RetreatDistance = 26f;

	// Token: 0x040009DA RID: 2522
	private const float MaxRetreatDurationSeconds = 4f;

	// Token: 0x040009DB RID: 2523
	private const float RetreatSteeringLookahead = 8f;

	// Token: 0x040009DC RID: 2524
	private const float JumpRange = 2f;

	// Token: 0x040009DD RID: 2525
	private const float ContactReached = 1.4f;

	// Token: 0x040009DE RID: 2526
	private const float LeavingDistance = 3f;

	// Token: 0x040009DF RID: 2527
	private const float MaxChargeDurationSeconds = 8f;

	// Token: 0x040009E0 RID: 2528
	private DestroyBotBrain.Phase phase;

	// Token: 0x040009E1 RID: 2529
	private bool isInitialized;

	// Token: 0x040009E2 RID: 2530
	private float phaseStartTime;

	// Token: 0x040009E3 RID: 2531
	private Vector3 retreatDirection = Vector3.forward;

	// Token: 0x040009E4 RID: 2532
	private bool hasRetreatDirection;

	// Token: 0x040009E5 RID: 2533
	private bool hasJumpedThisCharge;

	// Token: 0x040009E6 RID: 2534
	private float closestApproachThisCharge = float.MaxValue;

	// Token: 0x0200030A RID: 778
	private enum Phase
	{
		// Token: 0x040009E8 RID: 2536
		Retreat,
		// Token: 0x040009E9 RID: 2537
		Charge
	}
}
