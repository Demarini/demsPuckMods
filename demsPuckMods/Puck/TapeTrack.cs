using UnityEngine;

public class TapeTrack
{
	public readonly TapeRun Run;

	public readonly float[] Turns;

	public readonly float[] Edges;

	public TapeTrack(TapeRun run, int strip, float[] turns)
	{
		Run = run;
		Turns = turns;
		Edges = new float[turns.Length];
		for (int i = 0; i < turns.Length; i++)
		{
			Edges[i] = run.GetEdge(strip, turns[i]);
		}
	}

	public bool Covers(in TapeCell cell, int step)
	{
		return Covers(in cell, step, int.MinValue);
	}

	public bool CoversWithLaterLap(in TapeCell cell, int step)
	{
		return Covers(in cell, step, 1);
	}

	private bool Covers(in TapeCell cell, int step, int firstLap)
	{
		if (!Run.IsWithin(cell.Lowest) || !Run.IsWithin(cell.Highest))
		{
			return false;
		}
		float num = Edges[step];
		float num2 = Edges[step + 1];
		float shortestReach = Mathf.Max(Mathf.Max(cell.StartHigh - num, cell.EndHigh - num2) - Run.AxialWidth - 0.0001f, Run.LowestAlong - Run.AxialWidth - Mathf.Min(num, num2));
		float longestReach = Mathf.Min(Mathf.Min(cell.StartLow - num, cell.EndLow - num2) + 0.0001f, Run.HighestAlong - Mathf.Max(num, num2));
		Run.GetLaps(Turns[step], Turns[step + 1], shortestReach, longestReach, out var firstLap2, out var lastLap);
		return Mathf.Max(firstLap, firstLap2) <= lastLap;
	}
}
