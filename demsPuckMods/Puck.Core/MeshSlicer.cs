using System.Collections.Generic;
using UnityEngine;

public class MeshSlicer
{
	private readonly struct Cut
	{
		public readonly Vector2 Start;

		public readonly Vector2 End;

		public readonly Vector2 Lowest;

		public readonly Vector2 Highest;

		public readonly float DistanceToOrigin;

		public Cut(Vector2 start, Vector2 end)
		{
			Start = start;
			End = end;
			Lowest = Vector2.Min(start, end);
			Highest = Vector2.Max(start, end);
			Vector2 rhs = end - start;
			float t = ((rhs.sqrMagnitude > 0f) ? (Vector2.Dot(-start, rhs) / rhs.sqrMagnitude) : 0f);
			DistanceToOrigin = Vector2.Lerp(start, end, t).magnitude;
		}

		public bool Overlaps(Vector2 lowest, Vector2 highest)
		{
			if (Lowest.x <= highest.x && Lowest.y <= highest.y && Highest.x >= lowest.x)
			{
				return Highest.y >= lowest.y;
			}
			return false;
		}
	}

	private const int TriangleCorners = 3;

	private readonly Vector3[] vertices;

	private readonly int[] triangles;

	private readonly Vector3[] planePoints;

	private readonly float touchDistance;

	public IReadOnlyList<Vector3> Vertices => vertices;

	public MeshSlicer(Mesh mesh, Matrix4x4 matrix, float touchDistance)
	{
		this.touchDistance = touchDistance;
		vertices = mesh.vertices;
		triangles = mesh.triangles;
		planePoints = new Vector3[vertices.Length];
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] = matrix.MultiplyPoint3x4(vertices[i]);
		}
	}

	public Vector2[] GetNearestHull(Pose plane)
	{
		return ConvexHullUtils.GetHull(GetNearestPart(GetCuts(plane)));
	}

	private List<Cut> GetCuts(Pose plane)
	{
		List<Cut> list = new List<Cut>();
		Matrix4x4 inverse = Matrix4x4.TRS(plane.position, plane.rotation, Vector3.one).inverse;
		for (int i = 0; i < vertices.Length; i++)
		{
			planePoints[i] = inverse.MultiplyPoint3x4(vertices[i]);
		}
		for (int j = 0; j < triangles.Length; j += 3)
		{
			Vector3 vector = planePoints[triangles[j]];
			Vector3 vector2 = planePoints[triangles[j + 1]];
			Vector3 vector3 = planePoints[triangles[j + 2]];
			if (IsCut(vector, vector2) && IsCut(vector, vector3))
			{
				list.Add(new Cut(GetCrossing(vector, vector2), GetCrossing(vector, vector3)));
			}
			else if (IsCut(vector2, vector) && IsCut(vector2, vector3))
			{
				list.Add(new Cut(GetCrossing(vector2, vector), GetCrossing(vector2, vector3)));
			}
			else if (IsCut(vector3, vector) && IsCut(vector3, vector2))
			{
				list.Add(new Cut(GetCrossing(vector3, vector), GetCrossing(vector3, vector2)));
			}
		}
		return list;
	}

	private List<Vector2> GetNearestPart(List<Cut> cuts)
	{
		List<Vector2> list = new List<Vector2>();
		if (cuts.Count == 0)
		{
			return list;
		}
		Cut cut = cuts[0];
		foreach (Cut cut3 in cuts)
		{
			if (cut3.DistanceToOrigin < cut.DistanceToOrigin)
			{
				cut = cut3;
			}
		}
		List<Cut> list2 = new List<Cut>(cuts);
		Vector2 vector = cut.Lowest;
		Vector2 vector2 = cut.Highest;
		Vector2 vector3 = Vector2.one * touchDistance;
		bool flag;
		do
		{
			flag = false;
			for (int num = list2.Count - 1; num >= 0; num--)
			{
				Cut cut2 = list2[num];
				if (cut2.Overlaps(vector - vector3, vector2 + vector3))
				{
					vector = Vector2.Min(vector, cut2.Lowest);
					vector2 = Vector2.Max(vector2, cut2.Highest);
					list.Add(cut2.Start);
					list.Add(cut2.End);
					flag = true;
					list2[num] = list2[list2.Count - 1];
					list2.RemoveAt(list2.Count - 1);
				}
			}
		}
		while (flag);
		return list;
	}

	private static bool IsCut(Vector3 start, Vector3 end)
	{
		return start.z < 0f != end.z < 0f;
	}

	private static Vector2 GetCrossing(Vector3 start, Vector3 end)
	{
		return Vector2.Lerp(start, end, start.z / (start.z - end.z));
	}
}
