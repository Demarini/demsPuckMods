using System;

// Token: 0x0200051C RID: 1308
public class TurnAroundObjective : TutorialObjective
{
	// Token: 0x17000724 RID: 1828
	// (get) Token: 0x06002F0D RID: 12045 RVA: 0x0007A7EF File Offset: 0x000789EF
	public float Degrees { get; }

	// Token: 0x06002F0E RID: 12046 RVA: 0x0007A7F7 File Offset: 0x000789F7
	public TurnAroundObjective(string instruction, float degrees) : base(instruction)
	{
		this.Degrees = degrees;
	}

	// Token: 0x06002F0F RID: 12047 RVA: 0x0007A807 File Offset: 0x00078A07
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new TurnAroundObjectiveTracker();
	}
}
