using UnityEngine;

public static class ObjectUtils
{
	public static void DestroyOwned(Object owned)
	{
		if (!(owned == null))
		{
			if (Application.isPlaying)
			{
				Object.Destroy(owned);
			}
			else
			{
				Object.DestroyImmediate(owned);
			}
		}
	}
}
