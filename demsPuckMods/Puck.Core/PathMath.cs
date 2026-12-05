using System;
using System.Collections.Generic;
using UnityEngine;

public static class PathMath
{
	private const float MinimumSampleSpacing = 0.01f;

	private const float TurnSampleSpacing = 0.25f;

	private const float FullTurnDegrees = 360f;

	private const float TurnNoiseDegrees = 0.1f;

	public static void SampleTurningPath(Vector3 start, Vector3 startDirection, float turnRadius, IReadOnlyList<Vector3> waypoints, List<Vector3> samples)
	{
		Vector3 vector = start;
		Vector3 direction = startDirection;
		samples.Clear();
		AddSample(samples, vector);
		for (int i = 0; i < waypoints.Count; i++)
		{
			Vector3 vector2 = waypoints[i];
			vector2.y = start.y;
			if (Vector3.Distance(vector, vector2) >= 0.01f)
			{
				direction = SampleTurn(samples, vector, GetDirection(direction, vector2 - vector), vector2, turnRadius);
				vector = vector2;
				AddSample(samples, vector2);
			}
		}
	}

	private static Vector3 SampleTurn(List<Vector3> samples, Vector3 start, Vector3 startDirection, Vector3 target, float turnRadius)
	{
		Vector3 vector = target - start;
		Vector3 vector2 = Vector3.Cross(Vector3.up, startDirection);
		float num = Vector3.Dot(vector, vector2);
		float num2 = ((num < 0f) ? (-1f) : 1f);
		float num3 = Mathf.Min(turnRadius, GetWidestRadiusReaching(vector, num));
		if (num3 < 0.01f)
		{
			return vector.normalized;
		}
		Vector3 vector3 = start + vector2 * (num2 * num3);
		Vector3 normalized = (start - vector3).normalized;
		Vector3 turnEndFromCenter = GetTurnEndFromCenter(vector3, target, num3, num2);
		float num4 = Mathf.Repeat(num2 * Vector3.SignedAngle(normalized, turnEndFromCenter, Vector3.up), 360f);
		if (num4 > 359.9f)
		{
			num4 = 0f;
		}
		int num5 = Mathf.CeilToInt(MathF.PI / 180f * num4 * num3 / 0.25f);
		for (int i = 1; i <= num5; i++)
		{
			float angle = num2 * num4 * (float)i / (float)num5;
			AddSample(samples, vector3 + Quaternion.AngleAxis(angle, Vector3.up) * normalized * num3);
		}
		return Quaternion.AngleAxis(num2 * num4, Vector3.up) * startDirection;
	}

	private static float GetWidestRadiusReaching(Vector3 toTarget, float sideways)
	{
		float num = Mathf.Abs(sideways);
		if (!(num > 0f))
		{
			return float.MaxValue;
		}
		return toTarget.sqrMagnitude / (num * 2f);
	}

	private static Vector3 GetTurnEndFromCenter(Vector3 center, Vector3 target, float radius, float side)
	{
		Vector3 vector = target - center;
		float num = Mathf.Acos(Mathf.Clamp01(radius / vector.magnitude)) * 57.29578f;
		return Quaternion.AngleAxis((0f - side) * num, Vector3.up) * vector.normalized;
	}

	private static Vector3 GetDirection(Vector3 direction, Vector3 fallback)
	{
		if (!(direction.sqrMagnitude > 0f))
		{
			return fallback.normalized;
		}
		return direction.normalized;
	}

	private static void AddSample(List<Vector3> samples, Vector3 sample)
	{
		if (samples.Count == 0 || Vector3.Distance(samples[samples.Count - 1], sample) >= 0.01f)
		{
			samples.Add(sample);
		}
	}
}
