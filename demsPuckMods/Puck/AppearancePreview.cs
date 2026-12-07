using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;

public readonly record struct AppearancePreview()
{
	public IReadOnlyDictionary<AppearanceSubcategory, int> ItemIds { get; init; } = NoItemIds;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly IReadOnlyDictionary<AppearanceSubcategory, int> NoItemIds = new Dictionary<AppearanceSubcategory, int>();

	public bool TryGetItemId(AppearanceSubcategory subcategory, out int itemId)
	{
		return ItemIds.TryGetValue(subcategory, out itemId);
	}

	public AppearancePreview WithItemId(AppearanceSubcategory subcategory, int itemId)
	{
		Dictionary<AppearanceSubcategory, int> dictionary = CopyItemIds();
		dictionary[subcategory] = itemId;
		return this with
		{
			ItemIds = dictionary
		};
	}

	public AppearancePreview WithoutItemId(AppearanceSubcategory subcategory)
	{
		Dictionary<AppearanceSubcategory, int> dictionary = CopyItemIds();
		dictionary.Remove(subcategory);
		return this with
		{
			ItemIds = dictionary
		};
	}

	private Dictionary<AppearanceSubcategory, int> CopyItemIds()
	{
		return ItemIds.ToDictionary((KeyValuePair<AppearanceSubcategory, int> pair) => pair.Key, (KeyValuePair<AppearanceSubcategory, int> pair) => pair.Value);
	}

	public bool Equals(AppearancePreview other)
	{
		if (ItemIds.Count == other.ItemIds.Count)
		{
			return ItemIds.All((KeyValuePair<AppearanceSubcategory, int> pair) => other.ItemIds.TryGetValue(pair.Key, out var value) && value == pair.Value);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ItemIds.Count;
	}

	public override string ToString()
	{
		return "ItemIds: [" + string.Join(", ", ItemIds.Select((KeyValuePair<AppearanceSubcategory, int> pair) => $"{pair.Key}: {pair.Value}")) + "]";
	}
}
