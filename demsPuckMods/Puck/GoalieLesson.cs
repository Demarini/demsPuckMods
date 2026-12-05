using System;

// Token: 0x020004FA RID: 1274
public class GoalieLesson : TutorialLesson
{
	// Token: 0x06002E90 RID: 11920 RVA: 0x00079270 File Offset: 0x00077470
	public GoalieLesson() : base("GOALIE", new TutorialObjective[]
	{
		new HoldObjective("As a goalie, {hold,toggle:Slide} to drop into the butterfly", new Func<Player, bool>(GoalieLesson.IsInButterfly), 1f)
		{
			Tips = new string[]
			{
				"{Hold,Toggle:Look} to look down at your pads"
			}
		},
		new HoldObjective("Stay in the butterfly and {hold,toggle:Extend Left} to stretch out your left pad", new Func<Player, bool>(GoalieLesson.IsExtendingLeft), 1f)
		{
			Tips = new string[]
			{
				"{Hold,Toggle:Look} to look down at your pads"
			}
		},
		new HoldObjective("Now {hold,toggle:Extend Right} to stretch out your right pad", new Func<Player, bool>(GoalieLesson.IsExtendingRight), 1f)
		{
			Tips = new string[]
			{
				"{Hold,Toggle:Look} to look down at your pads"
			}
		},
		new HoldObjective("Stay in the butterfly and {press,press,double-tap,hold:Dash Left} to push across the crease", new Func<Player, bool>(GoalieLesson.IsDashingLeft), 0.1f)
		{
			HasProgressBar = false
		},
		new HoldObjective("Now {press,press,double-tap,hold:Dash Right} to push back", new Func<Player, bool>(GoalieLesson.IsDashingRight), 0.1f)
		{
			HasProgressBar = false
		},
		new SaveObjective(string.Format("Stop {0} shots before they reach the net", 3), 3)
	})
	{
	}

	// Token: 0x1700070B RID: 1803
	// (get) Token: 0x06002E91 RID: 11921 RVA: 0x00027710 File Offset: 0x00025910
	public override PlayerRole Role
	{
		get
		{
			return PlayerRole.Goalie;
		}
	}

	// Token: 0x06002E92 RID: 11922 RVA: 0x0007938D File Offset: 0x0007758D
	private static bool IsInButterfly(Player player)
	{
		return player.PlayerBody.IsSliding;
	}

	// Token: 0x06002E93 RID: 11923 RVA: 0x0007939A File Offset: 0x0007759A
	private static bool IsExtendingLeft(Player player)
	{
		return player.PlayerBody.IsSliding && player.PlayerBody.IsExtendedLeft;
	}

	// Token: 0x06002E94 RID: 11924 RVA: 0x000793B6 File Offset: 0x000775B6
	private static bool IsExtendingRight(Player player)
	{
		return player.PlayerBody.IsSliding && player.PlayerBody.IsExtendedRight;
	}

	// Token: 0x06002E95 RID: 11925 RVA: 0x000793D2 File Offset: 0x000775D2
	private static bool IsDashingLeft(Player player)
	{
		return player.PlayerBody.HasDashed && player.PlayerBody.Movement.SidewaysSpeed < 0f;
	}

	// Token: 0x06002E96 RID: 11926 RVA: 0x000793FA File Offset: 0x000775FA
	private static bool IsDashingRight(Player player)
	{
		return player.PlayerBody.HasDashed && player.PlayerBody.Movement.SidewaysSpeed > 0f;
	}

	// Token: 0x040011B2 RID: 4530
	private const int RequiredSaves = 3;

	// Token: 0x040011B3 RID: 4531
	private const float HoldSeconds = 1f;

	// Token: 0x040011B4 RID: 4532
	private const float DashHoldSeconds = 0.1f;

	// Token: 0x040011B5 RID: 4533
	private const string LookAtPadsTip = "{Hold,Toggle:Look} to look down at your pads";
}
