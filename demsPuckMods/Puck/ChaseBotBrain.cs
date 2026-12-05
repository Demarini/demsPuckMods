using System;

// Token: 0x02000308 RID: 776
public class ChaseBotBrain : BotBrain
{
	// Token: 0x060019AA RID: 6570 RVA: 0x00040D18 File Offset: 0x0003EF18
	public override void Tick(in BotContext context, BotInputDriver driver)
	{
		Puck targetPuck = context.TargetPuck;
		PlayerBody playerBody = driver.Player.PlayerBody;
		if (targetPuck && playerBody)
		{
			float magnitude = (targetPuck.transform.position - playerBody.transform.position).magnitude;
			driver.MoveToward(targetPuck.transform.position, magnitude > 10f);
		}
		else
		{
			driver.SkateForwardWeaving();
		}
		driver.WaveStick();
		driver.LookAround();
	}
}
