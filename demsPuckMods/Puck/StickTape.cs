using System;

[Serializable]
public class StickTape
{
	public int ID;

	public TapePattern ShaftPattern;

	public TapePattern BladePattern;

	public bool IsDrawable
	{
		get
		{
			if (IsPatternDrawable(ShaftPattern))
			{
				return IsPatternDrawable(BladePattern);
			}
			return false;
		}
	}

	private static bool IsPatternDrawable(TapePattern pattern)
	{
		if (pattern != null)
		{
			return pattern.IsDrawable;
		}
		return false;
	}
}
