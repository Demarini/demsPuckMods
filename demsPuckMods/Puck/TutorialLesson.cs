using System;
using System.Collections.Generic;

// Token: 0x02000530 RID: 1328
public abstract class TutorialLesson
{
	// Token: 0x17000736 RID: 1846
	// (get) Token: 0x06002F9C RID: 12188 RVA: 0x0007BB50 File Offset: 0x00079D50
	public string Title { get; }

	// Token: 0x17000737 RID: 1847
	// (get) Token: 0x06002F9D RID: 12189 RVA: 0x0007BB58 File Offset: 0x00079D58
	public IReadOnlyList<TutorialObjective> Objectives { get; }

	// Token: 0x06002F9E RID: 12190 RVA: 0x0007BB60 File Offset: 0x00079D60
	protected TutorialLesson(string title, params TutorialObjective[] objectives)
	{
		this.Title = title;
		this.Objectives = objectives;
	}

	// Token: 0x17000738 RID: 1848
	// (get) Token: 0x06002F9F RID: 12191 RVA: 0x000154F1 File Offset: 0x000136F1
	public virtual PlayerRole Role
	{
		get
		{
			return PlayerRole.Attacker;
		}
	}

	// Token: 0x17000739 RID: 1849
	// (get) Token: 0x06002FA0 RID: 12192 RVA: 0x000154BD File Offset: 0x000136BD
	public virtual TutorialGameUI IntroducedGameUI
	{
		get
		{
			return TutorialGameUI.None;
		}
	}

	// Token: 0x1700073A RID: 1850
	// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x000154BD File Offset: 0x000136BD
	public virtual bool HasPuck
	{
		get
		{
			return false;
		}
	}
}
