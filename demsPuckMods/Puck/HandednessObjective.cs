using System.Collections.Generic;

public class HandednessObjective : SettingsObjective
{
	private static readonly string[] Sides = new string[2]
	{
		PlayerUtils.GetNameFromHandedness(PlayerHandedness.Left),
		PlayerUtils.GetNameFromHandedness(PlayerHandedness.Right)
	};

	public override IReadOnlyList<string> Choices => Sides;

	public override int ChosenChoice => (SettingsManager.Handedness != PlayerHandedness.Left) ? 1 : 0;

	public HandednessObjective(string instruction, params UIHighlight[] highlights)
		: base(instruction, highlights)
	{
	}

	public override void HandleAdjust(int direction)
	{
		base.HandleAdjust(direction);
		EventManager.Trigger(new SettingsHandednessChangeRequested((direction < 0) ? PlayerHandedness.Left : PlayerHandedness.Right));
	}
}
