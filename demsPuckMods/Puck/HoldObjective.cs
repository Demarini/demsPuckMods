using System;

// Token: 0x02000505 RID: 1285
public class HoldObjective : TutorialObjective
{
	// Token: 0x17000716 RID: 1814
	// (get) Token: 0x06002EBA RID: 11962 RVA: 0x00079C00 File Offset: 0x00077E00
	public Func<Player, bool> IsHeld { get; }

	// Token: 0x17000717 RID: 1815
	// (get) Token: 0x06002EBB RID: 11963 RVA: 0x00079C08 File Offset: 0x00077E08
	public float Seconds { get; }

	// Token: 0x06002EBC RID: 11964 RVA: 0x00079C10 File Offset: 0x00077E10
	public HoldObjective(string instruction, Func<Player, bool> isHeld, float seconds) : base(instruction)
	{
		this.IsHeld = isHeld;
		this.Seconds = seconds;
	}

	// Token: 0x06002EBD RID: 11965 RVA: 0x00079C27 File Offset: 0x00077E27
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new HoldObjectiveTracker();
	}
}
