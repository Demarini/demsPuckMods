using System.Collections.Generic;
using System.Linq;

public abstract class SettingsObjective : ReadObjective
{
	private readonly IReadOnlyList<UIHighlight> beforeSettingsHighlights;

	private readonly IReadOnlyList<UIHighlight> inSettingsHighlights;

	protected SettingsObjective(string instruction, params UIHighlight[] highlights)
		: base(instruction)
	{
		beforeSettingsHighlights = highlights.Prepend(UIHighlight.PauseMenuSettingsButton).ToArray();
		inSettingsHighlights = highlights.Prepend(UIHighlight.PauseMenuReturnToGameButton).ToArray();
	}

	public override IReadOnlyList<UIHighlight> GetHighlights(TutorialProgress progress)
	{
		if (progress.ObjectiveStage != 1)
		{
			return beforeSettingsHighlights;
		}
		return inSettingsHighlights;
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new SettingsObjectiveTracker();
	}
}
