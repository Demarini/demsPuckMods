using System.Text.Json.Serialization;

public class ShopOffer
{
	public int id { get; set; }

	public string name { get; set; }

	public int[] itemIds { get; set; } = new int[0];

	public long price { get; set; }

	public long originalPrice { get; set; }

	public double? endsAt { get; set; }

	public double? discountEndsAt { get; set; }

	[JsonIgnore]
	public bool IsDiscounted => price < originalPrice;
}
