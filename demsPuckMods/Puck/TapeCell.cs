using UnityEngine;

public readonly struct TapeCell(float startLow, float startHigh, float endLow, float endHigh)
{
	public readonly float StartLow = startLow;

	public readonly float StartHigh = startHigh;

	public readonly float EndLow = endLow;

	public readonly float EndHigh = endHigh;

	public float Lowest => Mathf.Min(StartLow, EndLow);

	public float Highest => Mathf.Max(StartHigh, EndHigh);

	public float Length => Mathf.Max(StartHigh - StartLow, EndHigh - EndLow);
}
