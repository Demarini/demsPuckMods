using UnityEngine;

public readonly struct TapeHeight(float surface, float packed)
{
	public readonly float Surface = surface;

	public readonly float Packed = packed;

	public static TapeHeight Max(TapeHeight first, TapeHeight second)
	{
		return new TapeHeight(Mathf.Max(first.Surface, second.Surface), Mathf.Max(first.Packed, second.Packed));
	}
}
