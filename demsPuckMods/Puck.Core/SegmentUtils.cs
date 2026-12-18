using UnityEngine;

public static class SegmentUtils
{
	public static int FindSegment(float[] bounds, float value, out float share)
	{
		int num = 0;
		int num2 = bounds.Length - 2;
		while (num < num2)
		{
			int num3 = (num + num2 + 1) / 2;
			if (bounds[num3] <= value)
			{
				num = num3;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		share = Mathf.InverseLerp(bounds[num], bounds[num + 1], value);
		return num;
	}
}
