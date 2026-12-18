using System.Collections.Generic;
using UnityEngine;

public class TapeDrape
{
	private readonly TapeStack stack;

	private readonly MeshSleeve sleeve;

	public TapeDrape(TapeStack stack, MeshSleeve sleeve)
	{
		this.stack = stack;
		this.sleeve = sleeve;
	}

	public void SetHeights(IEnumerable<TapeCourse> courses)
	{
		foreach (TapeCourse course in courses)
		{
			SetHeights(course);
		}
	}

	private void SetHeights(TapeCourse course)
	{
		TapeHeight[,] heightsBeneath = GetHeightsBeneath(course);
		TapeHeight[] array = new TapeHeight[course.ColumnCount + 1];
		float[] array2 = new float[array.Length];
		course.SetHeightsBeneath(heightsBeneath);
		for (int i = 0; i < course.Turns.Length; i++)
		{
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = GetHighestNeighbour(heightsBeneath, i, j);
				array2[j] = array[j].Packed;
			}
			PullTaut(array2, course.Run.Columns);
			for (int k = 0; k < array.Length; k++)
			{
				float height = Mathf.Max(array2[k] + course.GetLift(i, k), array[k].Surface + 0.0001f);
				course.SetHeight(i, k, height);
			}
		}
	}

	private TapeHeight[,] GetHeightsBeneath(TapeCourse course)
	{
		TapeHeight[,] array = new TapeHeight[course.LastStep, course.ColumnCount];
		for (int i = 0; i < course.LastStep; i++)
		{
			for (int j = 0; j < course.ColumnCount; j++)
			{
				array[i, j] = GetHighestBeneath(course, i, j);
			}
		}
		return array;
	}

	private TapeHeight GetHighestBeneath(TapeCourse course, int step, int column)
	{
		TapeRun run = course.Run;
		TapeHeight tapeHeight = default(TapeHeight);
		int sampleCount = GetSampleCount((course.Turns[step + 1] - course.Turns[step]) * sleeve.Perimeter);
		int sampleCount2 = GetSampleCount((course.GetAcross(column + 1) - course.GetAcross(column)) * run.AxialWidth);
		for (int i = 0; i < sampleCount; i++)
		{
			float turn = Mathf.Lerp(course.Turns[step], course.Turns[step + 1], ((float)i + 0.5f) / (float)sampleCount);
			float edge = run.GetEdge(course.Strip, turn);
			for (int j = 0; j < sampleCount2; j++)
			{
				float num = Mathf.Lerp(course.GetAcross(column), course.GetAcross(column + 1), ((float)j + 0.5f) / (float)sampleCount2);
				float along = edge + run.AxialWidth * num;
				if (run.IsWithin(along))
				{
					tapeHeight = TapeHeight.Max(tapeHeight, stack.GetHeight(run.GetAround(turn), along));
				}
			}
		}
		return tapeHeight;
	}

	private static int GetSampleCount(float length)
	{
		return Mathf.CeilToInt(length / 0.01f);
	}

	private static TapeHeight GetHighestNeighbour(TapeHeight[,] heightsBeneath, int step, int column)
	{
		TapeHeight tapeHeight = default(TapeHeight);
		int num = Mathf.Min(step, heightsBeneath.GetLength(0) - 1);
		int num2 = Mathf.Min(column, heightsBeneath.GetLength(1) - 1);
		for (int i = Mathf.Max(0, step - 1); i <= num; i++)
		{
			for (int j = Mathf.Max(0, column - 1); j <= num2; j++)
			{
				tapeHeight = TapeHeight.Max(tapeHeight, heightsBeneath[i, j]);
			}
		}
		return tapeHeight;
	}

	private static void PullTaut(float[] heights, float[] positions)
	{
		int num = 0;
		while (num < heights.Length - 1)
		{
			int num2 = num + 1;
			for (int i = num + 2; i < heights.Length; i++)
			{
				if (GetSlope(num, i) >= GetSlope(num, num2))
				{
					num2 = i;
				}
			}
			for (int j = num + 1; j < num2; j++)
			{
				heights[j] = heights[num] + GetSlope(num, num2) * (positions[j] - positions[num]);
			}
			num = num2;
		}
		float GetSlope(int start, int end)
		{
			return (heights[end] - heights[start]) / (positions[end] - positions[start]);
		}
	}
}
