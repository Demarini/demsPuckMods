using System;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ProfanityUtils
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static ProfanityMatcher matcher;

	static ProfanityUtils()
	{
		Logger = new Logger("ProfanityUtils");
		LoadProfanityFilter();
	}

	private static void LoadProfanityFilter()
	{
		try
		{
			matcher = new ProfanityMatcher(ProfanityFilterData.Parse(Resources.Load<TextAsset>("profanity_filter").text));
			Logger.Info("Loaded the profanity filter");
		}
		catch (Exception ex)
		{
			Logger.Error("Error loading the profanity filter: " + ex.Message);
		}
	}

	public static bool ContainsProfanity(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return matcher?.GetMatchedPhrase(text) != null;
		}
		return false;
	}

	public static string CensorProfanity(string text)
	{
		if (string.IsNullOrEmpty(text) || matcher == null)
		{
			return text;
		}
		bool[] array = null;
		foreach (ProfanityMatch match in matcher.GetMatches(text))
		{
			if (array == null)
			{
				array = new bool[text.Length];
			}
			for (int i = match.Start; i < match.Start + match.Length; i++)
			{
				array[i] = true;
			}
		}
		if (array == null)
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		for (int j = 0; j < text.Length; j++)
		{
			if (!array[j])
			{
				stringBuilder.Append(text[j]);
			}
			else if (!char.IsLowSurrogate(text[j]))
			{
				stringBuilder.Append('*');
			}
		}
		return stringBuilder.ToString();
	}
}
