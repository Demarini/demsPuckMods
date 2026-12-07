public class GoalieLesson : TutorialLesson
{
	private const int RequiredSaves = 3;

	private const float HoldSeconds = 1f;

	private const float DashHoldSeconds = 0.1f;

	private const string LookAtPadsTip = "{Hold,Toggle:Look} to look down at your pads";

	public override PlayerRole Role => PlayerRole.Goalie;

	public GoalieLesson()
		: base("GOALIE", new HoldObjective("As a goalie, {hold,toggle:Slide} to drop into the butterfly", IsInButterfly, 1f)
		{
			Tips = new string[1] { "{Hold,Toggle:Look} to look down at your pads" }
		}, new HoldObjective("Stay in the butterfly and {hold,toggle:Extend Left} to stretch out your left pad", IsExtendingLeft, 1f)
		{
			Tips = new string[1] { "{Hold,Toggle:Look} to look down at your pads" }
		}, new HoldObjective("Now {hold,toggle:Extend Right} to stretch out your right pad", IsExtendingRight, 1f)
		{
			Tips = new string[1] { "{Hold,Toggle:Look} to look down at your pads" }
		}, new HoldObjective("Stay in the butterfly and {press,press,double-tap,hold:Dash Left} to push across the crease", IsDashingLeft, 0.1f)
		{
			HasProgressBar = false
		}, new HoldObjective("Now {press,press,double-tap,hold:Dash Right} to push back", IsDashingRight, 0.1f)
		{
			HasProgressBar = false
		}, new SaveObjective($"Stop {3} shots before they reach the net", 3))
	{
	}

	private static bool IsInButterfly(Player player)
	{
		return player.PlayerBody.IsSliding;
	}

	private static bool IsExtendingLeft(Player player)
	{
		if (player.PlayerBody.IsSliding)
		{
			return player.PlayerBody.IsExtendedLeft;
		}
		return false;
	}

	private static bool IsExtendingRight(Player player)
	{
		if (player.PlayerBody.IsSliding)
		{
			return player.PlayerBody.IsExtendedRight;
		}
		return false;
	}

	private static bool IsDashingLeft(Player player)
	{
		if (player.PlayerBody.HasDashed)
		{
			return player.PlayerBody.Movement.SidewaysSpeed < 0f;
		}
		return false;
	}

	private static bool IsDashingRight(Player player)
	{
		if (player.PlayerBody.HasDashed)
		{
			return player.PlayerBody.Movement.SidewaysSpeed > 0f;
		}
		return false;
	}
}
