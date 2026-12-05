using System;

// Token: 0x02000030 RID: 48
public static class AppearanceUtils
{
	// Token: 0x06000175 RID: 373 RVA: 0x00005558 File Offset: 0x00003758
	public static int GetShownItemId(AppearanceSubcategory subcategory)
	{
		int result;
		if (!GlobalStateManager.AppearancePreview.TryGetItemId(subcategory, out result))
		{
			return AppearanceUtils.GetEquippedItemId(subcategory);
		}
		return result;
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00005580 File Offset: 0x00003780
	public static int GetEquippedItemId(AppearanceSubcategory subcategory)
	{
		TeamRoleItemSlot slot;
		if (AppearanceUtils.TryGetTeamRoleItemSlot(subcategory, out slot))
		{
			return SettingsManager.GetTeamRoleItemId(slot, SettingsManager.Team, SettingsManager.Role);
		}
		switch (subcategory)
		{
		case AppearanceSubcategory.Flags:
			return SettingsManager.FlagID;
		case AppearanceSubcategory.Mustaches:
			return SettingsManager.MustacheID;
		case AppearanceSubcategory.Beards:
			return SettingsManager.BeardID;
		default:
			throw new ArgumentOutOfRangeException("subcategory", subcategory, null);
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x000055E4 File Offset: 0x000037E4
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
		}
		slot = TeamRoleItemSlot.Headgear;
		return false;
	}
}
