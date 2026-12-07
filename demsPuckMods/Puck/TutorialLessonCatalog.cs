using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public static class TutorialLessonCatalog
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly IReadOnlyList<TutorialLesson> Lessons = new TutorialLesson[6]
	{
		new WelcomeLesson(),
		new MovementLesson(),
		new StickControlLesson(),
		new MinimapLesson(),
		new PuckHandlingLesson(),
		new GoalieLesson()
	};

	public static TutorialLesson GetLesson(int index)
	{
		if (index < 0 || index >= Lessons.Count)
		{
			return null;
		}
		return Lessons[index];
	}

	public static TutorialObjective GetOpenObjective(TutorialProgress progress)
	{
		if (!progress.IsStepOpen)
		{
			return null;
		}
		return GetObjective(progress);
	}

	public static TutorialObjective GetObjective(TutorialProgress progress)
	{
		TutorialLesson lesson = GetLesson(progress.LessonIndex);
		if (!progress.IsInLesson || lesson == null)
		{
			return null;
		}
		return lesson.Objectives[progress.ObjectiveIndex];
	}
}
