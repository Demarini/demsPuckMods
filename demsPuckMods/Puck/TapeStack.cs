using System.Collections.Generic;
using System.Linq;

public class TapeStack
{
	private readonly List<TapeLaidRun> runs = new List<TapeLaidRun>();

	public IReadOnlyList<TapeLaidRun> Runs => runs;

	public IEnumerable<float> Bounds => runs.SelectMany(GetBounds);

	public bool IsEmpty => runs.Count == 0;

	public void Lay(TapeRun run, TapeCourse[] courses)
	{
		runs.Add(new TapeLaidRun(run, courses));
	}

	public TapeHeight GetHeight(float around, float along)
	{
		TapeHeight tapeHeight = default(TapeHeight);
		foreach (TapeLaidRun run in runs)
		{
			tapeHeight = TapeHeight.Max(tapeHeight, run.GetHeight(around, along));
		}
		return tapeHeight;
	}

	private static float[] GetBounds(TapeLaidRun laidRun)
	{
		return new float[2]
		{
			laidRun.Run.LowestAlong,
			laidRun.Run.HighestAlong
		};
	}
}
