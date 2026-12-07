using UnityEngine;

public readonly record struct MarkerArea(MarkerShape Shape, Vector3 Position, Quaternion Rotation, Vector2 Size, float Opacity = 1f, Color? Color = null, float? Height = null)
{
	public Vector3 Forward => Rotation * Vector3.forward;

	public float Radius => Size.x * 0.5f;

	public static MarkerArea Cylinder(Vector3 position, float radius)
	{
		float num = radius * 2f;
		return new MarkerArea(MarkerShape.Cylinder, position, Quaternion.identity, new Vector2(num, num));
	}

	public static MarkerArea Box(Vector3 position, Vector3 forward, float width, float depth)
	{
		Quaternion rotation = Quaternion.LookRotation(VectorMath.Flatten(forward), Vector3.up);
		return new MarkerArea(MarkerShape.Box, position, rotation, new Vector2(width, depth));
	}

	public static MarkerArea FromBounds(Bounds bounds, float minimumDepth = 0f)
	{
		Vector3 position = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
		float depth = Mathf.Max(bounds.size.z, minimumDepth);
		return Box(position, Vector3.forward, bounds.size.x, depth)with
		{
			Height = bounds.size.y
		};
	}

	public bool Contains(Vector3 point)
	{
		Vector3 vector = Quaternion.Inverse(Rotation) * (point - Position);
		Vector2 vector2 = Size * 0.5f;
		if (Shape == MarkerShape.Cylinder)
		{
			return VectorMath.Flatten(vector).magnitude <= Radius;
		}
		if (Mathf.Abs(vector.x) <= vector2.x)
		{
			return Mathf.Abs(vector.z) <= vector2.y;
		}
		return false;
	}
}
