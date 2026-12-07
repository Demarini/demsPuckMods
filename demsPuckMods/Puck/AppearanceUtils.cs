using System;

public static class AppearanceUtils
{
	public static int GetShownItemId(AppearanceSubcategory subcategory)
	{
		if (!GlobalStateManager.AppearancePreview.TryGetItemId(subcategory, out var itemId))
		{
			return GetEquippedItemId(subcategory);
		}
		return itemId;
	}

	public static int GetEquippedItemId(AppearanceSubcategory subcategory)
	{
		if (TryGetTeamRoleItemSlot(subcategory, out var slot))
		{
			return SettingsManager.GetTeamRoleItemId(slot, SettingsManager.Team, SettingsManager.Role);
		}
		return subcategory switch
		{
			AppearanceSubcategory.Flags => SettingsManager.FlagID, 
			AppearanceSubcategory.Mustaches => SettingsManager.MustacheID, 
			AppearanceSubcategory.Beards => SettingsManager.BeardID, 
			_ => throw new ArgumentOutOfRangeException("subcategory", subcategory, null), 
		};
	}

	public static bool TryGetTeamRoleItemSlot(AppearanceSubcategory subcategory, out TeamRoleItemSlot slot)
	{
		switch (subcategory)
		{
		case AppearanceSubcategory.Headgear:
			slot = TeamRoleItemSlot.Headgear;
			return true;
		case AppearanceSubcategory.Jerseys:
			slot = TeamRoleItemSlot.Jersey;
			return true;
		case AppearanceSubcategory.StickSkins:
			slot = TeamRoleItemSlot.StickSkin;
			return true;
		case AppearanceSubcategory.StickShaftTapes:
			slot = TeamRoleItemSlot.StickShaftTape;
			return true;
		case AppearanceSubcategory.StickBladeTapes:
			slot = TeamRoleItemSlot.StickBladeTape;
			return true;
		default:
			slot = TeamRoleItemSlot.Headgear;
			return false;
		}
	}
}
