using System.Collections.Generic;
using UnityEngine.UIElements;

internal class AppearanceGroup
{
	public AppearanceCategory Category { get; }

	public AppearanceSubcategory Subcategory { get; }

	public string TabName { get; }

	public bool IsOptional { get; }

	public List<int> ItemIds { get; } = new List<int>();

	public Tab Tab { get; set; }

	public RadioButtonGroup RadioButtonGroup { get; set; }

	public VisualElement ItemList { get; set; }

	public KeyedElementList<int, AppearanceItemRow> Rows { get; set; }

	public AppearanceGroup(AppearanceCategory category, AppearanceSubcategory subcategory, string tabName, bool isOptional)
	{
		Category = category;
		Subcategory = subcategory;
		TabName = tabName;
		IsOptional = isOptional;
	}
}
