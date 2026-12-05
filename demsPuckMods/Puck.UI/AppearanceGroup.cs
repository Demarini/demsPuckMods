using System.Collections.Generic;
using UnityEngine.UIElements;

internal class AppearanceGroup
{
	public AppearanceCategory Category { get; }

	public AppearanceSubcategory Subcategory { get; }

	public string TabName { get; }

	public string ItemCategory { get; }

	public List<AppearanceItem> Items { get; }

	public Tab Tab { get; set; }

	public RadioButtonGroup RadioButtonGroup { get; set; }

	public VisualElement ItemList { get; set; }

	public List<RadioButton> RadioButtons { get; } = new List<RadioButton>();

	public AppearanceGroup(AppearanceCategory category, AppearanceSubcategory subcategory, string tabName, string itemCategory, List<AppearanceItem> items)
	{
		Category = category;
		Subcategory = subcategory;
		TabName = tabName;
		ItemCategory = itemCategory;
		Items = items;
	}
}
