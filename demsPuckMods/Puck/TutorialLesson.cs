using System.Collections.Generic;

public abstract class TutorialLesson
{
	public string Title { get; }

	public IReadOnlyList<TutorialObjective> Objectives { get; }

	public virtual PlayerRole Role => PlayerRole.Attacker;

	public virtual TutorialGameUI IntroducedGameUI => TutorialGameUI.None;

	public virtual bool HasPuck => false;

	protected TutorialLesson(string title, params TutorialObjective[] objectives)
	{
		Title = title;
		Objectives = objectives;
	}
}
