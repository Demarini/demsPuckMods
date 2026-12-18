using System;
using System.Collections.Generic;
using UnityEngine;

public static class ConvexHullUtils
{
	public static Vector2[] GetHull(List<Vector2> points)
	{
		Vector2[] array = points.ToArray();
		Array.Sort(array, ComparePosition);
		Vector2[] array2 = new Vector2[array.Length * 2];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			num = AddPoint(array2, num, 0, array[i]);
		}
		int chainStart = Mathf.Max(0, num - 1);
		for (int num2 = array.Length - 2; num2 >= 0; num2--)
		{
			num = AddPoint(array2, num, chainStart, array[num2]);
		}
		Array.Resize(ref array2, Mathf.Max(0, num - 1));
		return array2;
	}

	private static int AddPoint(Vector2[] hull, int count, int chainStart, Vector2 point)
	{
		while (count >= chainStart + 2 && GetTurn(hull[count - 2], hull[count - 1], point) <= 0f)
		{
			count--;
		}
		hull[count] = point;
		return count + 1;
	}

	private static int ComparePosition(Vector2 first, Vector2 second)
	{
		int num = first.x.CompareTo(second.x);
		if (num == 0)
		{
			return first.y.CompareTo(second.y);
		}
		return num;
	}

	private static float GetTurn(Vector2 start, Vector2 middle, Vector2 end)
	{
		Vector2 vector = middle - start;
		Vector2 vector2 = end - start;
		return vector.x * vector2.y - vector.y * vector2.x;
	}
}
