using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000515 RID: 1301
public abstract class SettingsObjective : ReadObjective
{
	// Token: 0x06002EF5 RID: 12021 RVA: 0x0007A4CD File Offset: 0x000786CD
	protected SettingsObjective(string instruction, params UIHighlight[] highlights) : base(instruction)
	{
		this.beforeSettingsHighlights = highlights.Prepend(UIHighlight.PauseMenuSettingsButton).ToArray<UIHighlight>();
		this.inSettingsHighlights = highlights.Prepend(UIHighlight.PauseMenuReturnToGameButton).ToArray<UIHighlight>();
	}

	// Token: 0x06002EF6 RID: 12022 RVA: 0x0007A4FA File Offset: 0x000786FA
	public override IReadOnlyList<UIHighlight> GetHighlights(TutorialProgress progress)
	{
		if (progress.ObjectiveStage != 1)
		{
			return this.beforeSettingsHighlights;
		}
		return this.inSettingsHighlights;
	}

	// Token: 0x06002EF7 RID: 12023 RVA: 0x0007A512 File Offset: 0x00078712
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new SettingsObjectiveTracker();
	}

	// Token: 0x040011E3 RID: 4579
	private readonly IReadOnlyList<UIHighlight> beforeSettingsHighlights;

	// Token: 0x040011E4 RID: 4580
	private readonly IReadOnlyList<UIHighlight> inSettingsHighlights;
}
