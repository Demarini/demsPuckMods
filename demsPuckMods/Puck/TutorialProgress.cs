using System;
using Unity.Netcode;

public struct TutorialProgress : INetworkSerializable, IEquatable<TutorialProgress>
{
	public TutorialStatus Status;

	public int LessonIndex;

	public int ObjectiveIndex;

	public byte ObjectivePercent;

	public byte ObjectiveStage;

	public bool IsStarted => Status != TutorialStatus.NotStarted;

	public bool IsInLesson
	{
		get
		{
			if (Status != TutorialStatus.InStep && Status != TutorialStatus.AwaitingContinue && Status != TutorialStatus.StepComplete)
			{
				return Status == TutorialStatus.LessonComplete;
			}
			return true;
		}
	}

	public bool IsStepOpen
	{
		get
		{
			if (Status != TutorialStatus.InStep)
			{
				return Status == TutorialStatus.AwaitingContinue;
			}
			return true;
		}
	}

	public static bool IsStepCompleted(TutorialProgress oldProgress, TutorialProgress newProgress)
	{
		if (!oldProgress.IsStepOpen || newProgress.LessonIndex != oldProgress.LessonIndex)
		{
			return false;
		}
		if (newProgress.ObjectiveIndex <= oldProgress.ObjectiveIndex && newProgress.Status != TutorialStatus.StepComplete)
		{
			return newProgress.Status == TutorialStatus.LessonComplete;
		}
		return true;
	}

	public static bool IsGoalReached(TutorialProgress oldProgress, TutorialProgress newProgress)
	{
		bool num = newProgress.Status == TutorialStatus.InStep && newProgress.LessonIndex == oldProgress.LessonIndex && newProgress.ObjectiveIndex == oldProgress.ObjectiveIndex;
		TutorialObjective objective = TutorialLessonCatalog.GetObjective(newProgress);
		if (num && objective != null && objective.GoalCount > 0)
		{
			return newProgress.ObjectiveStage > oldProgress.ObjectiveStage;
		}
		return false;
	}

	public bool IsSameStage(TutorialProgress other)
	{
		if (IsStepOpen == other.IsStepOpen && LessonIndex == other.LessonIndex && ObjectiveIndex == other.ObjectiveIndex)
		{
			return ObjectiveStage == other.ObjectiveStage;
		}
		return false;
	}

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref Status, default(FastBufferWriter.ForEnums));
		serializer.SerializeValue(ref LessonIndex, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref ObjectiveIndex, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref ObjectivePercent);
		serializer.SerializeValue(ref ObjectiveStage);
	}

	public bool Equals(TutorialProgress other)
	{
		if (Status == other.Status && LessonIndex == other.LessonIndex && ObjectiveIndex == other.ObjectiveIndex && ObjectivePercent == other.ObjectivePercent)
		{
			return ObjectiveStage == other.ObjectiveStage;
		}
		return false;
	}
}
