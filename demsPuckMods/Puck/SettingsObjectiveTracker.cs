public class SettingsObjectiveTracker : ReadObjectiveTracker
{
	public override void HandleUIScreenReceived(UIScreen screen)
	{
		base.HandleUIScreenReceived(screen);
		switch (screen)
		{
		case UIScreen.Settings:
			base.Stage = 1;
			break;
		case UIScreen.None:
			base.Stage = 0;
			break;
		}
	}
}
