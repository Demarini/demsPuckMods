using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MeshUvDecalProjection : DecalProjection
{
	private const float MinAxisDominance = 2f;

	[SerializeField]
	private bool keepsProportions;

	[SerializeField]
	[Min(0f)]
	private float margin;

	public MeshUvDecalProjection()
	{
	}

	public MeshUvDecalProjection(bool keepsProportions, float margin)
	{
		this.keepsProportions = keepsProportions;
		this.margin = margin;
	}

	public override DecalProjectionResult Project(Mesh mesh)
	{
		Vector3[] vertices = mesh.vertices;
		List<Vector2> list = new List<Vector2>();
		mesh.GetUVs(0, list);
		Vector2 vector = MeasureUvSquare(vertices, list, mesh.triangles);
		Vector2[] array = new Vector2[list.Count];
		bool[] array2 = new bool[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = Vector2.Scale(list[i], vector) - Vector2.one * margin;
			array2[i] = true;
		}
		return new DecalProjectionResult(array, array2, vector - Vector2.one * (2f * margin), (!keepsProportions) ? DecalLayout.Stretch : DecalLayout.Fit);
	}

	private static Vector2 MeasureUvSquare(Vector3[] positions, List<Vector2> uvs, int[] triangles)
	{
		Vector2 zero = Vector2.zero;
		Vector2 zero2 = Vector2.zero;
		for (int i = 0; i < triangles.Length; i += 3)
		{
			for (int j = 0; j < 3; j++)
			{
				int num = triangles[i + j];
				int num2 = triangles[i + (j + 1) % 3];
				float num3 = Mathf.Abs(uvs[num2].x - uvs[num].x);
				float num4 = Mathf.Abs(uvs[num2].y - uvs[num].y);
				float num5 = Vector3.Distance(positions[num], positions[num2]);
				if (num3 > num4 * 2f)
				{
					zero.x += num5;
					zero2.x += num3;
				}
				else if (num4 > num3 * 2f)
				{
					zero.y += num5;
					zero2.y += num4;
				}
			}
		}
		return new Vector2((zero2.x > 0f) ? (zero.x / zero2.x) : 1f, (zero2.y > 0f) ? (zero.y / zero2.y) : 1f);
	}
}
