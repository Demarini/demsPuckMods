using System;
using UnityEngine;

// Token: 0x02000181 RID: 385
public static class MmrUtils
{
	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06000B6B RID: 2923 RVA: 0x00017A8A File Offset: 0x00015C8A
	public static int TierCount
	{
		get
		{
			return MmrUtils.TierFloors.Length;
		}
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x00017A94 File Offset: 0x00015C94
	public static int GetTier(int mmr)
	{
		int num = 0;
		while (num + 1 < MmrUtils.TierFloors.Length && mmr >= MmrUtils.TierFloors[num + 1])
		{
			num++;
		}
		return num;
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x00017AC2 File Offset: 0x00015CC2
	public static int GetTierFloor(int tier)
	{
		return MmrUtils.TierFloors[tier];
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x00017ACC File Offset: 0x00015CCC
	public static int? GetNextTierFloor(int mmr)
	{
		int num = MmrUtils.GetTier(mmr) + 1;
		if (num >= MmrUtils.TierFloors.Length)
		{
			return null;
		}
		return new int?(MmrUtils.TierFloors[num]);
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x00017B02 File Offset: 0x00015D02
	public static float GetTierProgress(int mmr)
	{
		return Mathf.Clamp01(MmrUtils.GetGaugePosition(mmr) - (float)MmrUtils.GetTier(mmr));
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x00017B18 File Offset: 0x00015D18
	public static float GetGaugePosition(int mmr)
	{
		int tier = MmrUtils.GetTier(mmr);
		return (float)tier + (float)(mmr - MmrUtils.GetTierFloor(tier)) / (float)MmrUtils.GetTierSpan(tier);
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x00017B40 File Offset: 0x00015D40
	public static int GetMmrAtGaugePosition(float position)
	{
		int num = Mathf.Clamp(Mathf.FloorToInt(position), 0, MmrUtils.TierCount - 1);
		return MmrUtils.GetTierFloor(num) + Mathf.RoundToInt((position - (float)num) * (float)MmrUtils.GetTierSpan(num));
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x00017B79 File Offset: 0x00015D79
	private static int GetTierSpan(int tier)
	{
		return ((tier + 1 < MmrUtils.TierFloors.Length) ? MmrUtils.TierFloors[tier + 1] : 2500) - MmrUtils.TierFloors[tier];
	}

	// Token: 0x040003B5 RID: 949
	private static readonly int[] TierFloors = new int[]
	{
		0,
		1000,
		1250,
		1500,
		1750,
		2000,
		2250
	};

	// Token: 0x040003B6 RID: 950
	private const int TopTierFullMmr = 2500;
}
