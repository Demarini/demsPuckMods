using System.Collections.Generic;

public static class PlayerContextMenuUtils
{
	public static List<ContextMenuItem> CreateProfileMenu(string steamId)
	{
		return new List<ContextMenuItem> { CreateProfileItem(steamId) };
	}

	public static ContextMenuItem CreateProfileItem(string steamId)
	{
		return new ContextMenuItem("VIEW STEAM PROFILE", delegate
		{
			EventManager.Trigger(new PlayerProfileOpenRequested(steamId));
		});
	}

	public static ContextMenuItem CreateMuteItem(string steamId)
	{
		bool isMuted = MuteListManager.IsMuted(steamId);
		return new ContextMenuItem(isMuted ? "UNMUTE" : "MUTE", delegate
		{
			EventManager.Trigger(new MuteListChangeRequested(steamId, !isMuted));
		});
	}
}
