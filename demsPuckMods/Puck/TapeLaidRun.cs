using UnityEngine;

public class TapeLaidRun
{
	public readonly TapeRun Run;

	public readonly TapeCourse[] Courses;

	public TapeLaidRun(TapeRun run, TapeCourse[] courses)
	{
		Run = run;
		Courses = courses;
	}

	public TapeHeight GetHeight(float around, float along)
	{
		TapeHeight tapeHeight = default(TapeHeight);
		float num = Mathf.Repeat(Run.GetTurn(around), 1f);
		float edge = Run.GetEdge(0, num);
		if (!Run.TryGetLapsAt(num, edge, along, out var firstLap, out var lastLap))
		{
			return tapeHeight;
		}
		for (int i = firstLap; i <= lastLap; i++)
		{
			int num2 = Mathf.FloorToInt((float)i / (float)Courses.Length);
			if (Courses[i - num2 * Courses.Length].TryGetHeightAt(num + (float)num2, Run.GetAcross(edge, i, along), out var height))
			{
				tapeHeight = TapeHeight.Max(tapeHeight, height);
			}
		}
		return tapeHeight;
	}
}
