using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000531 RID: 1329
public static class TutorialLessonCatalog
{
	// Token: 0x06002FA2 RID: 12194 RVA: 0x0007BB76 File Offset: 0x00079D76
	public static TutorialLesson GetLesson(int index)
	{
		if (index < 0 || index >= TutorialLessonCatalog.Lessons.Count)
		{
			return null;
		}
		return TutorialLessonCatalog.Lessons[index];
	}

	// Token: 0x06002FA3 RID: 12195 RVA: 0x0007BB96 File Offset: 0x00079D96
	public static TutorialObjective GetOpenObjective(TutorialProgress progress)
	{
		if (!progress.IsStepOpen)
		{
			return null;
		}
		return TutorialLessonCatalog.GetObjective(progress);
	}

	// Token: 0x06002FA4 RID: 12196 RVA: 0x0007BBAC File Offset: 0x00079DAC
	public static TutorialObjective GetObjective(TutorialProgress progress)
	{
		TutorialLesson lesson = TutorialLessonCatalog.GetLesson(progress.LessonIndex);
		if (!progress.IsInLesson || lesson == null)
		{
			return null;
		}
		return lesson.Objectives[progress.ObjectiveIndex];
	}

	// Token: 0x04001223 RID: 4643
	[NoAutoStaticsCleanup]
	public static readonly IReadOnlyList<TutorialLesson> Lessons = new TutorialLesson[]
	{
		new WelcomeLesson(),
		new MovementLesson(),
		new StickControlLesson(),
		new MinimapLesson(),
		new PuckHandlingLesson(),
		new GoalieLesson()
	};
}
