using System;

// Token: 0x020004FB RID: 1275
public class MinimapLesson : TutorialLesson
{
	// Token: 0x06002E97 RID: 11927 RVA: 0x00079424 File Offset: 0x00077624
	public MinimapLesson() : base("MINIMAP", new TutorialObjective[]
	{
		new ReadObjective("Use the minimap to track the puck and the players around you")
		{
			Tips = new string[]
			{
				"{Hold,Toggle:Look} to look around freely"
			}
		}
	})
	{
	}

	// Token: 0x1700070C RID: 1804
	// (get) Token: 0x06002E98 RID: 11928 RVA: 0x00027710 File Offset: 0x00025910
	public override TutorialGameUI IntroducedGameUI
	{
		get
		{
			return TutorialGameUI.Minimap;
		}
	}
}
