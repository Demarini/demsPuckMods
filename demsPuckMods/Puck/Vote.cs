using System;
using DG.Tweening;

// Token: 0x02000277 RID: 631
public class Vote
{
	// Token: 0x0600144C RID: 5196 RVA: 0x00030278 File Offset: 0x0002E478
	public Vote(int id, VoteProposal proposal, string steamId)
	{
		this.Id = id;
		this.Name = proposal.Name;
		this.Title = proposal.Title;
		this.Description = proposal.Description;
		this.Question = (proposal.Question ?? string.Empty);
		this.Teams = proposal.Teams;
		this.Data = (proposal.Data ?? string.Empty);
		this.Enact = proposal.Enact;
		this.SteamId = steamId;
	}

	// Token: 0x04000747 RID: 1863
	public readonly int Id;

	// Token: 0x04000748 RID: 1864
	public readonly string Name;

	// Token: 0x04000749 RID: 1865
	public readonly string Title;

	// Token: 0x0400074A RID: 1866
	public readonly string Description;

	// Token: 0x0400074B RID: 1867
	public readonly string Question;

	// Token: 0x0400074C RID: 1868
	public readonly PlayerTeam[] Teams;

	// Token: 0x0400074D RID: 1869
	public readonly string Data;

	// Token: 0x0400074E RID: 1870
	public readonly Action Enact;

	// Token: 0x0400074F RID: 1871
	public readonly string SteamId;

	// Token: 0x04000750 RID: 1872
	internal Tween TimeoutTween;
}
