using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;

public static class ProbeUtils
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<string, string> ContinentCodes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "Africa", "AF" },
		{ "Asia", "AS" },
		{ "Europe", "EU" },
		{ "North America", "NA" },
		{ "Oceania", "OC" },
		{ "South America", "SA" }
	};

	public static string GetContinentCode(string continent)
	{
		if (continent == null || !ContinentCodes.TryGetValue(continent, out var value))
		{
			return continent;
		}
		return value;
	}

	public static T[] GetOnePerRegion<T>(IEnumerable<T> items, Func<T, Probe> getProbe)
	{
		return (from item in items
			group item by getProbe(item).ToLabel() into region
			select region.OrderByDescending((T item) => getProbe(item).priority).First()).ToArray();
	}

	public static int CompareByRoundTrip(ProbeRtt probeRttA, ProbeRtt probeRttB)
	{
		int num = (probeRttA.RoundTripMs ?? int.MaxValue).CompareTo(probeRttB.RoundTripMs ?? int.MaxValue);
		if (num == 0)
		{
			return string.CompareOrdinal(probeRttA.Probe.ToLabel(), probeRttB.Probe.ToLabel());
		}
		return num;
	}
}
