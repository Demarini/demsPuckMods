using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;

// Token: 0x0200019B RID: 411
public static class ProbeUtils
{
	// Token: 0x06000BF4 RID: 3060 RVA: 0x0001931C File Offset: 0x0001751C
	public static string GetContinentCode(string continent)
	{
		string result;
		if (continent == null || !ProbeUtils.ContinentCodes.TryGetValue(continent, out result))
		{
			return continent;
		}
		return result;
	}

	// Token: 0x06000BF5 RID: 3061 RVA: 0x00019340 File Offset: 0x00017540
	public static T[] GetOnePerRegion<T>(IEnumerable<T> items, Func<T, Probe> getProbe)
	{
		Func<T, int> <>9__2;
		return (from item in items
		group item by getProbe(item).ToLabel()).Select(delegate(IGrouping<string, T> region)
		{
			Func<!0, int> keySelector;
			if ((keySelector = <>9__2) == null)
			{
				keySelector = (<>9__2 = ((T item) => getProbe(item).priority));
			}
			return region.OrderByDescending(keySelector).First<T>();
		}).ToArray<T>();
	}

	// Token: 0x06000BF6 RID: 3062 RVA: 0x00019384 File Offset: 0x00017584
	public static int CompareByRoundTrip(ProbeRtt probeRttA, ProbeRtt probeRttB)
	{
		int num = probeRttA.RoundTripMs.GetValueOrDefault(int.MaxValue).CompareTo(probeRttB.RoundTripMs.GetValueOrDefault(int.MaxValue));
		if (num == 0)
		{
			return string.CompareOrdinal(probeRttA.Probe.ToLabel(), probeRttB.Probe.ToLabel());
		}
		return num;
	}

	// Token: 0x04000409 RID: 1033
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<string, string> ContinentCodes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"Africa",
			"AF"
		},
		{
			"Asia",
			"AS"
		},
		{
			"Europe",
			"EU"
		},
		{
			"North America",
			"NA"
		},
		{
			"Oceania",
			"OC"
		},
		{
			"South America",
			"SA"
		}
	};
}
