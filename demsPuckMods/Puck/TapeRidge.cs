using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TapeRidge
{
	private readonly float[] heights;

	private readonly float cellLength;

	public TapeRidge(TapeStack stack, MeshSleeve sleeve, TapeRun run)
	{
		heights = new float[Mathf.CeilToInt(sleeve.Length / 0.01f)];
		cellLength = sleeve.Length / (float)heights.Length;
		if (stack.IsEmpty)
		{
			return;
		}
		int aroundCount = Mathf.CeilToInt(sleeve.Perimeter / 0.01f);
		for (int i = 0; i < heights.Length; i++)
		{
			float along = ((float)i + 0.5f) * cellLength;
			heights[i] = Enumerable.Range(0, aroundCount).Max((int around) => stack.GetHeight((float)around / (float)aroundCount, along).Surface);
		}
		float distance = run.AxialWidth / (float)(run.Columns.Length - 1);
		Spread(run.AxialWidth, Mathf.Max);
		Spread(run.AxialWidth, Mathf.Min);
		Spread(distance, Mathf.Max);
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
		for (int i = 0; i < course.Turns.Length; i++)
		{
			for (int j = 0; j <= course.ColumnCount; j++)
			{
				float height = GetHeight(course.GetAlong(i, j));
				course.SetHeight(i, j, height + course.GetLift(i, j));
			}
		}
	}

	private float GetHeight(float along)
	{
		return heights[Mathf.Clamp((int)(along / cellLength), 0, heights.Length - 1)];
	}

	private void Spread(float distance, Func<float, float, float> select)
	{
		float[] array = (float[])heights.Clone();
		int num = Mathf.CeilToInt(distance / cellLength);
		for (int i = 0; i < heights.Length; i++)
		{
			for (int j = Mathf.Max(0, i - num); j <= Mathf.Min(heights.Length - 1, i + num); j++)
			{
				heights[i] = select(heights[i], array[j]);
			}
		}
	}
}
