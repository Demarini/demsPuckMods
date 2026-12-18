using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class SampledSpline
{
	private readonly float sampleDistance;

	private readonly List<Vector3> positions = new List<Vector3>();

	private readonly List<Vector3> ups = new List<Vector3>();

	private readonly List<float> distances = new List<float>();

	public float Length
	{
		get
		{
			List<float> list = distances;
			return list[list.Count - 1];
		}
	}

	public SampledSpline(IReadOnlyList<BezierKnot> knots, float sampleDistance)
	{
		this.sampleDistance = sampleDistance;
		Spline spline = new Spline(knots);
		for (int i = 0; i < spline.Count - 1; i++)
		{
			AddCurve(spline, i);
		}
		if (positions.Count == 0)
		{
			AddSample(Vector3.zero, Vector3.up);
		}
	}

	public Pose GetPose(float distance)
	{
		Vector3 vector = Interpolate(positions, distance - sampleDistance);
		Vector3 normalized = (Interpolate(positions, distance + sampleDistance) - vector).normalized;
		Vector3 vector2 = Interpolate(ups, distance);
		bool flag = Vector3.Cross(vector2, normalized) != Vector3.zero;
		return new Pose(Interpolate(positions, distance), Quaternion.LookRotation(normalized, flag ? vector2 : Vector3.back));
	}

	private void AddCurve(Spline spline, int curveIndex)
	{
		BezierCurve curve = spline.GetCurve(curveIndex);
		Vector3 up = GetUp(spline[curveIndex]);
		Vector3 up2 = GetUp(spline[curveIndex + 1]);
		int num = Mathf.CeilToInt(spline.GetCurveLength(curveIndex) / sampleDistance);
		for (int i = ((curveIndex != 0) ? 1 : 0); i <= num; i++)
		{
			float t = (float)i / (float)Mathf.Max(1, num);
			AddSample(CurveUtility.EvaluatePosition(curve, t), Vector3.Lerp(up, up2, t));
		}
	}

	private static Vector3 GetUp(BezierKnot knot)
	{
		return (Quaternion)knot.Rotation * Vector3.up;
	}

	private void AddSample(Vector3 position, Vector3 up)
	{
		float num2;
		if (positions.Count != 0)
		{
			List<float> list = distances;
			float num = list[list.Count - 1];
			List<Vector3> list2 = positions;
			num2 = num + Vector3.Distance(list2[list2.Count - 1], position);
		}
		else
		{
			num2 = 0f;
		}
		float item = num2;
		positions.Add(position);
		ups.Add(up);
		distances.Add(item);
	}

	private Vector3 Interpolate(List<Vector3> values, float distance)
	{
		int num = distances.BinarySearch(distance);
		int num2 = Mathf.Clamp((num < 0) ? (~num) : num, 1, distances.Count - 1);
		return Vector3.Lerp(values[num2 - 1], values[num2], Mathf.InverseLerp(distances[num2 - 1], distances[num2], distance));
	}
}
