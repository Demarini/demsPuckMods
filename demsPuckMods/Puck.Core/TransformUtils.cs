using UnityEngine;

public static class TransformUtils
{
	public static Matrix4x4 GetLocalMatrix(Transform from, Transform to)
	{
		Transform transform = from;
		while ((bool)transform && !to.IsChildOf(transform))
		{
			transform = transform.parent;
		}
		return GetMatrixTo(transform, to).inverse * GetMatrixTo(transform, from);
	}

	private static Matrix4x4 GetMatrixTo(Transform ancestor, Transform descendant)
	{
		Matrix4x4 matrix4x = Matrix4x4.identity;
		Transform transform = descendant;
		while (transform != ancestor)
		{
			matrix4x = Matrix4x4.TRS(transform.localPosition, transform.localRotation, transform.localScale) * matrix4x;
			transform = transform.parent;
		}
		return matrix4x;
	}
}
