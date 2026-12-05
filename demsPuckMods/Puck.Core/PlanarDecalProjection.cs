using System;
using UnityEngine;

[Serializable]
public class PlanarDecalProjection : DecalProjection
{
	[SerializeField]
	private Vector3 center;

	[SerializeField]
	private Vector3 rotation;

	[SerializeField]
	private Vector3 size = Vector3.one;

	public PlanarDecalProjection()
	{
	}

	public PlanarDecalProjection(Vector3 center, Vector3 rotation, Vector3 size)
	{
		this.center = center;
		this.rotation = rotation;
		this.size = size;
	}

	public override DecalProjectionResult Project(Mesh mesh)
	{
		Quaternion quaternion = Quaternion.Euler(rotation);
		Vector3 rhs = quaternion * Vector3.right;
		Vector3 rhs2 = quaternion * Vector3.up;
		Vector3 rhs3 = quaternion * Vector3.forward;
		Vector3[] vertices = mesh.vertices;
		Vector3[] normals = mesh.normals;
		Vector2[] array = new Vector2[vertices.Length];
		bool[] array2 = new bool[vertices.Length];
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector3 lhs = vertices[i] - center;
			bool flag = Mathf.Abs(Vector3.Dot(lhs, rhs3)) <= size.z * 0.5f;
			array[i] = new Vector2(Vector3.Dot(lhs, rhs) + size.x * 0.5f, Vector3.Dot(lhs, rhs2) + size.y * 0.5f);
			array2[i] = flag && Vector3.Dot(normals[i], rhs3) < 0f;
		}
		return new DecalProjectionResult(array, array2, new Vector2(size.x, size.y), DecalLayout.Fit);
	}
}
