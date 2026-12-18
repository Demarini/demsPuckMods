using UnityEngine;

public class TapeCourse : TapeTrack
{
	public readonly int Strip;

	public readonly int ColumnCount;

	private readonly float[,] heights;

	private readonly float[,] alongs;

	private TapeHeight[,] heightsBeneath;

	public int LastStep => Turns.Length - 1;

	public TapeCourse(TapeRun run, int strip, float[] turns)
		: base(run, strip, turns)
	{
		Strip = strip;
		ColumnCount = run.Columns.Length - 1;
		heights = new float[turns.Length, run.Columns.Length];
		alongs = new float[turns.Length, run.Columns.Length];
		for (int i = 0; i < turns.Length; i++)
		{
			for (int j = 0; j <= ColumnCount; j++)
			{
				alongs[i, j] = run.GetAlong(Edges[i], GetAcross(j));
			}
		}
	}

	public float GetAcross(int column)
	{
		return Run.Columns[column];
	}

	public float GetAlong(int step, int column)
	{
		return alongs[step, column];
	}

	public float GetLift(int step, int column)
	{
		return Run.GetLift(Turns[step], GetAcross(column));
	}

	public float GetHeight(int step, int column)
	{
		return heights[step, column];
	}

	public void SetHeight(int step, int column, float height)
	{
		heights[step, column] = height;
	}

	public void SetHeightsBeneath(TapeHeight[,] heightsBeneath)
	{
		this.heightsBeneath = heightsBeneath;
	}

	public TapeCell GetCell(int step, int startColumn, int endColumn)
	{
		return new TapeCell(GetAlong(step, startColumn), GetAlong(step, endColumn), GetAlong(step + 1, startColumn), GetAlong(step + 1, endColumn));
	}

	public bool TryGetHeightAt(float turn, float across, out TapeHeight height)
	{
		height = default(TapeHeight);
		if (turn < Turns[0] || turn > Turns[^1])
		{
			return false;
		}
		float share;
		int num = SegmentUtils.FindSegment(Turns, turn, out share);
		float share2;
		int num2 = SegmentUtils.FindSegment(Run.Columns, across, out share2);
		float num3 = Mathf.Lerp(Mathf.Lerp(GetHeight(num, num2), GetHeight(num, num2 + 1), share2), Mathf.Lerp(GetHeight(num + 1, num2), GetHeight(num + 1, num2 + 1), share2), share);
		float packed = ((heightsBeneath == null) ? num3 : (heightsBeneath[num, num2].Packed + Run.GetLift(turn, across)));
		height = new TapeHeight(num3, packed);
		return true;
	}
}
