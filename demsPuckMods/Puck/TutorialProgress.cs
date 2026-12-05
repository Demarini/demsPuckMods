using System;
using Unity.Netcode;

// Token: 0x02000537 RID: 1335
public struct TutorialProgress : INetworkSerializable, IEquatable<TutorialProgress>
{
	// Token: 0x17000755 RID: 1877
	// (get) Token: 0x06002FF6 RID: 12278 RVA: 0x0007C2D1 File Offset: 0x0007A4D1
	public bool IsStarted
	{
		get
		{
			return this.Status > TutorialStatus.NotStarted;
		}
	}

	// Token: 0x17000756 RID: 1878
	// (get) Token: 0x06002FF7 RID: 12279 RVA: 0x0007C2DC File Offset: 0x0007A4DC
	public bool IsInLesson
	{
		get
		{
			return this.Status == TutorialStatus.InStep || this.Status == TutorialStatus.AwaitingContinue || this.Status == TutorialStatus.StepComplete || this.Status == TutorialStatus.LessonComplete;
		}
	}

	// Token: 0x17000757 RID: 1879
	// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x0007C304 File Offset: 0x0007A504
	public bool IsStepOpen
	{
		get
		{
			return this.Status == TutorialStatus.InStep || this.Status == TutorialStatus.AwaitingContinue;
		}
	}

	// Token: 0x06002FF9 RID: 12281 RVA: 0x0007C31A File Offset: 0x0007A51A
	public static bool IsStepCompleted(TutorialProgress oldProgress, TutorialProgress newProgress)
	{
		return oldProgress.IsStepOpen && newProgress.LessonIndex == oldProgress.LessonIndex && (newProgress.ObjectiveIndex > oldProgress.ObjectiveIndex || newProgress.Status == TutorialStatus.StepComplete || newProgress.Status == TutorialStatus.LessonComplete);
	}

	// Token: 0x06002FFA RID: 12282 RVA: 0x0007C358 File Offset: 0x0007A558
	public static bool IsGoalReached(TutorialProgress oldProgress, TutorialProgress newProgress)
	{
		bool flag = newProgress.Status == TutorialStatus.InStep && newProgress.LessonIndex == oldProgress.LessonIndex && newProgress.ObjectiveIndex == oldProgress.ObjectiveIndex;
		TutorialObjective objective = TutorialLessonCatalog.GetObjective(newProgress);
		return flag && objective != null && objective.GoalCount > 0 && newProgress.ObjectiveStage > oldProgress.ObjectiveStage;
	}

	// Token: 0x06002FFB RID: 12283 RVA: 0x0007C3B2 File Offset: 0x0007A5B2
	public bool IsSameStage(TutorialProgress other)
	{
		return this.IsStepOpen == other.IsStepOpen && this.LessonIndex == other.LessonIndex && this.ObjectiveIndex == other.ObjectiveIndex && this.ObjectiveStage == other.ObjectiveStage;
	}

	// Token: 0x06002FFC RID: 12284 RVA: 0x0007C3F0 File Offset: 0x0007A5F0
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue<TutorialStatus>(ref this.Status, default(FastBufferWriter.ForEnums));
		serializer.SerializeValue<int>(ref this.LessonIndex, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<int>(ref this.ObjectiveIndex, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref this.ObjectivePercent);
		serializer.SerializeValue(ref this.ObjectiveStage);
	}

	// Token: 0x06002FFD RID: 12285 RVA: 0x0007C45C File Offset: 0x0007A65C
	public bool Equals(TutorialProgress other)
	{
		return this.Status == other.Status && this.LessonIndex == other.LessonIndex && this.ObjectiveIndex == other.ObjectiveIndex && this.ObjectivePercent == other.ObjectivePercent && this.ObjectiveStage == other.ObjectiveStage;
	}

	// Token: 0x04001238 RID: 4664
	public TutorialStatus Status;

	// Token: 0x04001239 RID: 4665
	public int LessonIndex;

	// Token: 0x0400123A RID: 4666
	public int ObjectiveIndex;

	// Token: 0x0400123B RID: 4667
	public byte ObjectivePercent;

	// Token: 0x0400123C RID: 4668
	public byte ObjectiveStage;
}
