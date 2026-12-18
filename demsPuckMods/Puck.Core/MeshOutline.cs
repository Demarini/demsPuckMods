using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class MeshOutline
{
	private sealed class Slice
	{
		private readonly float distance;

		private readonly Pose plane;

		private readonly Vector2[] hull;

		public bool HasArea => hull.Length > 2;

		public Slice(float distance, Pose plane, Vector2[] hull)
		{
			this.distance = distance;
			this.plane = plane;
			this.hull = hull;
		}

		public IEnumerable<(float Length, float Angle)> GetSides()
		{
			for (int i = 0; i < hull.Length; i++)
			{
				Vector2 vector = hull[(i + 1) % hull.Length] - hull[i];
				yield return (Length: vector.magnitude, Angle: GetAngle(new Vector2(vector.y, 0f - vector.x)));
			}
		}

		public MeshOutlineSection GetSection(List<float> sharedAngles)
		{
			Vector2[] array = GetOwnAngles(sharedAngles).Select(GetNormal).ToArray();
			float[] array2 = array.Select(GetReach).ToArray();
			Vector3[] array3 = new Vector3[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				int num = (i + array.Length - 1) % array.Length;
				Vector2 vector = Intersect(array[num], array2[num], array[i], array2[i]);
				array3[i] = plane.position + plane.rotation * vector;
			}
			Vector3[] sideNormals = array.Select((Vector2 normal) => plane.rotation * normal).ToArray();
			return new MeshOutlineSection(distance, array3, sideNormals);
		}

		private float[] GetOwnAngles(List<float> sharedAngles)
		{
			float[] array = sharedAngles.ToArray();
			foreach (var item2 in from side in GetSides()
				orderby side
				select side)
			{
				float item = item2.Angle;
				int num = 0;
				for (int num2 = 1; num2 < array.Length; num2++)
				{
					if (GetDifference(item, sharedAngles[num2]) < GetDifference(item, sharedAngles[num]))
					{
						num = num2;
					}
				}
				array[num] = item;
			}
			return array;
		}

		private float GetReach(Vector2 normal)
		{
			float num = float.MinValue;
			Vector2[] array = hull;
			foreach (Vector2 lhs in array)
			{
				num = Mathf.Max(num, Vector2.Dot(lhs, normal));
			}
			return num;
		}

		private static float GetDifference(float angle, float otherAngle)
		{
			return Mathf.Abs(Mathf.DeltaAngle(angle, otherAngle));
		}

		private static Vector2 Intersect(Vector2 firstNormal, float firstReach, Vector2 secondNormal, float secondReach)
		{
			float num = firstNormal.x * secondNormal.y - firstNormal.y * secondNormal.x;
			return new Vector2(firstReach * secondNormal.y - secondReach * firstNormal.y, firstNormal.x * secondReach - secondNormal.x * firstReach) / num;
		}
	}

	private const float MinSideAngle = 10f;

	private readonly MeshSlicer slicer;

	private readonly SampledSpline path;

	public IReadOnlyList<MeshOutlineSection> Sections { get; }

	public bool IsEmpty => Sections.Count == 0;

	public MeshOutline(Mesh target, Matrix4x4 targetMatrix, IReadOnlyList<BezierKnot> knots)
	{
		slicer = new MeshSlicer(target, targetMatrix, 0.0003f);
		path = new SampledSpline(knots, 0.01f);
		Slice[] array = ((path.Length > 0f) ? GetSlices() : Array.Empty<Slice>());
		IReadOnlyList<MeshOutlineSection> readOnlyList2;
		if (array.Length <= 1)
		{
			IReadOnlyList<MeshOutlineSection> readOnlyList = Array.Empty<MeshOutlineSection>();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			IReadOnlyList<MeshOutlineSection> readOnlyList = GetSections(array);
			readOnlyList2 = readOnlyList;
		}
		Sections = readOnlyList2;
	}

	private Slice[] GetSlices()
	{
		return GetDistances().Select(delegate(float distance)
		{
			Pose pose = path.GetPose(distance);
			return new Slice(distance, pose, slicer.GetNearestHull(pose));
		}).SkipWhile((Slice slice) => !slice.HasArea).TakeWhile((Slice slice) => slice.HasArea)
			.ToArray();
	}

	private IEnumerable<float> GetDistances()
	{
		int stepCount = Mathf.CeilToInt(path.Length / 0.01f);
		float[] array = (from i in Enumerable.Range(0, stepCount + 1)
			select path.Length * (float)i / (float)stepCount).ToArray();
		float[] edges = GetEdges(array);
		return from distance in (from distance in array.Where((float step) => !edges.Any((float edge) => Mathf.Abs(edge - step) < 0.0001f)).Concat(edges.Select((float edge) => edge - 0.0001f)).Concat(edges.Select((float edge) => edge + 0.0001f))
				where distance >= 0f && distance <= path.Length
				select distance).Distinct()
			orderby distance
			select distance;
	}

	private float[] GetEdges(float[] steps)
	{
		Pose[] source = steps.Select(path.GetPose).ToArray();
		Vector3[] array = source.Select((Pose plane) => plane.forward).ToArray();
		float[] array2 = source.Select((Pose plane) => Vector3.Dot(plane.position, plane.forward)).ToArray();
		float?[] array3 = new float?[steps.Length];
		float?[] array4 = new float?[steps.Length];
		foreach (Vector3 vertex in slicer.Vertices)
		{
			float depth = GetDepth(array[0], array2[0], vertex);
			for (int num = 1; num < steps.Length; num++)
			{
				float num2 = depth;
				depth = GetDepth(array[num], array2[num], vertex);
				if (!(num2 < -0.0001f) && !(depth > 0.0001f))
				{
					float num3 = Mathf.Lerp(steps[num - 1], steps[num], num2 / (num2 - depth));
					array3[num] = Mathf.Min(array3[num] ?? num3, num3);
					array4[num] = Mathf.Max(array4[num] ?? num3, num3);
				}
			}
		}
		return array3.Concat(array4).OfType<float>().ToArray();
	}

	private static float GetDepth(Vector3 normal, float offset, Vector3 point)
	{
		return normal.x * point.x + normal.y * point.y + normal.z * point.z - offset;
	}

	private static List<MeshOutlineSection> GetSections(Slice[] slices)
	{
		List<float> angles = GetSideAngles(slices);
		return Simplify(slices.Select((Slice slice) => slice.GetSection(angles)).ToArray());
	}

	private static List<float> GetSideAngles(Slice[] slices)
	{
		List<float> list = new List<float>();
		foreach (var item in from side in slices.SelectMany((Slice slice) => slice.GetSides())
			orderby side descending
			select side)
		{
			float angle = item.Angle;
			if (list.TrueForAll((float other) => Mathf.Abs(Mathf.DeltaAngle(angle, other)) >= 10f))
			{
				list.Add(angle);
			}
		}
		list.Sort();
		return list;
	}

	private static float GetAngle(Vector2 normal)
	{
		return Mathf.Repeat(Mathf.Atan2(0f - normal.x, 0f - normal.y) * 57.29578f + 10f, 360f) - 10f;
	}

	private static Vector2 GetNormal(float angle)
	{
		float f = angle * (MathF.PI / 180f);
		return new Vector2(0f - Mathf.Sin(f), 0f - Mathf.Cos(f));
	}

	private static List<MeshOutlineSection> Simplify(MeshOutlineSection[] sections)
	{
		List<MeshOutlineSection> list = new List<MeshOutlineSection> { sections[0] };
		int num = 0;
		for (int i = 2; i < sections.Length; i++)
		{
			if (!IsStraight(sections, num, i))
			{
				num = i - 1;
				list.Add(sections[num]);
			}
		}
		list.Add(sections[^1]);
		return list;
	}

	private static bool IsStraight(MeshOutlineSection[] sections, int first, int last)
	{
		MeshOutlineSection meshOutlineSection = sections[first];
		MeshOutlineSection meshOutlineSection2 = sections[last];
		for (int i = first + 1; i < last; i++)
		{
			float t = Mathf.InverseLerp(meshOutlineSection.Distance, meshOutlineSection2.Distance, sections[i].Distance);
			for (int j = 0; j < meshOutlineSection.Corners.Length; j++)
			{
				if (Vector3.Distance(Vector3.Lerp(meshOutlineSection.Corners[j], meshOutlineSection2.Corners[j], t), sections[i].Corners[j]) > 0.0001f)
				{
					return false;
				}
			}
		}
		return true;
	}
}
