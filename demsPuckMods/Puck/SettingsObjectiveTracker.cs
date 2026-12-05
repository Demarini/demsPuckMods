using System;

// Token: 0x02000516 RID: 1302
public class SettingsObjectiveTracker : ReadObjectiveTracker
{
	// Token: 0x06002EF8 RID: 12024 RVA: 0x0007A519 File Offset: 0x00078719
	public override void HandleUIScreenReceived(UIScreen screen)
	{
		base.HandleUIScreenReceived(screen);
		if (screen == UIScreen.Settings)
		{
			base.Stage = 1;
			return;
		}
		if (screen == UIScreen.None)
		{
			base.Stage = 0;
		}
	}
}
