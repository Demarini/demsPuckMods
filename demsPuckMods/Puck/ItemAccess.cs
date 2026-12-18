using System.Collections.Generic;
using System.Linq;

public class ItemAccess
{
	private readonly Dictionary<int, List<ItemAccessRule>> rulesByItemId = new Dictionary<int, List<ItemAccessRule>>();

	public void SetRules(ItemAccessRule[] rules)
	{
		rulesByItemId.Clear();
		foreach (ItemAccessRule item in rules.OrderBy((ItemAccessRule rule) => rule.supporterLevel))
		{
			int[] itemIds = item.itemIds;
			foreach (int key in itemIds)
			{
				if (!rulesByItemId.TryGetValue(key, out var value))
				{
					value = new List<ItemAccessRule>();
					rulesByItemId[key] = value;
				}
				value.Add(item);
			}
		}
	}

	public void Clear()
	{
		rulesByItemId.Clear();
	}

	public int? GetLowestSupporterLevel(int itemId)
	{
		if (!rulesByItemId.TryGetValue(itemId, out var value))
		{
			return null;
		}
		foreach (ItemAccessRule item in value)
		{
			if (item.IsActive)
			{
				return item.supporterLevel;
			}
		}
		return null;
	}
}
