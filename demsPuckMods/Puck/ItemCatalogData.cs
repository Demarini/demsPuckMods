public class ItemCatalogData
{
	public string itemsVersion { get; set; }

	public Item[] items { get; set; }

	public ItemAccessRule[] accessRules { get; set; } = new ItemAccessRule[0];

	public Shop shop { get; set; } = new Shop();
}
