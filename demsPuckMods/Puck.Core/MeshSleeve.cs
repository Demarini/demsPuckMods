using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class MeshSleeve
{
	private readonly Vector3[][] outlines;

	private readonly Vector3[][] normals;

	private readonly Vector3[][] smoothedNormals;

	private readonly float[] distances;

	private readonly float[] fractions;

	private readonly int[] faces;

	public IReadOnlyList<float> Distances => distances;

	public float Length => distances[^1];

	public float Perimeter { get; }

	public float FaceShare { get; }

	public float FaceCenterAround { get; }

	public int CornerCount => outlines[0].Length;

	private IEnumerable<int> Sides => from side in Enumerable.Range(0, CornerCount)
		where side % 2 == 1
		select side;

	private MeshSleeve(MeshOutline outline)
	{
		IReadOnlyList<MeshOutlineSection> sections = outline.Sections;
		outlines = sections.Select((MeshOutlineSection section) => SplitCorners(section.Corners)).ToArray();
		normals = sections.Select((MeshOutlineSection section) => SplitNormals(section.SideNormals)).ToArray();
		smoothedNormals = normals.Select(SmoothNormals).ToArray();
		distances = sections.Select((MeshOutlineSection section) => section.Distance - sections[0].Distance).ToArray();
		float[] weights = GetWeights(distances);
		fractions = GetFractions(outlines, weights);
		Perimeter = outlines.Zip(weights, (Vector3[] points, float weight) => GetPerimeter(points) * weight).Sum();
		int broadestSide = GetBroadestSide();
		faces = new int[2]
		{
			broadestSide,
			GetOppositeSide(broadestSide)
		};
		FaceShare = ((IEnumerable<int>)faces).Sum((Func<int, float>)GetSideShare);
		FaceCenterAround = fractions[broadestSide] + GetSideShare(broadestSide) * 0.5f;
	}

	public static bool TryCreate(Mesh target, Matrix4x4 targetMatrix, IReadOnlyList<BezierKnot> path, out MeshSleeve sleeve)
	{
		MeshOutline meshOutline = new MeshOutline(target, targetMatrix, path);
		sleeve = (meshOutline.IsEmpty ? null : new MeshSleeve(meshOutline));
		return !meshOutline.IsEmpty;
	}

	public float GetStepAlong(float longestStep, float lowestAlong, float highestAlong)
	{
		float num = longestStep;
		while (num > 0.01f && !IsFollowedBySteps(num, lowestAlong, highestAlong))
		{
			num = Mathf.Max(num * 0.5f, 0.01f);
		}
		return num;
	}

	public IEnumerable<float> GetBends(float height)
	{
		for (int corner = 0; corner < CornerCount; corner++)
		{
			int stepCount = GetBendStepCount(corner, height);
			for (int i = 0; i < stepCount; i++)
			{
				yield return fractions[corner] + GetSideShare(corner) * (float)i / (float)stepCount;
			}
		}
	}

	public float GetSideShare(int side)
	{
		return fractions[side + 1] - fractions[side];
	}

	public bool IsFace(int side)
	{
		return Enumerable.Contains(faces, side);
	}

	public Vector3 GetPoint(in SleevePosition position, float along, float lift)
	{
		float share;
		int section = SegmentUtils.FindSegment(distances, along, out share);
		Vector3 normalized = Blend(normals, in position, section, share).normalized;
		return Blend(outlines, in position, section, share) + normalized * lift;
	}

	public Quaternion GetSmoothingRotation(in SleevePosition position, float along)
	{
		float share;
		int section = SegmentUtils.FindSegment(distances, along, out share);
		return Quaternion.FromToRotation(Blend(normals, in position, section, share), Blend(smoothedNormals, in position, section, share));
	}

	public SleevePosition GetPosition(float around)
	{
		float share;
		int num = SegmentUtils.FindSegment(fractions, Mathf.Repeat(around, 1f), out share);
		return new SleevePosition(num, (num + 1) % CornerCount, share);
	}

	private int GetBendStepCount(int corner, float height)
	{
		float num = Vector3.Angle(normals[0][corner], normals[0][(corner + 1) % CornerCount]) * (MathF.PI / 180f);
		float num2 = 2f * Mathf.Acos(1f - 0.0003f / Mathf.Max(height, 0.0003f));
		return Mathf.Max(1, Mathf.CeilToInt(num / num2));
	}

	private Vector3 GetCorner(int corner, float along)
	{
		float share;
		int num = SegmentUtils.FindSegment(distances, along, out share);
		return Vector3.Lerp(outlines[num][corner], outlines[num + 1][corner], share);
	}

	private static Vector3 Blend(Vector3[][] values, in SleevePosition position, int section, float sectionShare)
	{
		return Vector3.LerpUnclamped(Vector3.LerpUnclamped(values[section][position.Corner], values[section][position.NextCorner], position.CornerShare), Vector3.LerpUnclamped(values[section + 1][position.Corner], values[section + 1][position.NextCorner], position.CornerShare), sectionShare);
	}

	private int GetBroadestSide()
	{
		float broadestShare = Sides.Max((Func<int, float>)GetSideShare);
		return Sides.First((int side) => GetSideShare(side) >= broadestShare - 0.0003f / Perimeter);
	}

	private int GetOppositeSide(int side)
	{
		return Sides.OrderBy((int other) => Vector3.Dot(normals[0][other], normals[0][side])).First();
	}

	private bool IsFollowedBySteps(float step, float lowestAlong, float highestAlong)
	{
		for (int i = 1; i < distances.Length - 1; i++)
		{
			if (distances[i] < lowestAlong || distances[i] > highestAlong)
			{
				continue;
			}
			float num = Mathf.Max(0f, distances[i] - step * 0.5f);
			float num2 = Mathf.Min(Length, distances[i] + step * 0.5f);
			float t = Mathf.InverseLerp(num, num2, distances[i]);
			for (int j = 0; j < CornerCount; j++)
			{
				Vector3 vector = Vector3.Lerp(GetCorner(j, num), GetCorner(j, num2), t);
				if (Vector3.Dot(outlines[i][j] - vector, normals[i][j]) > 0.0003f)
				{
					return false;
				}
			}
		}
		return true;
	}

	private static Vector3[] SplitCorners(Vector3[] corners)
	{
		Vector3[] array = new Vector3[corners.Length * 2];
		for (int i = 0; i < corners.Length; i++)
		{
			array[i * 2] = MoveTowards(corners[i], corners[(i + corners.Length - 1) % corners.Length]);
			array[i * 2 + 1] = MoveTowards(corners[i], corners[(i + 1) % corners.Length]);
		}
		return array;
	}

	private static Vector3 MoveTowards(Vector3 corner, Vector3 neighbour)
	{
		float maxDistanceDelta = Mathf.Min(0.0003f, Vector3.Distance(corner, neighbour) * 0.5f);
		return Vector3.MoveTowards(corner, neighbour, maxDistanceDelta);
	}

	private static Vector3[] SplitNormals(Vector3[] sideNormals)
	{
		Vector3[] array = new Vector3[sideNormals.Length * 2];
		for (int i = 0; i < sideNormals.Length; i++)
		{
			array[i * 2] = sideNormals[(i + sideNormals.Length - 1) % sideNormals.Length];
			array[i * 2 + 1] = sideNormals[i];
		}
		return array;
	}

	private static Vector3[] SmoothNormals(Vector3[] splitNormals)
	{
		Vector3[] array = new Vector3[splitNormals.Length];
		for (int i = 0; i < splitNormals.Length; i += 2)
		{
			array[i + 1] = (array[i] = (splitNormals[i] + splitNormals[i + 1]).normalized);
		}
		return array;
	}

	private static float[] GetWeights(float[] distances)
	{
		float[] array = new float[distances.Length];
		for (int i = 1; i < distances.Length; i++)
		{
			float num = (distances[i] - distances[i - 1]) / distances[^1] * 0.5f;
			array[i - 1] += num;
			array[i] += num;
		}
		return array;
	}

	private static float[] GetFractions(Vector3[][] outlines, float[] weights)
	{
		float[] array = new float[outlines[0].Length + 1];
		for (int i = 0; i < outlines.Length; i++)
		{
			Vector3[] array2 = outlines[i];
			float perimeter = GetPerimeter(array2);
			float num = 0f;
			for (int j = 1; j < array2.Length; j++)
			{
				num += Vector3.Distance(array2[j - 1], array2[j]);
				array[j] += num / perimeter * weights[i];
			}
		}
		array[^1] = 1f;
		return array;
	}

	private static float GetPerimeter(Vector3[] outline)
	{
		float num = 0f;
		for (int i = 0; i < outline.Length; i++)
		{
			num += Vector3.Distance(outline[i], outline[(i + 1) % outline.Length]);
		}
		return num;
	}
}
