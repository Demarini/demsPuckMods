using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public readonly record struct TapePlacement
{
	public readonly Mesh Target;

	public readonly Matrix4x4 TargetMatrix;

	public readonly IReadOnlyList<BezierKnot> Path;

	public TapePlacement(Mesh target, Matrix4x4 targetMatrix, IEnumerable<BezierKnot> path)
	{
		Target = target;
		TargetMatrix = targetMatrix;
		Path = path.ToArray();
	}

	public bool Equals(TapePlacement other)
	{
		if (Target == other.Target && TargetMatrix.Equals(other.TargetMatrix))
		{
			return Path.SequenceEqual(other.Path);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Target, TargetMatrix, Path.Count);
	}
}
