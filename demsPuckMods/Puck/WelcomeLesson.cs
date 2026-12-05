using System;

// Token: 0x020004FF RID: 1279
public class WelcomeLesson : TutorialLesson
{
	// Token: 0x06002EA1 RID: 11937 RVA: 0x0007989C File Offset: 0x00077A9C
	public WelcomeLesson() : base("WELCOME", new TutorialObjective[]
	{
		new ReadObjective("Welcome to Puck!")
		{
			Details = new string[]
			{
				"Learn the basic controls before your first game"
			},
			Tips = new string[]
			{
				"Hold {Click} to continue"
			}
		}
	})
	{
	}
}
