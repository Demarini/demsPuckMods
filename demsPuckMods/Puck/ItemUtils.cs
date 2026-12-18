using System;

public static class ItemUtils
{
	public static string GetItemType(AppearanceSubcategory subcategory)
	{
		return subcategory switch
		{
			AppearanceSubcategory.Flags => "flag", 
			AppearanceSubcategory.Headgear => "headgear", 
			AppearanceSubcategory.Mustaches => "mustache", 
			AppearanceSubcategory.Beards => "beard", 
			AppearanceSubcategory.Jerseys => "jersey", 
			AppearanceSubcategory.StickSkins => "stickSkin", 
			AppearanceSubcategory.StickShaftTapes => "tape", 
			AppearanceSubcategory.StickBladeTapes => "tape", 
			_ => throw new ArgumentOutOfRangeException("subcategory", subcategory, null), 
		};
	}

	public static string GetTypeName(string itemType)
	{
		return itemType switch
		{
			"flag" => "Flag", 
			"headgear" => "Headgear", 
			"mustache" => "Mustache", 
			"beard" => "Beard", 
			"jersey" => "Jersey", 
			"stickSkin" => "Stick skin", 
			"tape" => "Tape", 
			_ => string.Empty, 
		};
	}

	public static bool IsForSubcategory(Item item, AppearanceSubcategory subcategory)
	{
		return item.type == GetItemType(subcategory);
	}

	public static bool IsForRole(Item item, PlayerRole role)
	{
		if (role != PlayerRole.Goalie)
		{
			return item.IsAttackerItem;
		}
		return item.IsGoalieItem;
	}

	public static string GetEditorDisplayName(int itemId)
	{
		return ItemManager.GetItemById(itemId)?.EditorDisplayName ?? itemId.ToString();
	}
}
