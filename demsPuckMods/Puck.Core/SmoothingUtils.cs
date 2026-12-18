using UnityEngine;

public static class SmoothingUtils
{
	public static float Approach(float value, float goal, float ratePerSecond, float deltaTime)
	{
		return Mathf.Lerp(value, goal, 1f - Mathf.Exp((0f - ratePerSecond) * deltaTime));
	}
}
