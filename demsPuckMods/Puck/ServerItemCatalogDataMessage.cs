public class ServerItemCatalogDataMessage
{
	public Item[] items { get; set; }

	public ItemAccessRule[] accessRules { get; set; } = new ItemAccessRule[0];
}
