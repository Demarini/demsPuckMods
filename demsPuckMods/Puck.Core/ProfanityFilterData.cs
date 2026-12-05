using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

public sealed record ProfanityFilterData(IReadOnlyList<KeyValuePair<string, string>> Confusables, IReadOnlyList<KeyValuePair<string, string>> LeetSpeak, IReadOnlyList<KeyValuePair<string, ProfanityFilterPhrase>> Phrases)
{
	public static ProfanityFilterData Parse(string json)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		JsonElement rootElement = jsonDocument.RootElement;
		return new ProfanityFilterData(GetJavaScriptProperties(rootElement.GetProperty("confusables"), (JsonElement value) => value.GetString()), GetJavaScriptProperties(rootElement.GetProperty("leetSpeak"), (JsonElement value) => value.GetString()), GetJavaScriptProperties(rootElement.GetProperty("phrases"), (JsonElement value) => new ProfanityFilterPhrase(GetStrings(value.GetProperty("patterns")), GetStrings(value.GetProperty("whitelistedTerms")))));
	}

	private static string[] GetStrings(JsonElement array)
	{
		return (from item in array.EnumerateArray()
			select item.GetString()).ToArray();
	}

	private static List<KeyValuePair<string, T>> GetJavaScriptProperties<T>(JsonElement element, Func<JsonElement, T> read)
	{
		List<KeyValuePair<string, T>> list = new List<KeyValuePair<string, T>>();
		foreach (JsonProperty property in element.EnumerateObject())
		{
			int num = list.FindIndex((KeyValuePair<string, T> existing) => existing.Key == property.Name);
			KeyValuePair<string, T> keyValuePair = new KeyValuePair<string, T>(property.Name, read(property.Value));
			if (num == -1)
			{
				list.Add(keyValuePair);
			}
			else
			{
				list[num] = keyValuePair;
			}
		}
		return (from keyValuePair2 in list
			where IsArrayIndex(keyValuePair2.Key)
			orderby uint.Parse(keyValuePair2.Key, CultureInfo.InvariantCulture)
			select keyValuePair2).Concat(list.Where((KeyValuePair<string, T> keyValuePair2) => !IsArrayIndex(keyValuePair2.Key))).ToList();
	}

	private static bool IsArrayIndex(string key)
	{
		if (uint.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result != uint.MaxValue)
		{
			return result.ToString(CultureInfo.InvariantCulture) == key;
		}
		return false;
	}
}
