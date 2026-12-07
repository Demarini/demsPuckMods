using UnityEngine;

public static class MmrUtils
{
	private static readonly int[] TierFloors = new int[7] { 0, 1000, 1250, 1500, 1750, 2000, 2250 };

	private const int TopTierFullMmr = 2500;

	public static int TierCount => TierFloors.Length;

	public static int GetTier(int mmr)
	{
		int i;
		for (i = 0; i + 1 < TierFloors.Length && mmr >= TierFloors[i + 1]; i++)
		{
		}
		return i;
	}

	public static int GetTierFloor(int tier)
	{
		return TierFloors[tier];
	}

	public static int? GetNextTierFloor(int mmr)
	{
		int num = GetTier(mmr) + 1;
		if (num >= TierFloors.Length)
		{
			return null;
		}
		return TierFloors[num];
	}

	public static float GetTierProgress(int mmr)
	{
		return Mathf.Clamp01(GetGaugePosition(mmr) - (float)GetTier(mmr));
	}

	public static float GetGaugePosition(int mmr)
	{
		int tier = GetTier(mmr);
		return (float)tier + (float)(mmr - GetTierFloor(tier)) / (float)GetTierSpan(tier);
	}

	public static int GetMmrAtGaugePosition(float position)
	{
		int num = Mathf.Clamp(Mathf.FloorToInt(position), 0, TierCount - 1);
		return GetTierFloor(num) + Mathf.RoundToInt((position - (float)num) * (float)GetTierSpan(num));
	}

	private static int GetTierSpan(int tier)
	{
		return ((tier + 1 < TierFloors.Length) ? TierFloors[tier + 1] : 2500) - TierFloors[tier];
	}
}
