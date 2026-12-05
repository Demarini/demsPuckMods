using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PerimeterDecalProjection : DecalProjection
{
	private const float MaxWallNormalHeight = 0.5f;

	[SerializeField]
	private PerimeterDecalSides sides = PerimeterDecalSides.Inside;

	[SerializeField]
	[Min(0f)]
	private float bottomInset;

	[SerializeField]
	[Min(0f)]
	private float topInset;

	public PerimeterDecalProjection()
	{
	}

	public PerimeterDecalProjection(PerimeterDecalSides sides, float bottomInset, float topInset)
	{
		this.sides = sides;
		this.bottomInset = bottomInset;
		this.topInset = topInset;
	}

	public override DecalProjectionResult Project(Mesh mesh)
	{
		Vector3[] vertices = mesh.vertices;
		Vector3[] normals = mesh.normals;
		List<Vector2> convexOutline = GetConvexOutline(vertices);
		float[] distancesAlong = GetDistancesAlong(convexOutline);
		float num = distancesAlong[convexOutline.Count];
		float num2 = mesh.bounds.min.y + bottomInset;
		float y = mesh.bounds.size.y - bottomInset - topInset;
		Vector2[] array = new Vector2[vertices.Length];
		bool[] array2 = new bool[vertices.Length];
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector2 point = new Vector2(vertices[i].x, vertices[i].z);
			Vector2 inward;
			float distanceAlong = GetDistanceAlong(convexOutline, distancesAlong, point, out inward);
			bool num3 = Vector2.Dot(new Vector2(normals[i].x, normals[i].z), inward) > 0f;
			PerimeterDecalSides perimeterDecalSides = (num3 ? PerimeterDecalSides.Inside : PerimeterDecalSides.Outside);
			float x = (num3 ? (num - distanceAlong) : distanceAlong);
			array[i] = new Vector2(x, vertices[i].y - num2);
			array2[i] = Mathf.Abs(normals[i].y) <= 0.5f && (sides & perimeterDecalSides) != 0;
		}
		return new DecalProjectionResult(array, array2, new Vector2(num, y), DecalLayout.Wrap);
	}

	private static List<Vector2> GetConvexOutline(Vector3[] vertices)
	{
		List<Vector2> list = new List<Vector2>(vertices.Length);
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector3 vector = vertices[i];
			list.Add(new Vector2(vector.x, vector.z));
		}
		list.Sort((Vector2 a, Vector2 b) => (a.x == b.x) ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
		List<Vector2> list2 = new List<Vector2>();
		foreach (Vector2 item in list)
		{
			AddOutlinePoint(list2, item, 2);
		}
		int minimumCount = list2.Count + 1;
		for (int num = list.Count - 2; num >= 0; num--)
		{
			AddOutlinePoint(list2, list[num], minimumCount);
		}
		list2.RemoveAt(list2.Count - 1);
		return list2;
	}

	private static void AddOutlinePoint(List<Vector2> outline, Vector2 point, int minimumCount)
	{
		while (outline.Count >= minimumCount && TurnDirection(outline[outline.Count - 2], outline[outline.Count - 1], point) <= 0f)
		{
			outline.RemoveAt(outline.Count - 1);
		}
		outline.Add(point);
	}

	private static float TurnDirection(Vector2 origin, Vector2 first, Vector2 second)
	{
		return (first.x - origin.x) * (second.y - origin.y) - (first.y - origin.y) * (second.x - origin.x);
	}

	private static float[] GetDistancesAlong(List<Vector2> outline)
	{
		float[] array = new float[outline.Count + 1];
		for (int i = 0; i < outline.Count; i++)
		{
			array[i + 1] = array[i] + Vector2.Distance(outline[i], outline[(i + 1) % outline.Count]);
		}
		return array;
	}

	private static float GetDistanceAlong(List<Vector2> outline, float[] distancesAlong, Vector2 point, out Vector2 inward)
	{
		float num = float.MaxValue;
		float result = 0f;
		inward = Vector2.zero;
		for (int i = 0; i < outline.Count; i++)
		{
			Vector2 vector = outline[i];
			Vector2 vector2 = outline[(i + 1) % outline.Count] - vector;
			float num2 = Mathf.Clamp01(Vector2.Dot(point - vector, vector2) / vector2.sqrMagnitude);
			float sqrMagnitude = (vector + vector2 * num2 - point).sqrMagnitude;
			if (!(sqrMagnitude >= num))
			{
				num = sqrMagnitude;
				result = distancesAlong[i] + vector2.magnitude * num2;
				inward = new Vector2(0f - vector2.y, vector2.x);
			}
		}
		return result;
	}
}
