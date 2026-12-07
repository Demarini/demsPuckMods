using System.Collections.Generic;

public class ExpiringCache<TKey, TValue>
{
	private readonly Dictionary<TKey, (TValue Value, Freshness Freshness)> entries = new Dictionary<TKey, (TValue, Freshness)>();

	public bool TryGet(TKey key, out TValue value)
	{
		if (entries.TryGetValue(key, out (TValue, Freshness) value2) && !value2.Item2.IsStale)
		{
			(value, _) = value2;
			return true;
		}
		value = default(TValue);
		return false;
	}

	public void Set(TKey key, TValue value, float maxAgeSeconds)
	{
		Freshness freshness = new Freshness();
		freshness.Renew(maxAgeSeconds);
		entries[key] = (value, freshness);
	}

	public void Clear()
	{
		entries.Clear();
	}
}
